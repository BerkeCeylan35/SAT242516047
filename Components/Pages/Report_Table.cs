using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Collections.Generic;

namespace OgretmenPerformansTakip.Models
{
    public static class Report_Table
    {
        // Tablo Başlık Stili
        public static IContainer CellStyle(IContainer container)
        {
            return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
        }

        // Tablo İçerik Stili
        public static IContainer CellStyleBody(IContainer container)
        {
            return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).AlignMiddle();
        }

        public static byte[] Generate(List<TeacherDetailDTO> data)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Text("Öğretmen Performans Raporu")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(30);
                            columns.ConstantColumn(120);
                            columns.ConstantColumn(80);
                            columns.RelativeColumn();
                            columns.ConstantColumn(50);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("#");
                            header.Cell().Element(CellStyle).Text("Ad Soyad");
                            header.Cell().Element(CellStyle).Text("Branş");
                            header.Cell().Element(CellStyle).Text("Alınan Notlar");
                            header.Cell().Element(CellStyle).Text("Ort.");
                        });

                        int rank = 1;
                        foreach (var item in data)
                        {
                            table.Cell().Element(CellStyleBody).Text(rank++.ToString());
                            table.Cell().Element(CellStyleBody).Text(item.FullName);
                            table.Cell().Element(CellStyleBody).Text(item.Branch ?? "-");

                            table.Cell().Element(CellStyleBody).Text(item.Scores.Count > 0 
                                ? string.Join(", ", item.Scores.Select(s => $"{s.CriteriaName}: {s.Score}")) 
                                : "-");

                            table.Cell().Element(CellStyleBody).Text(item.AverageScore.ToString("F0"));
                        }
                    });

                    page.Footer().AlignCenter().Text(x => { x.CurrentPageNumber(); x.Span(" / "); x.TotalPages(); });
                });
            });

            return document.GeneratePdf();
        }
    }
}