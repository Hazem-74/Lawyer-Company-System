using DashCompany.Models.Shared;
using DashCompany.Pages.OutsideCompany;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.Design;
using System.Data;

namespace DashCompany.Pages.Admin
{
    public class createModel : PageModel
    {
        private readonly ILogger<loginModel> _logger;
        private readonly DB db;

        [BindProperty(SupportsGet = true)]
        public cmpUser user { get; set; }

       
        [BindProperty(SupportsGet = true)]
        public string companyId { get; set; }
        [BindProperty]
        public bool IsAdmin { get; set; }

        public createModel(DB db)
        {
            this.db = db;
            IsAdmin = false;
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
                return Page();
            }
        }
        public int filledCount()
        {
            int count = 0;

            // Check each field if it's filled
            if (!string.IsNullOrEmpty(user.firstName))
                count++;
            if (!string.IsNullOrEmpty(user.lastName))
                count++;
            if (!string.IsNullOrEmpty(user.employmentDate))
                count++;
            if (!string.IsNullOrEmpty(user.password))
                count++;
            if (!string.IsNullOrEmpty(user.Dpassword))
                count++;
            if (!string.IsNullOrEmpty(user.email))
                count++;
            if (!string.IsNullOrEmpty(user.phoneNumber))
                count++;
            if (!string.IsNullOrEmpty(user.nationalId))
                count++;
            if (!string.IsNullOrEmpty(user.companyId))
                count++;
            if (!string.IsNullOrEmpty(user.salary))
                count++;
            if (!string.IsNullOrEmpty(user.experienceYear))
                count++;
            if (!string.IsNullOrEmpty(user.address))
                count++;
            if (IsAdmin)
                count++;

            return count;

            return count;
        }
        public IActionResult OnPost()
        {
            int count = filledCount();
            if(ModelState.IsValid)
                return Page();
            else
            {
                if(count == 12)
                {
                    db.createNewEmployee(user);
                    return RedirectToPage("/Admin/adminMain");
                }
                else if(count == 13)
                {
                    db.createNewEmployee(user);
                    db.makeAdmin(user);
                    return RedirectToPage("/Admin/adminMain");
                }
                else
                    return Page();
            }
        }

    }
}
