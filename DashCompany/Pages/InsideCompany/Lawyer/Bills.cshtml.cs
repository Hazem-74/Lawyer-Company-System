using DashCompany.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.Design;
using System.Data;

namespace DashCompany.Pages.InsideCompany.Lawyer
{

    public class BillsModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Fname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Lname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string companyId { get; set; }
        private readonly DB db;
        public DataTable dt { get; set; }

        public BillsModel(ILogger<BillsModel> logger, DB db)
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
                companyId = HttpContext.Session.GetString("companyId");
                Fname = HttpContext.Session.GetString("firstName");
                Lname = HttpContext.Session.GetString("lastName");
                dt = db.retriveBills(companyId);
                return Page();
            }
        }
    }
}
