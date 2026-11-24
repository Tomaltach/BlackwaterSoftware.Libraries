namespace BlackwaterSoftware.TextTrace.Models
{
    public sealed record LeakMatch(
        Guid RecipientId,
        double Similarity,
        bool ExactMatch);
}
