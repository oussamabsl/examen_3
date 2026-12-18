using examen_3.Data;
using Microsoft.EntityFrameworkCore;

namespace examen_3;

/// <summary>
/// Page de gestion des livres (ajout, affichage, modification, suppression et sélection).
/// </summary>
public partial class LivresPage : ContentPage
{
    public LivresPage()
    {
        InitializeComponent();
    }

    // Ajouter un livre et ses relations (catégories + fiche détaillée)
    private async void btnAjouter_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            Livre livre = new Livre()
            {
                Titre = txtTitre.Text?.Trim() ?? "",

                DatePublication =
                    (dpPublication.Date ?? DateTime.Today).Date,

                AuteurId =
                    (pkAuteur.SelectedItem as Auteur)?.AuteurId,

                EditeurId =
                    (pkEditeur.SelectedItem as Editeur)?.EditeurId
            };

            // Vérifier le titre
            if (livre.Titre == "" || livre.Titre.Length > 50)
            {
                await AfficherErreur("Titre invalide.");
                return;
            }

            // Vérifier les doublons sur les champs principaux
            if (db.Livres.Any(l =>
                l.Titre == livre.Titre &&
                l.DatePublication.Date == livre.DatePublication.Date &&
                l.AuteurId == livre.AuteurId &&
                l.EditeurId == livre.EditeurId))
            {
                await AfficherErreur("Ce livre existe déjà.");
                return;
            }

            // Vérifier le nombre de pages
            if (!int.TryParse(txtNombrePages.Text, out int nombrePages)
                || nombrePages <= 0)
            {
                await AfficherErreur("Nombre de pages invalide.");
                return;
            }

            // Ajouter les catégories sélectionnées
            foreach (Categorie categorie in ListeCategories.SelectedItems)
            {
                livre.LivreCategories.Add(new LivreCategorie()
                {
                    CategorieId = categorie.CategorieId
                });
            }

            // Ajouter la fiche de détails
            livre.FicheDetail = new FicheDetail()
            {
                NombrePages = nombrePages,
                Description = txtDescription.Text?.Trim() ?? ""
            };

            db.Livres.Add(livre);
            db.SaveChanges();

            AfficherLivres();
            ViderChamps();

            lblStatut.Text = "Livre ajouté avec succès.";

