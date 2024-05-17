using DashCompany.Models.Shared;
using DashCompany.Pages.InsideCompany.Lawyer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace DashCompany.Pages.InsideCompany.Manager
{
    public class mngFinancialModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Fname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Lname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string companyId { get; set; }

        [BindProperty(SupportsGet = true)]

        public DataTable MFt { get; set; }
        public DataTable MFt2 { get; set; }
        private readonly DB db;


        public mngFinancialModel(ILogger<mngFinancialModel> logger, DB db)
        {
            this.db = db;
        }

        public IActionResult OnGet()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("companyId")))
            {
                return RedirectToPage("/OutsideCompany/login");
            }
            else
            {
                companyId = HttpContext.Session.GetString("companyId")!;
                Fname = HttpContext.Session.GetString("firstName")!;
                Lname = HttpContext.Session.GetString("lastName")!;
                MFt = db.retrievePendingBills();
                MFt2 = db.retrieveBillsHistory();

                return Page();
            }
        }

        public IActionResult OnPost(int id, int billId)
        {
            if (id == 1)
            {
                db.acceptBill(billId);
            }
            else if (id == 2)
            {
                db.rejectBill(billId);
            }


            return Page();
        }
    
        public IActionResult OnPostForget()
            {
                HttpContext.Session.SetString("companyId", string.Empty);
                HttpContext.Session.SetString("firstName", string.Empty);
                HttpContext.Session.SetString("lastName", string.Empty);
                return RedirectToPage("/OutsideCompany/login");
            }
    }
}