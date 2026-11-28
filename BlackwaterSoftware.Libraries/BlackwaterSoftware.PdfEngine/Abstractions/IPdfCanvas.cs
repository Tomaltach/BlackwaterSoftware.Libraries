using BlackwaterSoftware.PdfEngine.Tables;

namespace BlackwaterSoftware.PdfEngine.Abstractions
{
    /// <summary>
    /// Provides drawing operations for PDF page content.
    /// </summary>
    public interface IPdfCanvas
    {
        /// <summary>
        /// Draws text at the specified PDF coordinates.
        /// </summary>
        /// <param name="x">The horizontal position in points.</param>
        /// <param name="y">The vertical position in points, measured from the bottom of the page.</param>
        /// <param name="text">The text to draw.</param>
        /// <param name="font">The PDF font resource name.</param>
        /// <param name="fontSize">The font size in points.</param>
        void DrawText(
            float x,
            float y,
            string text,
            string font = "/F1",
            float fontSize = 8f);

        /// <summary>
        /// Draws a bordered cell with optional background colour and text alignment.
        /// </summary>
        /// <param name="x">The horizontal position of the cell.</param>
        /// <param name="yTop">The top vertical position of the cell.</param>
        /// <param name="width">The cell width in points.</param>
        /// <param name="height">The cell height in points.</param>
        /// <param name="text">The text to display inside the cell.</param>
        /// <param name="style">The visual style of the cell.</param>
        void DrawCell(
            float x,
            float yTop,
            float width,
            float height,
            string? text,
            PdfCellStyle? style = null);

        /// <summary>
        /// Draws a line between two points.
        /// </summary>
        /// <param name="x1">The starting horizontal position.</param>
        /// <param name="y1">The starting vertical position.</param>
        /// <param name="x2">The ending horizontal position.</param>
        /// <param name="y2">The ending vertical position.</param>
        /// <param name="lineWidth">The line width in points.</param>
        void DrawLine(
            float x1,
            float y1,
            float x2,
            float y2,
            float lineWidth = 0.5f);

        /// <summary>
        /// Draws an unfilled rectangle.
        /// </summary>
        /// <param name="x">The horizontal position.</param>
        /// <param name="y">The bottom vertical position.</param>
        /// <param name="width">The rectangle width.</param>
        /// <param name="height">The rectangle height.</param>
        /// <param name="lineWidth">The border width in points.</param>
        void DrawRectangle(
            float x,
            float y,
            float width,
            float height,
            float lineWidth = 0.5f);

        /// <summary>
        /// Draws a filled rectangle using the specified RGB colour.
        /// </summary>
        /// <param name="x">The horizontal position.</param>
        /// <param name="y">The bottom vertical position.</param>
        /// <param name="width">The rectangle width.</param>
        /// <param name="height">The rectangle height.</param>
        /// <param name="red">The red colour component, between 0 and 1.</param>
        /// <param name="green">The green colour component, between 0 and 1.</param>
        /// <param name="blue">The blue colour component, between 0 and 1.</param>
        void DrawFilledRectangle(
            float x,
            float y,
            float width,
            float height,
            float red,
            float green,
            float blue);
    }
}
