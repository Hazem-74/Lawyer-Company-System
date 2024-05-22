using DashCompany.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using Microsoft.AspNetCore.Http;

namespace DashCompany.Pages.InsideCompany.Accountant
{
    public class accMainModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Fname { get; set; }
        [BindProperty(SupportsGet = true)]
        public string Lname { get; set; }
        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }
        [BindProperty(SupportsGet = true)]
        public string CompanyId { get; set; }
        public DataTable SearchResults { get; set; }
        public DataTable MFt { get; set; } // Pending Bills
        public DataTable MFt2 { get; set; } // Bills History

        [BindProperty(SupportsGet = true)]
        public string Fname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Lname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string companyId { get; set; }


        private readonly DB db;

        public accMainModel(DB db)
        {
            this.db = db;
        }

        public IActionResult OnGet(string searchTerm)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("companyId")))
            {
                return RedirectToPage("/OutsideCompany/login");
            }
            else
            {
                CompanyId = HttpContext.Session.GetString("companyId");
                Fname = HttpContext.Session.GetString("firstName");
                Lname = HttpContext.Session.GetString("lastName");

                MFt = db.retrieveAccPendingBills();
                MFt2 = db.retrieveAccBillsHistory();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                SearchTerm = searchTerm;
                SearchResults = db.AccSearchDates(searchTerm);
                if (SearchResults == null || SearchResults.Rows.Count <= 0)
                {
                    SearchResults = db.AccSearchBills(searchTerm);
                }
            }

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("companyId")))
            {
                return RedirectToPage("/OutsideCompany/login");
            }
            else
            {
                companyId = HttpContext.Session.GetString("companyId")!;
                Fname = HttpContext.Session.GetString("firstName")!;
                Lname = HttpContext.Session.GetString("lastName")!;

                
                return Page();
            }

        }
        public IActionResult OnPostForget()
        {
            HttpContext.Session.SetString("companyId", string.Empty);
            HttpContext.Session.SetString("firstName", string.Empty);
            HttpContext.Session.SetString("lastName", string.Empty);
            return RedirectToPage("/OutsideCompany/login");
        }

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    SearchTerm = searchTerm;
                    SearchResults = db.AccSearchDates(searchTerm);
                    if (SearchResults == null || SearchResults.Rows.Count <= 0)
                    {
                        SearchResults = db.AccSearchBills(searchTerm);
                    }
                }
                return Page();
            }
        }

        public IActionResult OnPostViewStatistics()
        {
            return RedirectToPage("/InsideCompany/Statistics/Statistics");
        }

        public IActionResult OnPostExportToExcel()
        {
            MFt = db.retrieveAccPendingBills();
            MFt2 = db.retrieveAccBillsHistory();

            if ((MFt == null || MFt.Rows.Count == 0) && (MFt2 == null || MFt2.Rows.Count == 0))
            {
                // Handle case where no data exists in either MFt or MFt2
                return Content("No data available to export.");
            }

            using (var package = new ExcelPackage())
            {
                // Create separate worksheets
                var pendingBillsSheet = package.Workbook.Worksheets.Add("Pending Bills");
                var billHistorySheet = package.Workbook.Worksheets.Add("Bill History");

                // Populate Pending Bills sheet
                if (MFt != null && MFt.Rows.Count > 0)
                {
                    // Add headers from DataTable columns
                    for (int col = 1; col <= MFt.Columns.Count; col++)
                    {
                        pendingBillsSheet.Cells[1, col].Value = MFt.Columns[col - 1].ColumnName;
                    }

                    // Add data from DataTable rows
                    for (int row = 2; row <= MFt.Rows.Count + 1; row++)
                    {
                        for (int col = 1; col <= MFt.Columns.Count; col++)
                        {
                            pendingBillsSheet.Cells[row, col].Value = MFt.Rows[row - 2][col - 1];
                        }
                    }

                    // Optional: Autofit columns
                    pendingBillsSheet.Cells[1, 1, MFt.Rows.Count + 1, MFt.Columns.Count].AutoFitColumns();
                }

                // Populate Bill History sheet
                if (MFt2 != null && MFt2.Rows.Count > 0)
                {
                    for (int col = 1; col <= MFt2.Columns.Count; col++)
                    {
                        billHistorySheet.Cells[1, col].Value = MFt2.Columns[col - 1].ColumnName;
                    }

                    for (int row = 2; row <= MFt2.Rows.Count + 1; row++)
                    {
                        for (int col = 1; col <= MFt2.Columns.Count; col++)
                        {
                            billHistorySheet.Cells[row, col].Value = MFt2.Rows[row - 2][col - 1];
                        }
                    }

                    billHistorySheet.Cells[1, 1, MFt2.Rows.Count + 1, MFt2.Columns.Count].AutoFitColumns();
                }

                using (var memoryStream = new MemoryStream())
                {
                    package.SaveAs(memoryStream);
                    memoryStream.Seek(0, SeekOrigin.Begin);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BillsReport.xlsx");
                }
            }
        }
    }
}
