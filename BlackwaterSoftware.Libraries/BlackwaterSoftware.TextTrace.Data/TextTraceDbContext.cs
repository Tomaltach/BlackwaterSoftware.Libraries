using BlackwaterSoftware.TextTrace.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BlackwaterSoftware.TextTrace.Data
{
    public sealed class TextTraceDbContext : DbContext
    {
        public TextTraceDbContext(
            DbContextOptions<TextTraceDbContext> options)
            : base(options)
        {
        }

        public DbSet<Recipient> Recipients => Set<Recipient>();

        public DbSet<Document> Documents => Set<Document>();

        public DbSet<Fingerprint> Fingerprints => Set<Fingerprint>();

        protected override void OnModelCreating(ModelBuilder model)
        {
            base.OnModelCreating(model);

            model.Entity<Recipient>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.FullName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Email)
                    .HasMaxLength(320)
                    .IsRequired();

                entity.Property(x => x.Department)
                    .HasMaxLength(150);

                entity.HasIndex(x => x.Email);
            });

            model.Entity<Document>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .HasMaxLength(250)
                    .IsRequired();

                entity.Property(x => x.OriginalTextHash)
                    .HasMaxLength(64)
                    .IsRequired();
            });

            model.Entity<Fingerprint>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => new
                {
                    x.DocumentId,
                    x.RecipientId
                }).IsUnique();

                entity.Property(x => x.FingerprintCode)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasOne<Document>()
                    .WithMany()
                    .HasForeignKey(x => x.DocumentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Recipient>()
                    .WithMany()
                    .HasForeignKey(x => x.RecipientId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
