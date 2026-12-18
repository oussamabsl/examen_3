using examen_3.Data;

namespace examen_3;

public partial class EditeursPage : ContentPage
{
    public EditeursPage()
    {
        InitializeComponent();
    }

    // Ajouter un éditeur
    private async void btnAjouter_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            Editeur editeur = new Editeur()
            {
                Nom = txtNom.Text?.Trim() ?? ""
            };

            // Vérifier le nom
            if (editeur.Nom == "" || editeur.Nom.Length > 50)
            {
                await AfficherErreur("Nom invalide.");
                return;
            }

            // Vérifier les doublons
            if (db.Editeurs.Any(ed => ed.Nom == editeur.Nom))
            {
                await AfficherErreur("Cet éditeur existe déjà.");
                return;
            }

            db.Editeurs.Add(editeur);
            db.SaveChanges();

            // Trier les éditeurs par ordre alphabétique
            ListeEditeurs.ItemsSource = db.Editeurs
                .OrderBy(ed => ed.Nom)
                .ToList();

            txtNom.Text = "";

            lblStatut.Text = "Éditeur ajouté avec succès.";

            await DisplayAlertAsync("Succès",
                "Éditeur ajouté avec succès.", "OK");
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }

    // Afficher les éditeurs
    private async void btnAfficher_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            ListeEditeurs.ItemsSource = db.Editeurs.ToList();

            lblStatut.Text = "Liste des éditeurs affichée.";
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }

    // Modifier un éditeur
    private async void btnModifier_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            if (ListeEditeurs.SelectedItem is Editeur editeur)
            {
                var editeurDb = db.Editeurs.Find(editeur.EditeurId);

                if (editeurDb != null)
                {
                    string nom = txtNom.Text?.Trim() ?? "";

                    // Vérifier le nom
                    if (nom == "" || nom.Length > 50)
                    {
                        await AfficherErreur("Nom invalide.");
                        return;
                    }

                    // Vérifier les doublons
                    if (db.Editeurs.Any(ed =>
                        ed.EditeurId != editeur.EditeurId &&
                        ed.Nom == nom))
                    {
                        await AfficherErreur(
                            "Cet éditeur existe déjà.");
                        return;
                    }

                    editeurDb.Nom = nom;

                    db.SaveChanges();

                    ListeEditeurs.ItemsSource =
                        db.Editeurs.ToList();

                    txtNom.Text = "";

                    lblStatut.Text =
                        "Éditeur modifié avec succès.";

                    await DisplayAlertAsync("Succès",
                        "Éditeur modifié avec succès.", "OK");
                }
                else
                {
                    await AfficherErreur("Éditeur introuvable.");
                }
            }
            else
            {
                await AfficherErreur("Sélectionnez un éditeur.");
            }
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }

    // Supprimer un éditeur
    private async void btnSupprimer_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            if (ListeEditeurs.SelectedItem is Editeur editeur)
            {
                var editeurDb = db.Editeurs.Find(editeur.EditeurId);

                if (editeurDb != null)
                {
                    // Demander une confirmation avant la suppression
                    bool confirmation = await DisplayAlertAsync(
                        "Confirmation",
                        "Voulez-vous vraiment supprimer cet éditeur ?",
                        "Oui",
                        "Non");

                    if (!confirmation)
                    {
                        lblStatut.Text = "Suppression annulée.";
                        return;
                    }

                    db.Editeurs.Remove(editeurDb);
                    db.SaveChanges();

                    ListeEditeurs.ItemsSource =
                        db.Editeurs.ToList();

                    txtNom.Text = "";

                    lblStatut.Text =
                        "Éditeur supprimé avec succès.";

                    await DisplayAlertAsync("Succès",
                        "Éditeur supprimé avec succès.", "OK");
                }
                else
                {
                    await AfficherErreur("Éditeur introuvable.");
                }
            }
            else
            {
                await AfficherErreur("Sélectionnez un éditeur.");
            }
        }
        catch (Exception ex)
        {
            await AfficherErreur(ex.GetBaseException().Message);
        }
    }

    // Sélectionner un éditeur
    private void ListeEditeurs_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (ListeEditeurs.SelectedItem is Editeur editeur)
        {
            txtNom.Text = editeur.Nom;
        }
    }

    // Afficher les messages d'erreur
    private async Task AfficherErreur(string message)
    {
        lblStatut.Text = message;

        await DisplayAlertAsync("Erreur", message, "OK");
    }
}