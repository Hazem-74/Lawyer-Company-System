using DashCompany.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Immutable;
using System.Data;
using System.Security.Cryptography.Xml;

namespace DashCompany.Pages.OutsideCompany
{
    public class loginModel : PageModel
    {
        private readonly ILogger<loginModel> _logger;
        private readonly DB db;

        public string refrence { get; set; }

        [BindProperty(SupportsGet = true)]
        public cmpUser user { get; set; }

        public loginModel(ILogger<loginModel> logger, DB Db)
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
            refrence = db.getRefrencedPass(user.email);
            if(!string.IsNullOrEmpty(refrence))
            {
                if (user.password == refrence)
                {
                    user.companyId = db.getCmpId(user.email);
                    user.firstName = db.getFName(user.email);
                    user.lastName = db.getLName(user.email);

                    HttpContext.Session.SetString("companyId", user.companyId);
                    HttpContext.Session.SetString("firstName", user.firstName);
                    HttpContext.Session.SetString("lastName", user.lastName);

                    if (user.companyId.Contains("Mg"))
                        return RedirectToPage("/InsideCompany/Manager/mngMain");

                    else if (user.companyId.Contains("Lw"))
                        return RedirectToPage("/InsideCompany/Lawyer/lwyMain");
                    else if (user.companyId.Contains("Ad"))
                        return RedirectToPage("/Admin/adminmain");
                    else
                        return RedirectToPage("/InsideCompany/Accountant/accMain");
                }
            }
            
            return Page();
        }
        
    }
}
