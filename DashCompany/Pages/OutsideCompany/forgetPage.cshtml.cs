using DashCompany.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DashCompany.Pages.OutsideCompany
{
    public class forgetPageModel : PageModel
    {
        private readonly ILogger<loginModel> _logger;
        private readonly DB db;

        public string refrence { get; set; }

        [BindProperty(SupportsGet = true)]
        public cmpUser user { get; set; }

        public forgetPageModel(ILogger<loginModel> logger, DB Db)
        {
            _logger = logger;
            db = Db;
        }
        public IActionResult OnGet()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("companyId")))
            {
                return Page();
            }
            else
            {
                if (user.companyId.Contains("Mg"))
                    return RedirectToPage("/InsideCompany/Manager/mngMain");

                else if (user.companyId.Contains("Lw"))
                    return RedirectToPage("/InsideCompany/Lawyer/lwyMain");
                else
                    return RedirectToPage("/InsideCompany/Accountant/accMain");
            }
        }
        public IActionResult OnPost()
        {
            refrence = db.getRefrencedId(user.email);
            if (!string.IsNullOrEmpty(refrence))
            {
                if (user.companyId == refrence)
                {
                    HttpContext.Session.SetString("email",user.email);
                    return RedirectToPage("/OutsideCompany/fillNewPass");
                }
            }

            return Page();
        }
    }
}
