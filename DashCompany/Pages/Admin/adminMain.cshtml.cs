using DashCompany.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace DashCompany.Pages.Admin
{
    public class adminMainModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Fname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Lname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string companyId { get; set; }

        public DataTable employeeData { get; set; }

        private readonly DB db;

        public adminMainModel(DB db)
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
                employeeData = db.getEmployeeData() ?? new DataTable();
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

        public IActionResult OnPostDelete(string email)
        {
            db.deleteRecord(email);
            return RedirectToPage("/Admin/adminMain");
        }

        public IActionResult OnPostCreate()
        {
            return RedirectToPage("/Admin/create");
        }
    }
}