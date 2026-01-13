using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using OgretmenPerformansTakip.Models;
using OgretmenPerformansTakip.Providers;

namespace OgretmenPerformansTakip.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PdfController : ControllerBase
    {
        private readonly ReportProvider _reportProvider;

        public PdfController(ReportProvider reportProvider)
        {
            _reportProvider = reportProvider;
        }

        [HttpGet("download")]
        public async Task<IActionResult> DownloadReport()
        {
            var data = await _reportProvider.GetDetailedReportAsync();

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

                    page.Content().Column(col =>
                    {
                        // --- 1. TABLO KISMI ---
                        col.Item().PaddingTop(10).Table(table =>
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
                                static IContainer CellStyle(IContainer container) => container.DefaultTextStyle(x => x.SemiBold()).BorderBottom(1).Padding(5);
                            });

                            int rank = 1;
                            foreach (var item in data)
                            {
                                table.Cell().Element(CellStyle).Text(rank++.ToString());
                                table.Cell().Element(CellStyle).Text(item.FullName);
                                table.Cell().Element(CellStyle).Text(item.Branch ?? "-");

                                table.Cell().Element(CellStyle).Column(c => {
                                    if (item.Scores.Count > 0)
                                    {
                                        c.Item().Text(txt => {
                                            foreach (var s in item.Scores)
                                            {
                                                var color = s.Score >= 80 ? Colors.Green.Medium : (s.Score < 50 ? Colors.Red.Medium : Colors.Black);
                                                txt.Span($"[{s.CriteriaName}: ").FontSize(8);
                                                txt.Span($"{s.Score}").Bold().FontColor(color).FontSize(8);
                                                txt.Span("] ");
                                            }
                                        });
                                    }
                                    else c.Item().Text("-");
                                });

                                var scoreStyle = TextStyle.Default.SemiBold();
                                if (item.AverageScore >= 85) scoreStyle = scoreStyle.FontColor(Colors.Green.Medium);
                                else if (item.AverageScore < 50) scoreStyle = scoreStyle.FontColor(Colors.Red.Medium);

                                table.Cell().Element(CellStyle).Text(item.AverageScore.ToString("F0")).Style(scoreStyle);
                                static IContainer CellStyle(IContainer container) => container.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).AlignMiddle();
                            }
                        });

                        // --- 2. GRAFİK KISMI ---
                        col.Item().PageBreak();

                        // HATA BURADAYDI: PaddingBottom'u Text'ten ÖNCE yazdık, düzeldi.
                        col.Item().PaddingBottom(20).Text("Başarı Grafiği (Top 10)").FontSize(16).SemiBold();

                        // Grafik Alanı (Sabit Yükseklik: 400px)
                        col.Item().Height(400).Row(row =>
                        {
                            var chartData = data.Take(10).ToList();

                            foreach (var item in chartData)
                            {
                                row.RelativeItem().PaddingRight(15).Column(barCol =>
                                {
                                    float maxBarHeight = 300f;
                                    float score = (float)item.AverageScore;
                                    float barHeight = (score / 100f) * maxBarHeight;

                                    if (barHeight < 2) barHeight = 2;

                                    float emptySpace = maxBarHeight - barHeight;
                                    bool textFitsInside = barHeight >= 20;

                                    // --- ÜST KISIM (BOŞLUK) ---
                                    if (emptySpace > 0)
                                    {
                                        barCol.Item().Height(emptySpace).Column(c =>
                                        {
                                            if (!textFitsInside)
                                            {
                                                c.Item().AlignBottom().AlignCenter().PaddingBottom(2)
                                                 .Text(score.ToString("F0")).FontSize(10).SemiBold();
                                            }
                                        });
                                    }

                                    // --- ORTA KISIM (RENKLİ BAR) ---
                                    barCol.Item().Height(barHeight)
                                          .Background(GetColor(score))
                                          .Border(1).BorderColor(Colors.Black)
                                          .Column(c =>
                                          {
                                              if (textFitsInside)
                                              {
                                                  c.Item().AlignMiddle().AlignCenter()
                                                   .Text(score.ToString("F0")).FontColor(Colors.White).Bold();
                                              }
                                          });

                                    // --- ALT KISIM (İSİM) ---
                                    barCol.Item().Height(100).PaddingTop(5).Column(c =>
                                    {
                                        c.Item().AlignCenter().Text(item.FullName).FontSize(8).AlignCenter();
                                    });
                                });
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x => { x.CurrentPageNumber(); x.Span(" / "); x.TotalPages(); });
                });
            });

            var pdfBytes = document.GeneratePdf();
            return File(pdfBytes, "application/pdf", "PerformansRaporu.pdf");
        }

        private string GetColor(float score)
        {
            if (score >= 85) return Colors.Green.Medium;
            if (score >= 70) return Colors.Blue.Medium;
            if (score >= 50) return Colors.Orange.Medium;
            return Colors.Red.Medium;
        }
    }
}