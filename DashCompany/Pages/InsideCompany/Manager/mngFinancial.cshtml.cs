using DashCompany.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace DashCompany.Pages.InsideCompany.Manager
{
    public class mngFinancialModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }
        public DataTable SearchResults { get; set; }
        public DataTable MFt { get; set; }
        public DataTable MFt2 { get; set; }
        private readonly DB db;

        public mngFinancialModel(DB db)
        {
            this.db = db;
        }

        public void OnGet(string searchTerm)
        {
            MFt = db.retrievePendingBills();
            MFt2 = db.retrieveBillsHistory();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                SearchTerm = searchTerm;
                SearchResults = db.SearchBills(searchTerm);
            }
        }
        public IActionResult OnPostViewStatistics()
        {
            return RedirectToPage("/InsideCompany/Statistics/Statistics");
        }

        public IActionResult OnPostAcceptBill(int billId)
        {
            db.acceptBill(billId);
            return RedirectToPage();
        }
        public IActionResult OnPostForget()
        {
            HttpContext.Session.SetString("companyId", string.Empty);
            HttpContext.Session.SetString("firstName", string.Empty);
            HttpContext.Session.SetString("lastName", string.Empty);
            return RedirectToPage("/OutsideCompany/login");
        }
        public IActionResult OnPostRejectBill(int billId)
        {
            db.rejectBill(billId);
            return RedirectToPage();
        }
    }
}