using System.ComponentModel.DataAnnotations;

namespace examen_3.Data;

public class Editeur
{
    [Key]
    public int EditeurId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Nom { get; set; } = string.Empty;

    // Relation One-to-Many avec Livre
    public ICollection<Livre> Livres { get; set; }
        = new List<Livre>();
}