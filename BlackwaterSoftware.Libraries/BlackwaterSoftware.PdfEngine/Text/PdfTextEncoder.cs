using System.Text;

namespace BlackwaterSoftware.PdfEngine.Text
{
    /// <summary>
    /// Provides internal functionality for encoding and escaping PDF text strings.
    /// </summary>
    internal static class PdfTextEncoder
    {
        /// <summary>
        /// Escapes text so that it can safely be written inside a PDF text string.
        /// </summary>
        /// <param name="value">The original text value.</param>
        /// <returns>The escaped PDF text string.</returns>
        public static string Encode(string value)
        {
            var result = new StringBuilder();

            foreach (char c in value)
            {
                switch (c)
                {
                    case '\\':
                        result.Append(@"\\");
                        break;

                    case '(':
                        result.Append(@"\(");
                        break;

                    case ')':
                        result.Append(@"\)");
                        break;

                    case '\r':
                        result.Append(@"\r");
                        break;

                    case '\n':
                        result.Append(@"\n");
                        break;

                    case '\t':
                        result.Append(@"\t");
                        break;

                    default:
                        if (c >= 32 && c <= 126)
                        {
                            result.Append(c);
                        }
                        else if (c <= 255)
                        {
                            result.Append('\\');
                            result.Append(
                                Convert.ToString(c, 8)!.PadLeft(3, '0'));
                        }
                        else
                        {
                            // Unsupported characters are replaced.
                            result.Append('?');
                        }

                        break;
                }
            }

            return result.ToString();
        }

        /// <summary>
        /// Converts PDF text content to a single-byte representation.
        /// </summary>
        /// <param name="value">The PDF text content.</param>
        /// <returns>The encoded bytes.</returns>
        public static byte[] GetBytes(string value) => Encoding.Latin1.GetBytes(value);
    }
}
