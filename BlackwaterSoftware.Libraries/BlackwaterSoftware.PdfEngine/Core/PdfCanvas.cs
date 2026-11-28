using BlackwaterSoftware.PdfEngine.Abstractions;
using BlackwaterSoftware.PdfEngine.Enums;
using BlackwaterSoftware.PdfEngine.Tables;
using BlackwaterSoftware.PdfEngine.Text;
using System.Globalization;
using System.Text;

namespace BlackwaterSoftware.PdfEngine.Core
{
    /// <summary>
    /// Provides drawing operations for PDF page content, including
    /// text, cells, lines and rectangles.
    /// </summary>
    public class PdfCanvas : IPdfCanvas
    {
        private readonly StringBuilder _content = new();

        /// <summary>
        /// Gets the generated PDF drawing instructions for this canvas.
        /// </summary>
        internal string Content => _content.ToString();

        /// <summary>
        /// Draws text at the specified PDF coordinates.
        /// </summary>
        /// <param name="x">The horizontal position in points.</param>
        /// <param name="y">The vertical position in points, measured from the bottom of the page.</param>
        /// <param name="text">The text to draw.</param>
        /// <param name="font">The PDF font resource name.</param>
        /// <param name="fontSize">The font size in points.</param>
        public void DrawText(
            float x,
            float y,
            string text,
            string font = "/F1",
            float fontSize = 8f)
        {
            ArgumentNullException.ThrowIfNull(text);

            if (string.IsNullOrEmpty(text)) return;

            ValidateFont(font);
            ValidatePositive(fontSize, nameof(fontSize));

            _content.AppendLine(
                $"BT {font} {F(fontSize)} Tf 0 0 0 rg " +
                $"{F(x)} {F(y)} Td " +
                $"({PdfTextEncoder.Encode(text)}) Tj ET");
        }

        /// <summary>
        /// Draws a bordered cell with optional background colour and text alignment.
        /// </summary>
        /// <param name="x">The horizontal position of the cell.</param>
        /// <param name="yTop">The top vertical position of the cell.</param>
        /// <param name="width">The cell width in points.</param>
        /// <param name="height">The cell height in points.</param>
        /// <param name="text">The text to display inside the cell.</param>
        /// <param name="style">The visual style of the cell.</param>
        public void DrawCell(
            float x,
            float yTop,
            float width,
            float height,
            string? text,
            PdfCellStyle? style = null)
        {
            style ??= new PdfCellStyle();

            ValidatePositive(width, nameof(width));
            ValidatePositive(height, nameof(height));
            ValidatePositive(style.FontSize, nameof(style.FontSize));

            if (style.Padding < 0)
                throw new ArgumentOutOfRangeException(nameof(style.Padding));

            if (style.BorderWidth < 0)
                throw new ArgumentOutOfRangeException(nameof(style.BorderWidth));

            ValidateFont(style.Bold ? "/F2" : style.Font);

            float yBottom = yTop - height;

            // Draw the cell background.
            if (style.GreyBackground)
            {
                DrawFilledRectangle(
                    x,
                    yBottom,
                    width,
                    height,
                    0.85f,
                    0.85f,
                    0.85f);
            }
            else if (style.YellowBackground)
            {
                DrawFilledRectangle(
                    x,
                    yBottom,
                    width,
                    height,
                    1f,
                    1f,
                    0f);
            }

            // Draw the cell border.
            DrawRectangle(
                x,
                yBottom,
                width,
                height,
                style.BorderWidth);

            if (string.IsNullOrEmpty(text)) return;

            float textY = yBottom + (height - style.FontSize) / 2f + 1.5f;
            float textX = x + style.Padding;

            // This is an approximate width calculation.
            // It is suitable for basic fixed-width report layouts,
            // but does not replace proper font measurement.
            float approximateWidth = text.Length * style.FontSize * 0.48f;

            switch (style.Alignment)
            {
                case PdfTextAlign.Right:
                    textX = Math.Max(
                        x + 2f,
                        x + width - approximateWidth - style.Padding);
                    break;

                case PdfTextAlign.Center:
                    textX = Math.Max(
                        x + 2f,
                        x + (width - approximateWidth) / 2f);
                    break;
            }

            DrawText(
                textX,
                textY,
                text,
                style.Bold ? "/F2" : style.Font,
                style.FontSize);
        }

        /// <summary>
        /// Draws a line between two points.
        /// </summary>
        /// <param name="x1">The starting horizontal position.</param>
        /// <param name="y1">The starting vertical position.</param>
        /// <param name="x2">The ending horizontal position.</param>
        /// <param name="y2">The ending vertical position.</param>
        /// <param name="lineWidth">The line width in points.</param>
        public void DrawLine(
            float x1,
            float y1,
            float x2,
            float y2,
            float lineWidth = 0.5f)
        {
            ValidateNonNegative(lineWidth, nameof(lineWidth));

            _content.AppendLine(
                $"q {F(lineWidth)} w " +
                $"{F(x1)} {F(y1)} m " +
                $"{F(x2)} {F(y2)} l S Q");
        }

        /// <summary>
        /// Draws an unfilled rectangle.
        /// </summary>
        /// <param name="x">The horizontal position.</param>
        /// <param name="y">The bottom vertical position.</param>
        /// <param name="width">The rectangle width.</param>
        /// <param name="height">The rectangle height.</param>
        /// <param name="lineWidth">The border width in points.</param>
        public void DrawRectangle(
            float x,
            float y,
            float width,
            float height,
            float lineWidth = 0.5f)
        {
            ValidatePositive(width, nameof(width));
            ValidatePositive(height, nameof(height));
            ValidateNonNegative(lineWidth, nameof(lineWidth));

            _content.AppendLine(
                $"q {F(lineWidth)} w " +
                $"0 0 0 RG " +
                $"{F(x)} {F(y)} {F(width)} {F(height)} re S Q");
        }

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
        public void DrawFilledRectangle(
            float x,
            float y,
            float width,
            float height,
            float red,
            float green,
            float blue)
        {
            ValidatePositive(width, nameof(width));
            ValidatePositive(height, nameof(height));

            ValidateColour(red, nameof(red));
            ValidateColour(green, nameof(green));
            ValidateColour(blue, nameof(blue));

            _content.AppendLine(
                $"q {F(red)} {F(green)} {F(blue)} rg " +
                $"{F(x)} {F(y)} {F(width)} {F(height)} re f Q");
        }

        private static string F(float value)
        {
            if (!float.IsFinite(value))
                throw new ArgumentOutOfRangeException(nameof(value));

            return value.ToString(
                "0.###",
                CultureInfo.InvariantCulture);
        }

        private static void ValidateFont(string font)
        {
            if (font is not "/F1" and not "/F2" and not "/F3")
            {
                throw new ArgumentException(
                    "Unsupported font. Use /F1, /F2 or /F3.",
                    nameof(font));
            }
        }

        private static void ValidatePositive(float value, string name)
        {
            if (!float.IsFinite(value) || value <= 0)
                throw new ArgumentOutOfRangeException(name);
        }

        private static void ValidateNonNegative(float value, string name)
        {
            if (!float.IsFinite(value) || value < 0)
                throw new ArgumentOutOfRangeException(name);
        }

        private static void ValidateColour(float value, string name)
        {
            if (!float.IsFinite(value) || value < 0 || value > 1)
                throw new ArgumentOutOfRangeException(
                    name,
                    "Colour components must be between 0 and 1.");
        }
    }
}
