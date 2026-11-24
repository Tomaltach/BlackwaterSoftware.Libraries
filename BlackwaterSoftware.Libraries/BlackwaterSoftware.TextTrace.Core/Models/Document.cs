namespace BlackwaterSoftware.TextTrace.Core.Models
{
    public sealed class Document
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = "";
        public string OriginalTextHash { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "";
    }
}
