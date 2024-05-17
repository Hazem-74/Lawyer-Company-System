using DashCompany.Models.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace DashCompany.Pages.InsideCompany.Accountant
{
    public class accMainModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }
        public DataTable SearchResults { get; set; }
        public DataTable MFt { get; set; }
        public DataTable MFt2 { get; set; }
        private readonly DB db;

        public accMainModel(DB db)
        {
            this.db = db;
        }

        public void OnGet(string searchTerm)
        {
            MFt = db.retrieveAccPendingBills();
            MFt2 = db.retrieveAccBillsHistory();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                SearchTerm = searchTerm;
                SearchResults = db.AccSearchDates(searchTerm);
                if (SearchResults == null || SearchResults.Rows.Count <= 0)
                {
                    SearchResults = db.AccSearchBills(searchTerm);
                }
            }

        }

        
    }
}