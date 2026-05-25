using LanguageSchool.Application.Abstractions;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LanguageSchool.Infrastructure.Services;

public sealed class PdfService : IPdfService
{
    static PdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerateEnrollmentCertificate(EnrollmentCertificateData data)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header()
                    .Column(column =>
                    {
                        column.Item().AlignCenter().Text("LANGUAGE SCHOOL")
                            .Bold().FontSize(24).FontColor(Colors.Blue.Darken2);

                        column.Item().AlignCenter().PaddingTop(5).Text("Potvrda o upisu na kurs")
                            .SemiBold().FontSize(18);

                        column.Item().PaddingTop(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    });

                page.Content()
                    .PaddingVertical(25)
                    .Column(column =>
                    {
                        column.Spacing(15);

                        column.Item().AlignRight().Text($"Broj potvrde: {data.CertificateNumber}")
                            .FontSize(10).FontColor(Colors.Grey.Darken1);

                        column.Item().PaddingTop(20).Text(text =>
                        {
                            text.Span("Ovim potvrdjujemo da je ");
                            text.Span(data.StudentName).Bold();
                            text.Span($" ({data.StudentEmail}) uspjesno upisan/a na kurs:");
                        });

                        column.Item().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(15).Column(courseColumn =>
                        {
                            courseColumn.Spacing(8);

                            courseColumn.Item().Text(data.CourseName)
                                .Bold().FontSize(16).FontColor(Colors.Blue.Darken1);

                            courseColumn.Item().Row(row =>
                            {
                                row.RelativeItem().Text(text =>
                                {
                                    text.Span("Datum kursa: ").SemiBold();
                                    text.Span(data.CourseDate.ToString("dd.MM.yyyy"));
                                });
                            });

                            if (!string.IsNullOrEmpty(data.ProfessorName))
                            {
                                courseColumn.Item().Row(row =>
                                {
                                    row.RelativeItem().Text(text =>
                                    {
                                        text.Span("Profesor: ").SemiBold();
                                        text.Span(data.ProfessorName);
                                    });
                                });
                            }

                            if (data.DurationInHours.HasValue)
                            {
                                courseColumn.Item().Row(row =>
                                {
                                    row.RelativeItem().Text(text =>
                                    {
                                        text.Span("Trajanje: ").SemiBold();
                                        text.Span($"{data.DurationInHours} sati");
                                    });
                                });
                            }
                        });

                        column.Item().PaddingTop(15).Column(detailsColumn =>
                        {
                            detailsColumn.Spacing(8);

                            detailsColumn.Item().Text(text =>
                            {
                                text.Span("Datum upisa: ").SemiBold();
                                text.Span(data.EnrollmentDate.ToString("dd.MM.yyyy"));
                            });

                            detailsColumn.Item().Text(text =>
                            {
                                text.Span("Status placanja: ").SemiBold();
                                text.Span(data.IsPaid ? "Placeno" : "Nije placeno")
                                    .FontColor(data.IsPaid ? Colors.Green.Darken1 : Colors.Orange.Darken1);
                            });
                        });

                        column.Item().PaddingTop(40).Row(row =>
                        {
                            row.RelativeItem();
                            row.ConstantItem(200).Column(sigColumn =>
                            {
                                sigColumn.Item().LineHorizontal(1);
                                sigColumn.Item().PaddingTop(5).AlignCenter().Text("Potpis i pecat")
                                    .FontSize(10).FontColor(Colors.Grey.Darken1);
                            });
                        });
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Dokument generisan: ").FontSize(9).FontColor(Colors.Grey.Medium);
                        text.Span(DateTime.UtcNow.ToString("dd.MM.yyyy HH:mm")).FontSize(9).FontColor(Colors.Grey.Medium);
                    });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] GenerateCourseListReport(CourseListReportData data)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1.5f, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header()
                    .Column(column =>
                    {
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(leftCol =>
                            {
                                leftCol.Item().Text("LANGUAGE SCHOOL")
                                    .Bold().FontSize(20).FontColor(Colors.Blue.Darken2);
                                leftCol.Item().Text(data.ReportTitle)
                                    .SemiBold().FontSize(14);
                            });

                            row.ConstantItem(200).AlignRight().Column(rightCol =>
                            {
                                rightCol.Item().Text($"Datum izvjestaja: {data.GeneratedAt:dd.MM.yyyy}")
                                    .FontSize(9);
                                if (!string.IsNullOrEmpty(data.FilterCategory))
                                {
                                    rightCol.Item().Text($"Kategorija: {data.FilterCategory}")
                                        .FontSize(9);
                                }
                                rightCol.Item().Text($"Ukupno kurseva: {data.Courses.Count}")
                                    .FontSize(9).Bold();
                            });
                        });

