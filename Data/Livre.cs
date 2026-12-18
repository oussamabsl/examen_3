using System.ComponentModel.DataAnnotations;

namespace examen_3.Data;

public class Livre
{
    [Key]
    public int LivreId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Titre { get; set; } = string.Empty;

    [Required]
    public DateTime DatePublication { get; set; }

    // Relation Auteur (1:N)
    public int? AuteurId { get; set; }
    public Auteur? Auteur { get; set; }

    // Relation Editeur (1:N)
    public int? EditeurId { get; set; }
    public Editeur? Editeur { get; set; }

    // Relation Categorie (N:N)
    public ICollection<LivreCategorie> LivreCategories { get; set; }
        = new List<LivreCategorie>();

    // Relation FicheDetail (1:1)
    public FicheDetail? FicheDetail { get; set; }
}