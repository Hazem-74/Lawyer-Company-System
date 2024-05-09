using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DashCompany.Pages.OutsideCompany
{
    public class requestFormModel : PageModel
    {
        public void OnGet()
        {
        }
        public IActionResult OnPost() 
        {
            return RedirectToPage("/Index");
        }
    }
}
