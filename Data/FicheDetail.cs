using System.ComponentModel.DataAnnotations;

namespace examen_3.Data;

public class FicheDetail
{
    [Key]
    public int FicheDetailId { get; set; }

    public int NombrePages { get; set; }

    public string Description { get; set; } = string.Empty;

    // Relation One-to-One avec Livre
    public int LivreId { get; set; }

    public Livre Livre { get; set; } = null!;
}