                        column.Item().PaddingTop(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    });

                page.Content()
                    .PaddingVertical(15)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(30);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(2f);
                            columns.RelativeColumn(0.8f);
                            columns.RelativeColumn(0.8f);
                            columns.RelativeColumn(0.8f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Blue.Darken2).Padding(5)
                                .Text("#").Bold().FontColor(Colors.White).FontSize(9);
                            header.Cell().Background(Colors.Blue.Darken2).Padding(5)
                                .Text("Naziv kursa").Bold().FontColor(Colors.White).FontSize(9);
                            header.Cell().Background(Colors.Blue.Darken2).Padding(5)
                                .Text("Kategorija").Bold().FontColor(Colors.White).FontSize(9);
                            header.Cell().Background(Colors.Blue.Darken2).Padding(5)
                                .Text("Tip").Bold().FontColor(Colors.White).FontSize(9);
                            header.Cell().Background(Colors.Blue.Darken2).Padding(5)
                                .Text("Datum").Bold().FontColor(Colors.White).FontSize(9);
                            header.Cell().Background(Colors.Blue.Darken2).Padding(5)
                                .Text("Profesor").Bold().FontColor(Colors.White).FontSize(9);
                            header.Cell().Background(Colors.Blue.Darken2).Padding(5)
                                .Text("Sati").Bold().FontColor(Colors.White).FontSize(9);
                            header.Cell().Background(Colors.Blue.Darken2).Padding(5)
                                .Text("Casovi").Bold().FontColor(Colors.White).FontSize(9);
                            header.Cell().Background(Colors.Blue.Darken2).Padding(5)
                                .Text("Upisani").Bold().FontColor(Colors.White).FontSize(9);
                        });

                        int rowNum = 1;
                        foreach (var course in data.Courses)
                        {
                            var bgColor = rowNum % 2 == 0 ? Colors.Grey.Lighten4 : Colors.White;

                            table.Cell().Background(bgColor).Padding(4).Text(rowNum.ToString()).FontSize(9);
                            table.Cell().Background(bgColor).Padding(4).Text(course.Name).FontSize(9);
                            table.Cell().Background(bgColor).Padding(4).Text(course.CategoryName).FontSize(9);
                            table.Cell().Background(bgColor).Padding(4).Text(course.CourseType ?? "-").FontSize(9);
                            table.Cell().Background(bgColor).Padding(4).Text(course.CourseDate.ToString("dd.MM.yyyy")).FontSize(9);
                            table.Cell().Background(bgColor).Padding(4).Text(course.ProfessorName ?? "-").FontSize(9);
                            table.Cell().Background(bgColor).Padding(4).Text(course.DurationInHours?.ToString() ?? "-").FontSize(9);
                            table.Cell().Background(bgColor).Padding(4).Text(course.NumberOfClasses?.ToString() ?? "-").FontSize(9);
                            table.Cell().Background(bgColor).Padding(4).Text(course.EnrolledCount.ToString()).FontSize(9);

                            rowNum++;
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Stranica ");
                        text.CurrentPageNumber();
                        text.Span(" od ");
                        text.TotalPages();
                        text.Span(" | Generisano: ").FontSize(8).FontColor(Colors.Grey.Medium);
                        text.Span(DateTime.UtcNow.ToString("dd.MM.yyyy HH:mm")).FontSize(8).FontColor(Colors.Grey.Medium);
                    });
            });
        });

        return document.GeneratePdf();
    }
}
