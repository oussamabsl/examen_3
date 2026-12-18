using examen_3.Data;

namespace examen_3;

public partial class AuteursPage : ContentPage
{
    public AuteursPage()
    {
        InitializeComponent();
    }

    // Ajouter un auteur
    private async void btnAjouter_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            Auteur auteur = new Auteur();

            auteur.Nom = txtNom.Text?.Trim() ?? "";
            auteur.Prenom = txtPrenom.Text?.Trim() ?? "";

            // Vérifier les champs
            if (auteur.Nom == "" || auteur.Prenom == "")
            {
                lblStatut.Text = "Remplissez les champs.";

                await DisplayAlertAsync("Erreur",
                    "Remplissez les champs.", "OK");
                return;
            }

            // Vérifier la longueur
            if (auteur.Nom.Length > 50 ||
                auteur.Prenom.Length > 50)
            {
                lblStatut.Text = "Nom ou prénom trop long.";

                await DisplayAlertAsync("Erreur",
                    "Maximum 50 caractères.", "OK");
                return;
            }

            // Vérifier les doublons
            if (db.Auteurs.Any(a =>
                a.Nom == auteur.Nom &&
                a.Prenom == auteur.Prenom))
            {
                lblStatut.Text = "Cet auteur existe déjà.";

                await DisplayAlertAsync("Erreur",
                    "Cet auteur existe déjà.", "OK");
                return;
            }

            db.Auteurs.Add(auteur);
            db.SaveChanges();

            ListeAuteurs.ItemsSource = db.Auteurs.ToList();

            txtNom.Text = "";
            txtPrenom.Text = "";

            lblStatut.Text = "Auteur ajouté avec succès.";

            await DisplayAlertAsync("Succès",
                "Auteur ajouté avec succès.", "OK");
        }
        catch (Exception ex)
        {
            lblStatut.Text = ex.GetBaseException().Message;

            await DisplayAlertAsync("Erreur",
                ex.GetBaseException().Message, "OK");
        }
    }

    // Afficher les auteurs
    private async void btnAfficher_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            ListeAuteurs.ItemsSource = db.Auteurs.ToList();

            lblStatut.Text = "Liste des auteurs affichée.";
        }
        catch (Exception ex)
        {
            lblStatut.Text = ex.GetBaseException().Message;

            await DisplayAlertAsync("Erreur",
                ex.GetBaseException().Message, "OK");
        }
    }

    // Sélectionner un auteur
    private void ListeAuteurs_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (ListeAuteurs.SelectedItem is Auteur auteur)
        {
            txtNom.Text = auteur.Nom;
            txtPrenom.Text = auteur.Prenom;
        }
    }

    // Modifier un auteur
    private async void btnModifier_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            if (ListeAuteurs.SelectedItem is Auteur auteur)
            {
                var auteurDb = db.Auteurs.Find(auteur.AuteurId);

                if (auteurDb != null)
                {
                    string nom = txtNom.Text?.Trim() ?? "";
                    string prenom = txtPrenom.Text?.Trim() ?? "";

                    // Vérifier les champs
                    if (nom == "" || prenom == "" ||
                        nom.Length > 50 || prenom.Length > 50)
                    {
                        lblStatut.Text = "Nom ou prénom invalide.";

                        await DisplayAlertAsync("Erreur",
                            "Nom ou prénom invalide.", "OK");
                        return;
                    }

                    // Vérifier les doublons
                    if (db.Auteurs.Any(a =>
                        a.AuteurId != auteur.AuteurId &&
                        a.Nom == nom &&
                        a.Prenom == prenom))
                    {
                        lblStatut.Text = "Cet auteur existe déjà.";

                        await DisplayAlertAsync("Erreur",
                            "Cet auteur existe déjà.", "OK");
                        return;
                    }

                    auteurDb.Nom = nom;
                    auteurDb.Prenom = prenom;

                    db.SaveChanges();

                    ListeAuteurs.ItemsSource = db.Auteurs.ToList();

                    lblStatut.Text = "Auteur modifié avec succès.";

                    await DisplayAlertAsync("Succès",
                        "Auteur modifié avec succès.", "OK");
                }
                else
                {
                    lblStatut.Text = "Auteur introuvable.";

                    await DisplayAlertAsync("Erreur",
                        "Auteur introuvable.", "OK");
                }
            }
            else
            {
                lblStatut.Text = "Sélectionnez un auteur.";

                await DisplayAlertAsync("Erreur",
                    "Sélectionnez un auteur.", "OK");
            }
        }
        catch (Exception ex)
        {
            lblStatut.Text = ex.GetBaseException().Message;

            await DisplayAlertAsync("Erreur",
                ex.GetBaseException().Message, "OK");
        }
    }

    // Supprimer un auteur
    
    private async void btnSupprimer_Clicked(object sender, EventArgs e)
    {
        try
        {
            using var db = new BibliothequeContext();

            if (ListeAuteurs.SelectedItem is Auteur auteur)
            {
                var auteurDb = db.Auteurs.Find(auteur.AuteurId);

                if (auteurDb != null)
                {
                    // Confirmer la suppression
                    bool confirmation = await DisplayAlertAsync(
                        "Confirmation",
                        "Voulez-vous vraiment supprimer cet auteur ?",
                        "Oui",
                        "Non");

                    if (!confirmation)
                    {
                        lblStatut.Text = "Suppression annulée.";
                        return;
                    }

                    db.Auteurs.Remove(auteurDb);
                    db.SaveChanges();

                    // Trier les auteurs par nom et prénom
                    ListeAuteurs.ItemsSource = db.Auteurs
                        .OrderBy(a => a.Nom)
                        .ThenBy(a => a.Prenom)
                        .ToList();

                    txtNom.Text = "";
                    txtPrenom.Text = "";

                    lblStatut.Text = "Auteur supprimé avec succès.";

                    await DisplayAlertAsync("Succès",
                        "Auteur supprimé avec succès.", "OK");
                }
                else
                {
                    lblStatut.Text = "Auteur introuvable.";

                    await DisplayAlertAsync("Erreur",
                        "Auteur introuvable.", "OK");
                }
            }
            else
            {
                lblStatut.Text = "Sélectionnez un auteur.";

                await DisplayAlertAsync("Erreur",
                    "Sélectionnez un auteur.", "OK");
            }
        }
        catch (Exception ex)
        {
            lblStatut.Text = ex.GetBaseException().Message;

            await DisplayAlertAsync("Erreur",
                ex.GetBaseException().Message, "OK");
        }
    }
}