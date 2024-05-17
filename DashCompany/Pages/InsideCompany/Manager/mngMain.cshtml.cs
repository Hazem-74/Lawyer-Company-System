using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DashCompany.Pages.InsideCompany.Manager
{
    public class mngMainModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Fname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Lname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string companyId { get; set; }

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
    }
}
