using DashCompany.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.Design;
using System.Data;

namespace DashCompany.Pages.OutsideCompany
{
    public class Client_TrackingModel : PageModel
    {
        private readonly DB _db;

        public Client_TrackingModel()
        {
            _db = new DB();
        }

        [BindProperty(SupportsGet = true)]
        public string ClientCompanyName { get; set; }

        public string ClientCompanyCode { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }

        public DataTable SearchResults { get; set; }
        public void OnGet()
        {
            ClientCompanyName = HttpContext.Session.GetString("ClientName")!;
            ClientCompanyCode = HttpContext.Session.GetString("ClientCode")!;
        }

        public IActionResult OnPost()
        {
            ClientCompanyName = HttpContext.Session.GetString("ClientName")!;
            ClientCompanyCode = HttpContext.Session.GetString("ClientCode")!;
            //DataTable searchResults = _db.GetServiceInfoByClientCompanyName();

            return Page();
        }

        public IActionResult OnPostLogOut()
        {

            return RedirectToPage("/OutsideCompany/Welcome_Client");
        }

        public IActionResult OnPostRequestForm()
        {
            return RedirectToPage("/OutsideCompany/makeService");
        }
    }
}
