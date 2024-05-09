using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DashCompany.Pages.OutsideCompany
{
    public class signUpModel : PageModel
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
