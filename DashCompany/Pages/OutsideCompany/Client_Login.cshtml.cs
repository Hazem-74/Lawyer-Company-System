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
        }

        [BindProperty]
        public ClientLogin Client { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string clientCode = _db.GetReferencedCode(Client.Name);

            if (clientCode == Client.Code)
            {
                // Redirect to a secure page or dashboard
                return RedirectToPage("/OutsideCompany/requestForm");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }
        }
    }

    public class ClientLogin
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Code { get; set; }
    }
}
