# GenericPdf

A lightweight, reusable .NET PDF generation library designed to simplify the creation of PDF documents using code.

The library provides generic PDF building functionality, including document creation, page management, text rendering, tables, cells, fonts and alignment.

It is designed to be reusable across multiple applications and report types without containing application-specific business logic.

## Features

- Generate PDF documents programmatically.
- Support multiple pages.
- Draw text using configurable fonts and font sizes.
- Draw tables and individual cells.
- Configure text alignment.
- Support cell background colours.
- Support borders and cell dimensions.
- Generate PDF documents as byte arrays.
- Register services using Microsoft Dependency Injection.
- Suitable for reusable NuGet package distribution.

## Installation

Install the package using the .NET CLI:

```bash
dotnet add package GenericPdf
```

Alternatively, install it through the NuGet Package Manager.

## Dependency Injection

Register the PDF services in your application's service collection.

```csharp
using GenericPdf;

builder.Services.AddGenericPdf();
```

The `AddGenericPdf()` extension method registers the services required to generate PDF documents.

## Basic Usage

Inject the PDF document service into your application service or controller.

```csharp
public class ReportService
{
    private readonly IPdfDocumentBuilder _pdfDocumentBuilder;

    public ReportService(IPdfDocumentBuilder pdfDocumentBuilder)
    {
        _pdfDocumentBuilder = pdfDocumentBuilder;
    }
}
```

## Generating a PDF Document

Create a PDF document, add pages and draw the required content.

```csharp
public byte[] GeneratePdf()
{
    var document = _pdfDocumentBuilder.CreateDocument();

    var page = document.AddPage();

    page.DrawText(
        "My PDF Report",
        30,
        800,
        PdfFont.Bold,
        16);

    return document.Build();
}
```

*Note: The example assumes the corresponding methods and overloads provided by your implementation.*

## Working with Text

Text can be positioned on a page using X and Y coordinates.

Typical text configuration includes:

- Text content.
- Horizontal position.
- Vertical position.
- Font.
- Font size.
- Text alignment.

## Working with Tables

The library supports drawing table structures using individual cells.

Cells can be configured with:

- Width.
- Height.
- Text.
- Font.
- Font size.
- Text alignment.
- Background colour.
- Border settings.

This allows applications to construct reports with different layouts without requiring the PDF library to understand the report's business requirements.

## Fonts

The library provides reusable font definitions.

Typical font styles include:

- Regular.
- Bold.
- Italic.

## Text Alignment

The library supports standard text alignment options:

- Left.
- Centre.
- Right.

## Returning PDF Files from an API

PDF documents can be returned directly from an ASP.NET Core API.

```csharp
[HttpGet("report")]
public IActionResult DownloadReport()
{
    byte[] pdf = _reportService.GeneratePdf();

    return File(
        pdf,
        "application/pdf",
        "Report.pdf");
}
```

## Architecture

GenericPdf is intended to provide PDF generation functionality only.

It should not contain:

- Application-specific DTOs.
- Database entities.
- Business rules.
- Report-specific layouts.
- Report-specific calculations.
- Application-specific wording or headings.

Individual applications should implement their own report services and use GenericPdf to construct the PDF documents.

For example:

```text
MyApplication
│
├── Services
│   ├── AF295RationIndentServices.cs
│   ├── OtherReportServices.cs
│   └── ...
│
└── References
    └── GenericPdf NuGet Package
```

This separation allows the same PDF generation library to be reused for different reports and applications.

## Requirements

- .NET
- Microsoft.Extensions.DependencyInjection.Abstractions

## License

Specify your chosen licence here.
