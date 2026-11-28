using BlackwaterSoftware.PdfEngine.Abstractions;

namespace BlackwaterSoftware.PdfEngine.Core
{
    /// <summary>
    /// Represents an individual page within a PDF document.
    /// Each page contains its own drawing canvas.
    /// </summary>
    public class PdfPage : IPdfPage
    {
        /// <summary>
        /// Gets the page width in PDF points.
        /// </summary>
        public float Width { get; }

        /// <summary>
        /// Gets the page height in PDF points.
        /// </summary>
        public float Height { get; }

        /// <summary>
        /// Gets the drawing canvas associated with this page.
        /// </summary>
        public PdfCanvas Canvas { get; }

        /// <summary>
        /// Gets the drawing canvas through the page abstraction.
        /// </summary>
        IPdfCanvas IPdfPage.Canvas => Canvas;

        /// <summary>
        /// Initialises a new PDF page with the specified dimensions.
        /// </summary>
        /// <param name="width">The page width in points.</param>
        /// <param name="height">The page height in points.</param>
        internal PdfPage(float width, float height)
        {
            if (!float.IsFinite(width) || width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));

            if (!float.IsFinite(height) || height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            Width = width;
            Height = height;

            Canvas = new PdfCanvas();
        }
    }
}
