using System.ComponentModel.DataAnnotations.Schema;

namespace BlackwaterSoftware.TextTrace.Core.Models
{
    public sealed class Fingerprint
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid DocumentId { get; set; }
        public Guid RecipientId { get; set; }
        public string FingerprintCode { get; set; } = "";
        [NotMapped]
        public string GeneratedText { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
