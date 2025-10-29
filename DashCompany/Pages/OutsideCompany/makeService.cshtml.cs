using DashCompany.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;

namespace DashCompany.Pages.OutsideCompany
{
    public class makeServiceModel : PageModel
    {
        private readonly DB _db;

   
        [BindProperty]
        public string Company_Name { get; set; }
        [BindProperty]
        public string Service { get; set; }
        [BindProperty]
        public string Company_Email { get; set; }
        public void OnGet()
        {
        }
        public IActionResult OnPost()
        {
            Company_Name = HttpContext.Session.GetString("ClientName"); // Insert service record
            string email = _db.GetcLIENTEmail(Company_Name);

            _db.InsertService(Service, email.ToString());

            return RedirectToPage("/OutsideCompany/Client_Tracking");
        }
    }
}
