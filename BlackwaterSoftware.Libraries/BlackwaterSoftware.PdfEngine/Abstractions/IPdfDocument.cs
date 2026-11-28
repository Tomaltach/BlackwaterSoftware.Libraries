namespace BlackwaterSoftware.PdfEngine.Abstractions
{
    /// <summary>
    /// Represents a PDF document and provides functionality for
    /// creating pages and generating the final PDF output.
    /// </summary>
    public interface IPdfDocument
    {
        /// <summary>
        /// Gets all pages currently contained in the document.
        /// </summary>
        IReadOnlyList<IPdfPage> Pages { get; }

        /// <summary>
        /// Adds a new page using the specified dimensions.
        /// </summary>
        /// <param name="width">The page width in points.</param>
        /// <param name="height">The page height in points.</param>
        /// <returns>The newly created PDF page.</returns>
        IPdfPage AddPage(float width, float height);

        /// <summary>
        /// Adds a standard A4 portrait page.
        /// </summary>
        /// <returns>The newly created PDF page.</returns>
        IPdfPage AddA4Page();

        /// <summary>
        /// Adds a standard A4 landscape page.
        /// </summary>
        /// <returns>The newly created PDF page.</returns>
        IPdfPage AddA4LandscapePage();

        /// <summary>
        /// Generates the PDF document and returns its contents as a byte array.
        /// </summary>
        /// <returns>The generated PDF document.</returns>
        byte[] Generate();
    }
}
