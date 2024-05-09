using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DashCompany.Pages.OutsideCompany
{
    public class welcomeModel : PageModel
    {
        public void OnGet()
        {
        }
        public IActionResult OnPostGuest()
        {
            return RedirectToPage("/OutsideCompany/requestForm");
        }
        public IActionResult OnPostCompany()
        {
            return RedirectToPage("/OutsideCompany/login");
        }
    }
}
