using BlackwaterSoftware.PdfEngine.Abstractions;
using BlackwaterSoftware.PdfEngine.Models;
using BlackwaterSoftware.PdfEngine.Text;
using System.Text;

namespace BlackwaterSoftware.PdfEngine.Core
{
    /// <summary>
    /// Represents a PDF document and provides functionality for creating
    /// pages and generating the final PDF output.
    /// </summary>
    public class PdfDocument : IPdfDocument
    {
        private readonly List<PdfPage> _pages = new();

        /// <summary>
        /// Gets all pages currently contained in the document.
        /// </summary>
        public IReadOnlyList<IPdfPage> Pages => _pages;

        /// <summary>
        /// Adds a new page using the specified dimensions.
        /// </summary>
        /// <param name="width">The page width in points.</param>
        /// <param name="height">The page height in points.</param>
        /// <returns>The newly created PDF page.</returns>
        public PdfPage AddPage(float width, float height)
        {
            var page = new PdfPage(width, height);
            _pages.Add(page);
            return page;
        }

        /// <summary>
        /// Adds a standard A4 portrait page.
        /// </summary>
        /// <returns>The newly created PDF page.</returns>
        public PdfPage AddA4Page()
        {
            return AddPage(
                PdfPageSize.A4.Width,
                PdfPageSize.A4.Height);
        }

        /// <summary>
        /// Adds a standard A4 landscape page.
        /// </summary>
        /// <returns>The newly created PDF page.</returns>
        public PdfPage AddA4LandscapePage()
        {
            return AddPage(
                PdfPageSize.A4Landscape.Width,
                PdfPageSize.A4Landscape.Height);
        }

        IPdfPage IPdfDocument.AddPage(float width, float height) => AddPage(width, height);
        IPdfPage IPdfDocument.AddA4Page() => AddA4Page();
        IPdfPage IPdfDocument.AddA4LandscapePage() => AddA4LandscapePage();

        /// <summary>
        /// Generates the PDF document and returns its contents as a byte array.
        /// </summary>
        /// <returns>The generated PDF document.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the document does not contain any pages.
        /// </exception>
        public byte[] Generate()
        {
            if (_pages.Count == 0)
                throw new InvalidOperationException("A PDF document must contain at least one page.");

            var objects = new List<byte[]>();

            // Object 1: PDF catalog.
            objects.Add(Ascii("<< /Type /Catalog /Pages 2 0 R >>"));

            // Object 2: PDF page collection.
            var pageReferences = new StringBuilder();

            for (int i = 0; i < _pages.Count; i++)
            {
                int pageObjectId = 3 + (i * 2);
                pageReferences.Append($"{pageObjectId} 0 R ");
            }

            objects.Add(Ascii(
                $"<< /Type /Pages " +
                $"/Kids [{pageReferences}] " +
                $"/Count {_pages.Count} >>"));

            // Font object references.
            int font1ObjectId = 3 + (_pages.Count * 2);
            int font2ObjectId = font1ObjectId + 1;
            int font3ObjectId = font2ObjectId + 1;

            // Create page and content objects.
            for (int i = 0; i < _pages.Count; i++)
            {
                var page = _pages[i];

                int pageObjectId = 3 + (i * 2);
                int contentObjectId = pageObjectId + 1;

                // Page object.
                objects.Add(Ascii(
                    $"<< /Type /Page " +
                    $"/Parent 2 0 R " +
                    $"/MediaBox [0 0 {F(page.Width)} {F(page.Height)}] " +
                    $"/Resources << /Font << " +
                    $"/F1 {font1ObjectId} 0 R " +
                    $"/F2 {font2ObjectId} 0 R " +
                    $"/F3 {font3ObjectId} 0 R " +
                    $">> >> " +
                    $"/Contents {contentObjectId} 0 R >>"));

                // Page content stream.
                byte[] stream = PdfTextEncoder.GetBytes(page.Canvas.Content);

                objects.Add(BuildStreamObject(stream));
            }

            // Standard PDF fonts.
            objects.Add(Ascii(
                "<< /Type /Font /Subtype /Type1 " +
                "/BaseFont /Helvetica " +
                "/Encoding /WinAnsiEncoding >>"));

            objects.Add(Ascii(
                "<< /Type /Font /Subtype /Type1 " +
                "/BaseFont /Helvetica-Bold " +
                "/Encoding /WinAnsiEncoding >>"));

            objects.Add(Ascii(
                "<< /Type /Font /Subtype /Type1 " +
                "/BaseFont /Helvetica-Oblique " +
                "/Encoding /WinAnsiEncoding >>"));

            return BuildPdf(objects);
        }

        /// <summary>
        /// Builds a PDF stream object.
        /// </summary>
        /// <param name="stream">The stream content.</param>
        /// <returns>The complete PDF stream object.</returns>
        private static byte[] BuildStreamObject(byte[] stream)
        {
            using var ms = new MemoryStream();

            WriteAscii(
                ms,
                $"<< /Length {stream.Length} >>\nstream\n");

            ms.Write(stream, 0, stream.Length);

            WriteAscii(ms, "\nendstream");

            return ms.ToArray();
        }

        /// <summary>
        /// Combines PDF objects into a complete PDF document.
        /// </summary>
        /// <param name="objects">The PDF objects.</param>
        /// <returns>The generated PDF bytes.</returns>
        private static byte[] BuildPdf(List<byte[]> objects)
        {
            using var ms = new MemoryStream();

            WriteAscii(ms, "%PDF-1.4\n");

            var offsets = new List<long>
            {
                0
            };

            // Write PDF objects.
            for (int i = 0; i < objects.Count; i++)
            {
                offsets.Add(ms.Position);

                WriteAscii(
                    ms,
                    $"{i + 1} 0 obj\n");

                ms.Write(
                    objects[i],
                    0,
                    objects[i].Length);

                WriteAscii(ms, "\nendobj\n");
            }

            // Cross-reference table position.
            long xrefPosition = ms.Position;

            WriteAscii(
                ms,
                $"xref\n0 {objects.Count + 1}\n");

            // Free object.
            WriteAscii(
                ms,
                "0000000000 65535 f \n");

            // Object offsets.
            for (int i = 1; i < offsets.Count; i++)
            {
                WriteAscii(
                    ms,
                    $"{offsets[i]:D10} 00000 n \n");
            }

            // Trailer.
            WriteAscii(
                ms,
                $"trailer\n" +
                $"<< /Size {objects.Count + 1} /Root 1 0 R >>\n");

            // Start cross-reference table.
            WriteAscii(
                ms,
                $"startxref\n{xrefPosition}\n%%EOF");

            return ms.ToArray();
        }

        /// <summary>
        /// Converts ASCII text into bytes.
        /// </summary>
        /// <param name="value">The text to convert.</param>
        /// <returns>The ASCII byte array.</returns>
        private static byte[] Ascii(string value) => Encoding.ASCII.GetBytes(value);

        /// <summary>
        /// Writes ASCII text into a stream.
        /// </summary>
        /// <param name="stream">The destination stream.</param>
        /// <param name="value">The text to write.</param>
        private static void WriteAscii(Stream stream, string value)
        {
            byte[] bytes = Ascii(value);

            stream.Write(
                bytes,
                0,
                bytes.Length);
        }

        /// <summary>
        /// Formats numeric values using invariant culture.
        /// </summary>
        /// <param name="value">The numeric value.</param>
        /// <returns>The formatted numeric string.</returns>
        private static string F(float value)
        {
            if (!float.IsFinite(value))
                throw new ArgumentOutOfRangeException(nameof(value));

            return value.ToString(
                "0.###",
                System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
