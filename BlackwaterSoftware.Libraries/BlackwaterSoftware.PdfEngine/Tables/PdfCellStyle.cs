using BlackwaterSoftware.PdfEngine.Enums;

namespace BlackwaterSoftware.PdfEngine.Tables
{
    /// <summary>
    /// Defines the visual styling applied when drawing a cell in a PDF document.
    /// </summary>
    public class PdfCellStyle
    {
        /// <summary>
        /// Gets or sets the PDF font resource name.
        /// Supported fonts are /F1 (Helvetica), /F2 (Helvetica Bold)
        /// and /F3 (Helvetica Oblique).
        /// </summary>
        public string Font { get; set; } = "/F1";

        /// <summary>
        /// Gets or sets the font size in PDF points.
        /// </summary>
        public float FontSize { get; set; } = 7.5f;

        /// <summary>
        /// Gets or sets the horizontal alignment of the cell text.
        /// </summary>
        public PdfTextAlign Alignment { get; set; } = PdfTextAlign.Left;

        /// <summary>
        /// Gets or sets whether the cell text should be bold.
        /// When enabled, the bold font takes precedence over the Font property.
        /// </summary>
        public bool Bold { get; set; }

        /// <summary>
        /// Gets or sets whether the cell should have a grey background.
        /// </summary>
        public bool GreyBackground { get; set; }

        /// <summary>
        /// Gets or sets whether the cell should have a yellow background.
        /// </summary>
        public bool YellowBackground { get; set; }

        /// <summary>
        /// Gets or sets the horizontal padding inside the cell in points.
        /// </summary>
        public float Padding { get; set; } = 3f;

        /// <summary>
        /// Gets or sets the cell border width in points.
        /// </summary>
        public float BorderWidth { get; set; } = 0.5f;
    }
}
