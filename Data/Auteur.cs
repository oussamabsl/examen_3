using System.ComponentModel.DataAnnotations;

namespace examen_3.Data;

public class Auteur
{
    [Key]
    public int AuteurId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Prenom { get; set; } = string.Empty;

    // Relation One-to-Many avec Livre
    public ICollection<Livre> Livres { get; set; }
        = new List<Livre>();
}