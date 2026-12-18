using examen_3.Data;
using Microsoft.EntityFrameworkCore;

namespace examen_3;

public partial class RecherchePage : ContentPage
{
    public RecherchePage()
    {
        InitializeComponent();

        dpDebut.Date = null;
        dpFin.Date = null;
    }

    // Charger les auteurs, éditeurs et catégories
    private void ChargerRelations()
    {
        using var db = new BibliothequeContext();

        pkAuteur.ItemsSource = db.Auteurs.ToList();

        pkEditeur.ItemsSource = db.Editeurs.ToList();

        pkCategorie.ItemsSource = db.Categories.ToList();
    }

    // Charger les relations à l'ouverture de la page
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            ChargerRelations();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erreur",
                ex.GetBaseException().Message, "OK");
        }
    }

    // Rechercher les livres
    private async void btnRechercher_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            var requete = db.Livres
                .Include(l => l.Auteur)
                .Include(l => l.Editeur)
                .Include(l => l.LivreCategories)
                .ThenInclude(lc => lc.Categorie)
                .AsQueryable();

            // Recherche par titre
            string titre = txtTitre.Text?.Trim() ?? "";

            if (titre != "")
            {
                requete = requete.Where(l =>
                    l.Titre.Contains(titre));
            }

            // Recherche par auteur
            if (pkAuteur.SelectedItem is Auteur auteur)
            {
                requete = requete.Where(l =>
                    l.AuteurId == auteur.AuteurId);
            }

            // Recherche par éditeur
            if (pkEditeur.SelectedItem is Editeur editeur)
            {
                requete = requete.Where(l =>
                    l.EditeurId == editeur.EditeurId);
            }

            // Recherche par catégorie
            if (pkCategorie.SelectedItem is Categorie categorie)
            {
                requete = requete.Where(l =>
                    l.LivreCategories.Any(lc =>
                        lc.CategorieId == categorie.CategorieId));
            }

            // Vérification des dates
            if (dpDebut.Date.HasValue &&
                dpFin.Date.HasValue &&
                dpDebut.Date.Value.Date > dpFin.Date.Value.Date)
            {
                await DisplayAlertAsync("Erreur",
                    "La date de début doit précéder la date de fin.",
                    "OK");

                return;
            }

            // Recherche par date de début
            if (dpDebut.Date.HasValue)
            {
                DateTime debut = dpDebut.Date.Value.Date;

                requete = requete.Where(l =>
                    l.DatePublication >= debut);
            }

            // Recherche par date de fin
            if (dpFin.Date.HasValue)
            {
                DateTime fin = dpFin.Date.Value.Date;

                requete = requete.Where(l =>
                    l.DatePublication.Date <= fin);
            }

            // Afficher les résultats
            var resultats = requete.ToList();

            ListeResultats.ItemsSource = resultats;

            lblStatut.Text =
                "Nombre de résultats : " + resultats.Count;

            if (resultats.Count == 0)
            {
                await DisplayAlertAsync("Information",
                    "Aucun livre trouvé.", "OK");
            }
            else
            {
                await DisplayAlertAsync("Succès",
                    resultats.Count + " livre(s) trouvé(s).",
                    "OK");
            }
        }
        catch (Exception ex)
        {
            lblStatut.Text = ex.GetBaseException().Message;

            await DisplayAlertAsync("Erreur",
                ex.GetBaseException().Message, "OK");
        }
    }

    // Réinitialiser la recherche
    private void btnReinitialiser_Clicked(object sender, EventArgs e)
    {
        txtTitre.Text = "";

        pkAuteur.SelectedIndex = -1;
        pkEditeur.SelectedIndex = -1;
        pkCategorie.SelectedIndex = -1;

        dpDebut.Date = null;
        dpFin.Date = null;

        ListeResultats.ItemsSource = null;

        lblStatut.Text = "Nombre de résultats : 0";
    }
}