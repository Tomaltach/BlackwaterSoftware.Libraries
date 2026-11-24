using BlackwaterSoftware.TextTrace.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BlackwaterSoftware.TextTrace.Data
{
    public sealed class DatabaseService
    {
        private readonly DbContextOptions<TextTraceDbContext> _options;

        public DatabaseService(string databasePath)
        {
            string fullPath = Path.GetFullPath(databasePath);

            Directory.CreateDirectory(
                Path.GetDirectoryName(fullPath)!);

            _options = new DbContextOptionsBuilder<TextTraceDbContext>()
                .UseSqlite($"Data Source={fullPath}")
                .Options;
        }

        private TextTraceDbContext CreateContext() => new(_options);

        public async Task InitialiseAsync()
        {
            await using var db = CreateContext();
            await db.Database.MigrateAsync();
        }

        // RECIPIENTS
        public async Task AddRecipientAsync(Recipient recipient)
        {
            await using var db = CreateContext();

            recipient.Email = recipient.Email.Trim();

            bool exists = await db.Recipients.AnyAsync(x => x.Email.ToLower() == recipient.Email.ToLower());

            if (exists)
                throw new InvalidOperationException("A recipient with this email already exists.");

            await db.Recipients.AddAsync(recipient);
            await db.SaveChangesAsync();
        }

        public async Task<List<Recipient>> GetRecipientsAsync(bool activeOnly = true)
        {
            await using var db = CreateContext();
            var query = db.Recipients.AsNoTracking();

            if (activeOnly)
                query = query.Where(x => x.IsActive);

            return await query
                .OrderBy(x => x.FullName)
                .ToListAsync();
        }

        public async Task UpdateRecipientAsync(Recipient recipient)
        {
            await using var db = CreateContext();
            db.Recipients.Update(recipient);
            await db.SaveChangesAsync();
        }

        // DOCUMENTS
        public async Task AddDocumentAsync(Document document)
        {
            await using var db = CreateContext();
            await db.Documents.AddAsync(document);
            await db.SaveChangesAsync();
        }

        public async Task<List<Document>> GetDocumentsAsync()
        {
            await using var db = CreateContext();
            return await db.Documents
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        // FINGERPRINTS
        public async Task AddFingerprintAsync(Fingerprint fingerprint)
        {
            await using var db = CreateContext();
            await db.Fingerprints.AddAsync(fingerprint);
            await db.SaveChangesAsync();
        }

        public async Task<List<Fingerprint>> GetFingerprintsAsync(Guid documentId)
        {
            await using var db = CreateContext();
            return await db.Fingerprints
                .AsNoTracking()
                .Where(x => x.DocumentId == documentId)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();
        }
    }
}
