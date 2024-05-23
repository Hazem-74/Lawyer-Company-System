using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DashCompany.Pages.OutsideCompany
{
    public class Welcome_ClientModel : PageModel
    {
        public void OnGet()
        {
        }
        public IActionResult OnPostLogin()
        {
            return RedirectToPage("/OutsideCompany/Client_login");
        }
        public IActionResult OnPostSign_Up()
        {
            return RedirectToPage("/OutsideCompany/requestForm");
        }
    }
}