            await DisplayAlertAsync("Succès",
                "Livre ajouté avec succès.", "OK");
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }

    // Afficher les livres avec leurs relations, triés par ordre alphabétique du titre
    // et mettre à jour le compteur dans la barre de statut
    private void AfficherLivres()
    {
        using var db = new BibliothequeContext();

        var livres = db.Livres
            .Include(l => l.Auteur)
            .Include(l => l.Editeur)
            .Include(l => l.FicheDetail)
            .Include(l => l.LivreCategories)
            .ThenInclude(lc => lc.Categorie)
            .OrderBy(l => l.Titre)
            .ToList();

        cvLivres.ItemsSource = livres;

        // Afficher le nombre total de livres trouvés
        lblStatut.Text = livres.Count == 0
            ? "Aucun livre enregistré."
            : $"{livres.Count} livre(s) affiché(s) (trié par titre).";
    }

    // Bouton Afficher : recharge la liste des livres depuis la base de données
    private async void btnAfficher_Clicked(object sender, EventArgs e)
    {
        try
        {
            AfficherLivres();
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }

    // Modifier un livre sélectionné et mettre à jour ses relations
    private async void btnModifier_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            if (cvLivres.SelectedItem is Livre livre)
            {
                var livreDb = db.Livres
                    .Include(l => l.FicheDetail)
                    .Include(l => l.LivreCategories)
                    .FirstOrDefault(l => l.LivreId == livre.LivreId);

                if (livreDb != null)
                {
                    string titre = txtTitre.Text?.Trim() ?? "";

                    DateTime date =
                        (dpPublication.Date ?? DateTime.Today).Date;

                    int? auteurId =
                        (pkAuteur.SelectedItem as Auteur)?.AuteurId;

                    int? editeurId =
                        (pkEditeur.SelectedItem as Editeur)?.EditeurId;

                    // Vérifier le titre
                    if (titre == "" || titre.Length > 50)
                    {
                        await AfficherErreur("Titre invalide.");
                        return;
                    }

                    // Vérifier les doublons (en excluant le livre en cours de modification)
                    if (db.Livres.Any(l =>
                        l.LivreId != livre.LivreId &&
                        l.Titre == titre &&
                        l.DatePublication.Date == date.Date &&
                        l.AuteurId == auteurId &&
                        l.EditeurId == editeurId))
                    {
                        await AfficherErreur("Ce livre existe déjà.");
                        return;
                    }

                    // Vérifier le nombre de pages
                    if (!int.TryParse(txtNombrePages.Text,
                        out int nombrePages) || nombrePages <= 0)
                    {
                        await AfficherErreur("Nombre de pages invalide.");
                        return;
                    }

                    // Modifier les informations du livre
                    livreDb.Titre = titre;
                    livreDb.DatePublication = date;
                    livreDb.AuteurId = auteurId;
                    livreDb.EditeurId = editeurId;

                    // Synchroniser les catégories associées
                    var categoriesIds = ListeCategories.SelectedItems
                        .OfType<Categorie>()
                        .Select(c => c.CategorieId)
                        .ToList();

                    var anciennes = livreDb.LivreCategories
                        .Where(lc => !categoriesIds.Contains(lc.CategorieId))
                        .ToList();

                    db.LivreCategories.RemoveRange(anciennes);

                    foreach (int id in categoriesIds)
                    {
                        if (!livreDb.LivreCategories
                            .Any(lc => lc.CategorieId == id))
                        {
                            livreDb.LivreCategories.Add(
                                new LivreCategorie()
                                {
                                    LivreId = livreDb.LivreId,
                                    CategorieId = id
                                });
                        }
                    }

                    // Modifier ou créer la fiche de détails
                    if (livreDb.FicheDetail == null)
                    {
                        livreDb.FicheDetail = new FicheDetail();
                    }

                    livreDb.FicheDetail.NombrePages = nombrePages;

                    livreDb.FicheDetail.Description =
                        txtDescription.Text?.Trim() ?? "";

                    db.SaveChanges();

                    AfficherLivres();
                    ViderChamps();

                    lblStatut.Text = "Livre modifié avec succès.";

                    await DisplayAlertAsync("Succès",
                        "Livre modifié avec succès.", "OK");
                }
                else
                {
                    await AfficherErreur("Livre introuvable.");
                }
            }
            else
            {
                await AfficherErreur("Sélectionnez un livre.");
            }
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }

    // Supprimer un livre après confirmation explicite de l'utilisateur
    private async void btnSupprimer_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            if (cvLivres.SelectedItem is Livre livre)
            {
                // Demander une confirmation avant la suppression définitive
                bool confirmer = await DisplayAlertAsync(
                    "Confirmation de suppression",
                    $"Voulez-vous vraiment supprimer le livre « {livre.Titre} » ?",
                    "Oui",
                    "Annuler");

                if (!confirmer)
                    return;

                var livreDb = db.Livres
                    .Include(l => l.FicheDetail)
                    .Include(l => l.LivreCategories)
                    .FirstOrDefault(l => l.LivreId == livre.LivreId);

                if (livreDb != null)
                {
                    // Supprimer les associations
                    db.LivreCategories.RemoveRange(
                        livreDb.LivreCategories);

                    // Supprimer la fiche de détails
                    if (livreDb.FicheDetail != null)
                    {
                        db.Remove(livreDb.FicheDetail);
                    }

                    // Supprimer le livre
                    db.Livres.Remove(livreDb);

                    db.SaveChanges();

                    AfficherLivres();
                    ViderChamps();

                    lblStatut.Text = "Livre supprimé avec succès.";

                    await DisplayAlertAsync("Succès",
                        "Livre supprimé avec succès.", "OK");
                }
                else
                {
                    await AfficherErreur("Livre introuvable.");
                }
            }
            else
            {
                await AfficherErreur("Sélectionnez un livre.");
            }
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }

    // Pré-remplir le formulaire lorsqu'un livre est sélectionné dans la liste
    private void cvLivres_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (cvLivres.SelectedItem is Livre livre)
        {
            txtTitre.Text = livre.Titre;

            dpPublication.Date = livre.DatePublication;

            // Sélectionner l'auteur
            pkAuteur.SelectedItem = pkAuteur.ItemsSource?
                .OfType<Auteur>()
                .FirstOrDefault(a => a.AuteurId == livre.AuteurId);

            // Sélectionner l'éditeur
            pkEditeur.SelectedItem = pkEditeur.ItemsSource?
                .OfType<Editeur>()
                .FirstOrDefault(ed => ed.EditeurId == livre.EditeurId);

            // Sélectionner les catégories
            var categoriesIds = livre.LivreCategories
                .Select(lc => lc.CategorieId)
                .ToList();

            if (ListeCategories.ItemsSource != null)
            {
                var categories = ListeCategories.ItemsSource
                    .OfType<Categorie>()
                    .Where(c => categoriesIds.Contains(c.CategorieId))
                    .Cast<object>()
                    .ToList();

                ListeCategories.UpdateSelectedItems(categories);
            }

            // Afficher la fiche de détails
            txtNombrePages.Text =
                livre.FicheDetail?.NombrePages.ToString() ?? "";

            txtDescription.Text =
                livre.FicheDetail?.Description ?? "";
        }
    }

    // Charger les listes déroulantes et catégories associées, triées alphabétiquement
    private void ChargerRelations()
    {
        using var db = new BibliothequeContext();

        pkAuteur.ItemsSource = db.Auteurs
            .OrderBy(a => a.Nom)
            .ThenBy(a => a.Prenom)
            .ToList();

        pkEditeur.ItemsSource = db.Editeurs
            .OrderBy(ed => ed.Nom)
            .ToList();

        ListeCategories.ItemsSource = db.Categories
            .OrderBy(c => c.Nom)
            .ToList();
    }

    // Réinitialiser tous les champs du formulaire
    private void ViderChamps()
    {
        cvLivres.SelectedItem = null;

        txtTitre.Text = "";

        dpPublication.Date = DateTime.Today;

        pkAuteur.SelectedIndex = -1;

        pkEditeur.SelectedIndex = -1;

        ListeCategories.SelectedItems.Clear();

        txtNombrePages.Text = "";

        txtDescription.Text = "";
    }

    // Afficher un message d'erreur dans le statut et une alerte
    private async Task AfficherErreur(string message)
    {
        lblStatut.Text = message;

        await DisplayAlertAsync("Erreur", message, "OK");
    }

    // Charger les données à l'ouverture de la page
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            ChargerRelations();
            AfficherLivres();
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }
}