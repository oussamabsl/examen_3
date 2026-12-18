using System.ComponentModel.DataAnnotations;

namespace examen_3.Data;

public class Categorie
{
    [Key]
    public int CategorieId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Nom { get; set; } = string.Empty;

    // Relation Many-to-Many
    public ICollection<LivreCategorie> LivreCategories { get; set; }
        = new List<LivreCategorie>();
}