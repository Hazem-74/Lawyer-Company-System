using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.Design;
using System.Xml.Linq;
using System.Data.SqlClient;
using DashCompany.Models.Shared;
using System.Data;


namespace DashCompany.Pages.InsideCompany.Lawyer
{
    [BindProperties(SupportsGet = true)]
    public class lwyMainModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Fname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Lname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string companyId { get; set; }

        public string paymentGateway { get; set; }
        public string PaymentLocation { get; set; }
        public int amount { get; set; }

        private readonly DB db;
        public DataTable dt { get; set; }
        public int countOfServices { get; set; }
        public DataTable[] dataTables { get; set; }


        public lwyMainModel(ILogger<lwyMainModel> logger, DB db)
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
                dt = db.retrieveServices(companyId);
                countOfServices = dt.Rows.Count;
                dataTables = new DataTable[countOfServices];
                for (int i = 0; i < countOfServices; i++)
                {
                    dataTables[i] = db.retrieveSubtasks(dt.Rows[i][0].ToString(), companyId);
                }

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

        public IActionResult OnPost(string name)
        {
            db.InsertBill(amount, PaymentLocation, paymentGateway,companyId, name);
            db.UpdateBillstatus(name);
            return RedirectToPage();
        }
    }
}
