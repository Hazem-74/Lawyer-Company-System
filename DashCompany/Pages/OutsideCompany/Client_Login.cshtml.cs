using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DashCompany.Models.Shared;
using System.ComponentModel.DataAnnotations;

namespace DashCompany.Pages.OutsideCompany
{
    public class Client_LoginModel : PageModel
    {
        private readonly DB _db;

        public Client_LoginModel()
        {
            _db = new DB();
            Client = new clntUser(); // Initialize the Client property
        }

        [BindProperty]
        public string Name { get; set; }
        [BindProperty]
        public string Code { get; set; }
        public clntUser Client { get; set; }

        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string clientCode = _db.GetReferencedCode(Name);

            if (clientCode == Code)
            {
                Client.ClientName = _db.GetClientCompanyName(Name);
                Client.ClientCode = clientCode;
                HttpContext.Session.SetString("ClientName",Name);
                HttpContext.Session.SetString("ClientCode", Code);

                return RedirectToPage("/OutsideCompany/Client_Tracking");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }
        }
    }
}
