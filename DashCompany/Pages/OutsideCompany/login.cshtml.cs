using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DashCompany.Pages.OutsideCompany
{
    public class loginModel : PageModel
    {
        public void OnGet()
        {

        }
        public IActionResult OnPost()
        {
            return RedirectToPage("/InsideCompany/Manager/mngMain");
        }
    }
}
