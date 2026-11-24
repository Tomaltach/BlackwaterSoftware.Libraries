namespace BlackwaterSoftware.TextTrace.Core.Models
{
    public sealed record LeakMatch(
        Guid RecipientId,
        double Similarity,
        bool ExactMatch);
}
