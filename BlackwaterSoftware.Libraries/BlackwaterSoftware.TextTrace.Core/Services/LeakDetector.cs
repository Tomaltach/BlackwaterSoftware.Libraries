using BlackwaterSoftware.TextTrace.Core.Models;

namespace BlackwaterSoftware.TextTrace.Core.Services
{
    public sealed class LeakDetector
    {
        public IReadOnlyList<LeakMatch> FindMatches(
            string suspectedText,
            IEnumerable<(Guid RecipientId, string Text)> versions)
        {
            var results = new List<LeakMatch>();

            string suspected = Normalize(suspectedText);

            foreach (var version in versions)
            {
                string candidate = Normalize(version.Text);

                bool exact = suspected == candidate;

                double similarity = CalculateSimilarity(suspected, candidate);

                results.Add(new LeakMatch(
                    version.RecipientId,
                    similarity,
                    exact));
            }

            return results
                .OrderByDescending(x => x.Similarity)
                .ToList();
        }

        private static string Normalize(string text)
        {
            return text
                .Replace("\r\n", "\n")
                .Replace('\r', '\n');
        }

        private static double CalculateSimilarity(
            string first,
            string second)
        {
            if (first == second) return 100;
            if (first.Length == 0 || second.Length == 0) return 0;

            // Keep the calculation bounded for large documents.
            if ((long)first.Length * second.Length > 4_000_000) return 0;

            int[] previous = new int[second.Length + 1];
            int[] current = new int[second.Length + 1];

            for (int j = 0; j <= second.Length; j++)
                previous[j] = j;

            for (int i = 1; i <= first.Length; i++)
            {
                current[0] = i;

                for (int j = 1; j <= second.Length; j++)
                {
                    int cost = first[i - 1] == second[j - 1]
                        ? 0 : 1;

                    current[j] = Math.Min(
                        Math.Min(
                            current[j - 1] + 1,
                            previous[j] + 1),
                        previous[j - 1] + cost);
                }

                (previous, current) = (current, previous);
            }

            int distance = previous[second.Length];

            return 100.0 * (
                1.0 - (double)distance /
                Math.Max(first.Length, second.Length));
        }
    }
}
