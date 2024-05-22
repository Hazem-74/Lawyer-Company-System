using DashCompany.Models.Shared;
using DashCompany.Pages.OutsideCompany;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.Design;

namespace DashCompany.Pages.Admin
{
    public class updateModel : PageModel
    {
        private readonly ILogger<loginModel> _logger;
        private readonly DB db;

        [BindProperty(SupportsGet = true)]
        public string address { get; set; }

        [BindProperty(SupportsGet = true)]
        public string phoneNumber { get; set; }

        [BindProperty(SupportsGet = true)]
        public string companyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string email { get; set; }

        [BindProperty(SupportsGet = true)]
        public string salary { get; set; }

        [BindProperty]
        public bool IsAdmin { get; set; }

        [BindProperty]
        public bool notAdmin { get; set; }

        public updateModel(DB db)
        {
            this.db = db;
            IsAdmin = false;
            notAdmin = false;
        }

        public IActionResult OnGet(string email)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("companyId")))
            {
                return RedirectToPage("/OutsideCompany/login");
            }
            else
            {
                if (TempData["Email"] == null)
                {
                    TempData["Email"] = email;
                }

                companyId = HttpContext.Session.GetString("companyId")!;
                return Page();
            }
        }

        public IActionResult OnPost()
        {
            string byEmail = (string)TempData["Email"];
            if (!string.IsNullOrEmpty(phoneNumber))
            {
                db.UpdatePhone(byEmail, phoneNumber);
            }
            if (!string.IsNullOrEmpty(email))
            {
                db.UpdateEmail(byEmail, email);
            }
            if (!string.IsNullOrEmpty(address))
            {
                db.UpdateAddress(byEmail, address);
            }
            if (!string.IsNullOrEmpty(salary))
            {
                decimal parsedSalary = ConvertToDecimal(salary);
                db.UpdateSalary(byEmail, parsedSalary);
            }
            if (notAdmin)
            {
                db.notAdminByEmail(byEmail);
            }
            else if (IsAdmin)
            {
                db.MakeAdminByEmail(byEmail);
            }
            return RedirectToPage("/Admin/adminMain");
        }

        public decimal ConvertToDecimal(string salary)
        {
            if (decimal.TryParse(salary, out decimal result))
            {
                return result;
            }
            else
            {
                // Handle invalid input or return a default value
                throw new ArgumentException("Invalid salary format");
            }
        }
    }

}
