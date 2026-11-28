namespace BlackwaterSoftware.PdfEngine.Abstractions
{
    /// <summary>
    /// Represents an individual page within a PDF document.
    /// </summary>
    public interface IPdfPage
    {
        /// <summary>
        /// Gets the page width in PDF points.
        /// </summary>
        float Width { get; }

        /// <summary>
        /// Gets the page height in PDF points.
        /// </summary>
        float Height { get; }

        /// <summary>
        /// Gets the drawing canvas associated with this page.
        /// </summary>
        IPdfCanvas Canvas { get; }
    }
}
