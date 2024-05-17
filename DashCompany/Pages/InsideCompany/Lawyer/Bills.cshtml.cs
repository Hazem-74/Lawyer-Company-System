using DashCompany.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace DashCompany.Pages.InsideCompany.Lawyer
{
    [BindProperties(SupportsGet = true)]
    public class BillsModel : PageModel
    {
        private readonly DB db;
        public DataTable dt { get; set; }

        public BillsModel(ILogger<BillsModel> logger, DB db)
        {
            this.db = db;
        }

        public void OnGet()
        {
            dt = db.retriveBills("Lw003");
        }
    }
}
