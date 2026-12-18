namespace examen_3.Data;

public class LivreCategorie
{
    // Relation avec Livre
    public int LivreId { get; set; }

    public Livre Livre { get; set; } = null!;

    // Relation avec Categorie
    public int CategorieId { get; set; }

    public Categorie Categorie { get; set; } = null!;
}