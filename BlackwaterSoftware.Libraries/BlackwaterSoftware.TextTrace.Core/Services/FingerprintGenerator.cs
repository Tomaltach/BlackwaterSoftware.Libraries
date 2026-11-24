using BlackwaterSoftware.TextTrace.Core.Helpers;
using System.Security.Cryptography;
using System.Text;

namespace BlackwaterSoftware.TextTrace.Core.Services
{
    public sealed class FingerprintGenerator
    {
        private readonly byte[] _secretKey;

        public FingerprintGenerator(byte[] secretKey)
        {
            if (secretKey.Length < 32)
                throw new ArgumentException(
                    "Secret key must contain at least 32 bytes.");

            _secretKey = secretKey;
        }

        public string Generate(
            string originalText,
            Guid documentId,
            Guid recipientId)
        {
            var context = $"{documentId:N}:{recipientId:N}";

            using var hmac = new HMACSHA256(_secretKey);

            byte[] hash = hmac.ComputeHash(
                Encoding.UTF8.GetBytes(context));

            var random = new DeterministicRandom(hash);

            // Split while preserving whitespace.
            var tokens = System.Text.RegularExpressions.Regex
                .Matches(originalText, @"\s+|\S+")
                .Select(m => m.Value)
                .ToArray();

            var result = new StringBuilder();

            foreach (var token in tokens)
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    result.Append(token);
                    continue;
                }

                string word = token;

                // Apostrophe variation.
                if (word.Contains('\'') &&
                    random.Next(100) < 30)
                {
                    word = word.Replace("'", "");
                }

                result.Append(word);

                // Additional whitespace after eligible words.
                if (random.Next(100) < 12)
                {
                    result.Append(' ');
                }
            }

            return result.ToString();
        }
    }
}
