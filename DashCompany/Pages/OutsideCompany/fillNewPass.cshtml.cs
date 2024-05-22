using DashCompany.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DashCompany.Pages.OutsideCompany
{
    public class fillNewPassModel : PageModel
    {
        private readonly DB db;


        [BindProperty(SupportsGet = true)]
        public cmpUser user { get; set; }

        public string refrence { get; set; }


        public fillNewPassModel( DB Db)
        {
            db = Db;
        }
        public void OnGet()
        {
           
        }
        public IActionResult OnPost()
        {
            if ((!string.IsNullOrEmpty(user.password) && !string.IsNullOrEmpty(user.Dpassword)))
                {
                db.changePassword(HttpContext.Session.GetString("email"), user.password);

                return RedirectToPage("/OutsideCompany/login");
            }
            else
                return Page();
        }
    }
}
