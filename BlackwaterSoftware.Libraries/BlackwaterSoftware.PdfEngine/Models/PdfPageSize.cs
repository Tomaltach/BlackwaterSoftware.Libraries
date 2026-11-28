namespace BlackwaterSoftware.PdfEngine.Models
{
    /// <summary>
    /// Provides standard page dimensions for PDF documents.
    /// All dimensions are expressed in PDF points.
    /// </summary>
    public static class PdfPageSize
    {
        /// <summary>
        /// A4 portrait page dimensions.
        /// Width: 595 points. Height: 842 points.
        /// </summary>
        public static readonly (float Width, float Height) A4 = (595f, 842f);

        /// <summary>
        /// A4 landscape page dimensions.
        /// Width: 842 points. Height: 595 points.
        /// </summary>
        public static readonly (float Width, float Height) A4Landscape = (842f, 595f);

        /// <summary>
        /// US Letter portrait page dimensions.
        /// Width: 612 points. Height: 792 points.
        /// </summary>
        public static readonly (float Width, float Height) Letter = (612f, 792f);
    }
}
