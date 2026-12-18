using examen_3.Data;

namespace examen_3;

public partial class CategoriesPage : ContentPage
{
    public CategoriesPage()
    {
        InitializeComponent();
    }

    // Ajouter une catégorie
    private async void btnAjouter_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            Categorie categorie = new Categorie()
            {
                Nom = txtNom.Text?.Trim() ?? ""
            };

            // Vérifier le nom
            if (categorie.Nom == "" || categorie.Nom.Length > 50)
            {
                await AfficherErreur("Nom invalide.");
                return;
            }

            // Vérifier les doublons
            if (db.Categories.Any(c => c.Nom == categorie.Nom))
            {
                await AfficherErreur("Cette catégorie existe déjà.");
                return;
            }

            db.Categories.Add(categorie);
            db.SaveChanges();

            ListeCategories.ItemsSource = db.Categories.ToList();

            txtNom.Text = "";

            lblStatut.Text = "Catégorie ajoutée avec succès.";

            await DisplayAlertAsync("Succès",
                "Catégorie ajoutée avec succès.", "OK");
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }

    /// <summary>
/// Récupère les catégories depuis la base de données,
/// affiche la liste et actualise le message de statut.
/// En cas d'erreur, affiche un message à l'utilisateur.
/// </summary>
    private async void btnAfficher_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            ListeCategories.ItemsSource = db.Categories.ToList();

            lblStatut.Text = "Liste des catégories affichée.";
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }

    // Modifier une catégorie
    private async void btnModifier_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            if (ListeCategories.SelectedItem is Categorie categorie)
            {
                var categorieDb = db.Categories.Find(
                    categorie.CategorieId);

                if (categorieDb != null)
                {
                    string nom = txtNom.Text?.Trim() ?? "";

                    // Vérifier le nom
                    if (nom == "" || nom.Length > 50)
                    {
                        await AfficherErreur("Nom invalide.");
                        return;
                    }

                    // Vérifier les doublons
                    if (db.Categories.Any(c =>
                        c.CategorieId != categorie.CategorieId &&
                        c.Nom == nom))
                    {
                        await AfficherErreur(
                            "Cette catégorie existe déjà.");
                        return;
                    }

                    categorieDb.Nom = nom;

                    db.SaveChanges();

                    ListeCategories.ItemsSource =
                        db.Categories.ToList();

                    lblStatut.Text =
                        "Catégorie modifiée avec succès.";

                    await DisplayAlertAsync("Succès",
                        "Catégorie modifiée avec succès.", "OK");
                }
                else
                {
                    await AfficherErreur("Catégorie introuvable.");
                }
            }
            else
            {
                await AfficherErreur(
                    "Sélectionnez une catégorie.");
            }
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }

    // Supprimer une catégorie
 private async void btnSupprimer_Clicked(object sender, EventArgs e)
{
    try
    {
        using var db = new BibliothequeContext();

        if (ListeCategories.SelectedItem is Categorie categorie)
        {
            var categorieDb = db.Categories.Find(categorie.CategorieId);

            if (categorieDb != null)
            {
                // Demander une confirmation avant la suppression
                bool confirmation = await DisplayAlertAsync(
                    "Confirmation",
                    "Voulez-vous vraiment supprimer cette catégorie ?",
                    "Oui",
                    "Non");

                if (!confirmation)
                {
                    lblStatut.Text = "Suppression annulée.";
                    return;
                }

                db.Categories.Remove(categorieDb);
                db.SaveChanges();

                ListeCategories.ItemsSource = db.Categories.ToList();

                txtNom.Text = "";

                lblStatut.Text = "Catégorie supprimée avec succès.";

                await DisplayAlertAsync("Succès",
                    "Catégorie supprimée avec succès.", "OK");
            }
            else
            {
                await DisplayAlertAsync("Erreur",
                    "Catégorie introuvable.", "OK");
            }
        }
        else
        {
            await DisplayAlertAsync("Erreur",
                "Sélectionnez une catégorie.", "OK");
        }
    }
    catch (Exception ex)
    {
        lblStatut.Text = ex.GetBaseException().Message;

        await DisplayAlertAsync("Erreur",
            ex.GetBaseException().Message, "OK");
    }
}
    // Sélectionner une catégorie
    private void ListeCategories_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (ListeCategories.SelectedItem is Categorie categorie)
        {
            txtNom.Text = categorie.Nom;
        }
    }

    // Afficher les messages d'erreur
    private async Task AfficherErreur(string message)
    {
        lblStatut.Text = message;

        await DisplayAlertAsync("Erreur", message, "OK");
    }
}