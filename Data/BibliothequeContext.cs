using Microsoft.EntityFrameworkCore;

namespace examen_3.Data;

public class BibliothequeContext : DbContext
{
    public DbSet<Auteur> Auteurs { get; set; }
    public DbSet<Livre> Livres { get; set; }
    public DbSet<Editeur> Editeurs { get; set; }
    public DbSet<Categorie> Categories { get; set; }
    public DbSet<LivreCategorie> LivreCategories { get; set; }
    public DbSet<FicheDetail> FichesDetails { get; set; }

    // Connexion à la base de données
  
    protected override void OnConfiguring(
    DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=examen_3_Final;Trusted_Connection=True;TrustServerCertificate=True;");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // CONTRAINTES D'UNICITÉ

        // Auteur
        modelBuilder.Entity<Auteur>()
            .HasIndex(a => new { a.Nom, a.Prenom })
            .IsUnique();

        // Catégorie
        modelBuilder.Entity<Categorie>()
            .HasIndex(c => c.Nom)
            .IsUnique();

        // Éditeur
        modelBuilder.Entity<Editeur>()
            .HasIndex(e => e.Nom)
            .IsUnique();

        // Date de publication
        modelBuilder.Entity<Livre>()
            .Property(l => l.DatePublication)
            .HasColumnType("date");

        // Livre
        modelBuilder.Entity<Livre>()
            .HasIndex(l => new
            {
                l.Titre,
                l.DatePublication,
                l.AuteurId,
                l.EditeurId
            })
            .IsUnique()
            .HasFilter(null);

        // RELATIONS ONE-TO-MANY

        // Auteur - Livre
        modelBuilder.Entity<Livre>()
            .HasOne(l => l.Auteur)
            .WithMany(a => a.Livres)
            .HasForeignKey(l => l.AuteurId)
            .OnDelete(DeleteBehavior.SetNull);

        // Editeur - Livre
        modelBuilder.Entity<Livre>()
            .HasOne(l => l.Editeur)
            .WithMany(e => e.Livres)
            .HasForeignKey(l => l.EditeurId)
            .OnDelete(DeleteBehavior.SetNull);

        // RELATION MANY-TO-MANY

        // Clé primaire composée
        modelBuilder.Entity<LivreCategorie>()
            .HasKey(lc => new
            {
                lc.LivreId,
                lc.CategorieId
            });

        // Livre - LivreCategorie
        modelBuilder.Entity<LivreCategorie>()
            .HasOne(lc => lc.Livre)
            .WithMany(l => l.LivreCategories)
            .HasForeignKey(lc => lc.LivreId);

        // Categorie - LivreCategorie
        modelBuilder.Entity<LivreCategorie>()
            .HasOne(lc => lc.Categorie)
            .WithMany(c => c.LivreCategories)
            .HasForeignKey(lc => lc.CategorieId);

        // RELATION ONE-TO-ONE

        // Livre - FicheDetail
        modelBuilder.Entity<Livre>()
            .HasOne(l => l.FicheDetail)
            .WithOne(f => f.Livre)
            .HasForeignKey<FicheDetail>(f => f.LivreId);
    }
}