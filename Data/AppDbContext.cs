using Microsoft.EntityFrameworkCore;
using STB_API.Models;

namespace STB_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // --- Tables Principales ---
        public DbSet<User> Users { get; set; }
        public DbSet<CompteBancaire> Comptes { get; set; }
        public DbSet<CarteBancaire> Cartes { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<TransferFlash> TransfersFlash { get; set; }
        public DbSet<Facture> Factures { get; set; }
        public DbSet<Reclamation> Reclamations { get; set; }
        public DbSet<SystemeAi> SystemeAis { get; set; }
        public DbSet<Beneficiaire> Beneficiaires { get; set; }
        public DbSet<OperationCarte> OperationCartes { get; set; }

        // ✅ El FaceIdBypassConfig NA77INAH bch el build yet3adda mrigel

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuration Table OperationCarte
            modelBuilder.Entity<OperationCarte>()
                .ToTable("operation_carte");

            // Relation User <-> CompteBancaire
            modelBuilder.Entity<User>()
                .HasOne(u => u.Compte)
                .WithOne(c => c.User)
                .HasForeignKey<CompteBancaire>(c => c.CinUser)
                .IsRequired(false);

            // Relation Compte <-> Cartes
            modelBuilder.Entity<CompteBancaire>()
                .HasMany(c => c.Cartes)
                .WithOne(ca => ca.Compte)
                .HasForeignKey(ca => ca.NumeroCompte);

            // Relation Compte <-> Transactions
            modelBuilder.Entity<CompteBancaire>()
                .HasMany(c => c.Transactions)
                .WithOne(t => t.Compte)
                .HasForeignKey(t => t.NumeroCompte);

            // Relation Transaction <-> TransferFlash
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.TransferFlash)
                .WithOne(tf => tf.Transaction)
                .HasForeignKey<TransferFlash>(tf => tf.IdTransaction)
                .IsRequired(false);

            // Relation Compte <-> Factures
            modelBuilder.Entity<CompteBancaire>()
                .HasMany(c => c.Factures)
                .WithOne(f => f.Compte)
                .HasForeignKey(f => f.NumeroCompte);

            // Relation User <-> Reclamations
            modelBuilder.Entity<User>()
                .HasMany(u => u.Reclamations)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.CinUser);

            // Mapping noms de colonnes (Database Alignment)
            modelBuilder.Entity<Transaction>()
                .Property(t => t.TypeTransaction)
                .HasColumnName("Type transaction");

            modelBuilder.Entity<Transaction>()
                .Property(t => t.DateTransaction)
                .HasColumnName("Date transaction");

            modelBuilder.Entity<User>()
                .Property(u => u.DateNaissance)
                .HasColumnName("Date naissance");

            modelBuilder.Entity<TransferFlash>()
                .Property(tf => tf.NomBeneficier)
                .HasColumnName("nom_beneficier");
        }
    }
}