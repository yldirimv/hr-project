using ClosedXML.Excel;
using HRProject.Data.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HRProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReportController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReportController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            return View();
        }

        // ==================== PERSONEL RAPORU ====================

        public IActionResult EmployeeExcel()
        {
            var employees = _unitOfWork.Employee
                .GetAll(includeProperties: "Department,Position");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Personel Listesi");

            // Başlık satırı
            worksheet.Cell(1, 1).Value = "Ad Soyad";
            worksheet.Cell(1, 2).Value = "TC Kimlik No";
            worksheet.Cell(1, 3).Value = "Departman";
            worksheet.Cell(1, 4).Value = "Pozisyon";
            worksheet.Cell(1, 5).Value = "İşe Başlama";
            worksheet.Cell(1, 6).Value = "Maaş";
            worksheet.Cell(1, 7).Value = "Durum";

            // Başlık stili
            var headerRow = worksheet.Range("A1:G1");
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#534AB7");
            headerRow.Style.Font.FontColor = XLColor.White;

            // Veri satırları
            int row = 2;
            foreach (var emp in employees)
            {
                worksheet.Cell(row, 1).Value = emp.FullName;
                worksheet.Cell(row, 2).Value = emp.TCNo ?? "-";
                worksheet.Cell(row, 3).Value = emp.Department?.DepartmentName ?? "-";
                worksheet.Cell(row, 4).Value = emp.Position?.PositionName ?? "-";
                worksheet.Cell(row, 5).Value = emp.HireDate.ToString("dd.MM.yyyy");
                worksheet.Cell(row, 6).Value = emp.BaseSalary;
                worksheet.Cell(row, 7).Value = emp.IsActive ? "Aktif" : "Pasif";
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Personel_Listesi.xlsx");
        }

        public IActionResult EmployeePdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var employees = _unitOfWork.Employee
                .GetAll(includeProperties: "Department,Position").ToList();

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Text("Personel Listesi Raporu")
                        .FontSize(16).Bold().FontColor(Colors.Purple.Medium);

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                        });

                        // Başlıklar
                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Ad Soyad").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Departman").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Pozisyon").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("İşe Başlama").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Durum").FontColor(Colors.White).Bold();
                        });

                        // Veriler
                        foreach (var emp in employees)
                        {
                            var bg = employees.IndexOf(emp) % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;
                            table.Cell().Background(bg).Padding(5).Text(emp.FullName);
                            table.Cell().Background(bg).Padding(5).Text(emp.Department?.DepartmentName ?? "-");
                            table.Cell().Background(bg).Padding(5).Text(emp.Position?.PositionName ?? "-");
                            table.Cell().Background(bg).Padding(5).Text(emp.HireDate.ToString("dd.MM.yyyy"));
                            table.Cell().Background(bg).Padding(5).Text(emp.IsActive ? "Aktif" : "Pasif");
                        }
                    });

                    page.Footer().AlignRight().Text(x =>
                    {
                        x.Span("Sayfa ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });

            var pdfBytes = pdf.GeneratePdf();
            return File(pdfBytes, "application/pdf", "Personel_Listesi.pdf");
        }

        // ==================== BORDRO RAPORU ====================

        public IActionResult PayrollExcel(int month, int year)
        {
            var payrolls = _unitOfWork.Payroll
                .GetAll(x => x.Month == month && x.Year == year, includeProperties: "Employee");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Bordro Raporu");

            var monthName = new System.Globalization.CultureInfo("tr-TR").DateTimeFormat.GetMonthName(month);
            worksheet.Cell(1, 1).Value = $"{monthName} {year} Bordro Raporu";
            worksheet.Range("A1:F1").Merge();
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 14;

            worksheet.Cell(2, 1).Value = "Ad Soyad";
            worksheet.Cell(2, 2).Value = "Brüt Maaş";
            worksheet.Cell(2, 3).Value = "Kesintiler";
            worksheet.Cell(2, 4).Value = "Net Maaş";
            worksheet.Cell(2, 5).Value = "Ödeme Tarihi";

            var headerRow = worksheet.Range("A2:E2");
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#534AB7");
            headerRow.Style.Font.FontColor = XLColor.White;

            int row = 3;
            decimal totalNet = 0;
            foreach (var p in payrolls)
            {
                worksheet.Cell(row, 1).Value = p.Employee?.FullName ?? "-";
                worksheet.Cell(row, 2).Value = p.GrossSalary;
                worksheet.Cell(row, 3).Value = p.Deductions;
                worksheet.Cell(row, 4).Value = p.NetSalary;
                worksheet.Cell(row, 5).Value = p.PaymentDate.ToString("dd.MM.yyyy");
                totalNet += p.NetSalary;
                row++;
            }

            // Toplam satırı
            worksheet.Cell(row, 1).Value = "TOPLAM";
            worksheet.Cell(row, 4).Value = totalNet;
            worksheet.Range($"A{row}:E{row}").Style.Font.Bold = true;
            worksheet.Range($"A{row}:E{row}").Style.Fill.BackgroundColor = XLColor.FromHtml("#EEEDFE");

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Bordro_{monthName}_{year}.xlsx");
        }

        public IActionResult PayrollPdf(int month, int year)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var payrolls = _unitOfWork.Payroll
                .GetAll(x => x.Month == month && x.Year == year, includeProperties: "Employee").ToList();

            var monthName = new System.Globalization.CultureInfo("tr-TR").DateTimeFormat.GetMonthName(month);

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text($"{monthName} {year} Bordro Raporu")
                            .FontSize(16).Bold().FontColor(Colors.Purple.Medium);
                        col.Item().Text($"Toplam Çalışan: {payrolls.Count}")
                            .FontSize(10).FontColor(Colors.Grey.Medium);
                    });

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Ad Soyad").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Brüt").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Kesinti").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Net").FontColor(Colors.White).Bold();
                        });

                        foreach (var p in payrolls)
                        {
                            var bg = payrolls.IndexOf(p) % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;
                            table.Cell().Background(bg).Padding(5).Text(p.Employee?.FullName ?? "-");
                            table.Cell().Background(bg).Padding(5).Text(p.GrossSalary.ToString("N2") + " ₺");
                            table.Cell().Background(bg).Padding(5).Text(p.Deductions.ToString("N2") + " ₺");
                            table.Cell().Background(bg).Padding(5).Text(p.NetSalary.ToString("N2") + " ₺");
                        }
                    });

                    page.Footer().AlignRight().Text(x =>
                    {
                        x.Span("Sayfa ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });

            var pdfBytes = pdf.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"Bordro_{monthName}_{year}.pdf");
        }

        // ==================== İZİN RAPORU ====================

        public IActionResult LeaveExcel()
        {
            var leaves = _unitOfWork.LeaveRequest
                .GetAll(includeProperties: "Employee");

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("İzin Talepleri");

            worksheet.Cell(1, 1).Value = "Ad Soyad";
            worksheet.Cell(1, 2).Value = "İzin Türü";
            worksheet.Cell(1, 3).Value = "Başlangıç";
            worksheet.Cell(1, 4).Value = "Bitiş";
            worksheet.Cell(1, 5).Value = "Talep Tarihi";
            worksheet.Cell(1, 6).Value = "Durum";
            worksheet.Cell(1, 7).Value = "Açıklama";

            var headerRow = worksheet.Range("A1:G1");
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#534AB7");
            headerRow.Style.Font.FontColor = XLColor.White;

            int row = 2;
            foreach (var leave in leaves.OrderByDescending(x => x.RequestDate))
            {
                worksheet.Cell(row, 1).Value = leave.Employee?.FullName ?? "-";
                worksheet.Cell(row, 2).Value = leave.LeaveType;
                worksheet.Cell(row, 3).Value = leave.StartDate.ToString("dd.MM.yyyy");
                worksheet.Cell(row, 4).Value = leave.EndDate.ToString("dd.MM.yyyy");
                worksheet.Cell(row, 5).Value = leave.RequestDate.ToString("dd.MM.yyyy");
                worksheet.Cell(row, 6).Value = leave.Status;
                worksheet.Cell(row, 7).Value = leave.Reason ?? "-";
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Izin_Raporu.xlsx");
        }

        public IActionResult LeavePdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var leaves = _unitOfWork.LeaveRequest
                .GetAll(includeProperties: "Employee")
                .OrderByDescending(x => x.RequestDate).ToList();

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Text("İzin Talepleri Raporu")
                        .FontSize(16).Bold().FontColor(Colors.Purple.Medium);

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Ad Soyad").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("İzin Türü").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Başlangıç").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Bitiş").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Purple.Medium).Padding(5).Text("Durum").FontColor(Colors.White).Bold();
                        });

                        foreach (var leave in leaves)
                        {
                            var bg = leaves.IndexOf(leave) % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;
                            table.Cell().Background(bg).Padding(5).Text(leave.Employee?.FullName ?? "-");
                            table.Cell().Background(bg).Padding(5).Text(leave.LeaveType);
                            table.Cell().Background(bg).Padding(5).Text(leave.StartDate.ToString("dd.MM.yyyy"));
                            table.Cell().Background(bg).Padding(5).Text(leave.EndDate.ToString("dd.MM.yyyy"));
                            table.Cell().Background(bg).Padding(5).Text(leave.Status);
                        }
                    });

                    page.Footer().AlignRight().Text(x =>
                    {
                        x.Span("Sayfa ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });

            var pdfBytes = pdf.GeneratePdf();
            return File(pdfBytes, "application/pdf", "Izin_Raporu.pdf");
        }
    }
}