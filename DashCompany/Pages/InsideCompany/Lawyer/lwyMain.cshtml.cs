using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using DashCompany.Models.Shared;
using System.Data;


namespace DashCompany.Pages.InsideCompany.Lawyer
{
    [BindProperties(SupportsGet = true)]
    public class lwyMainModel : PageModel
    {
        public string paymentGateway { get; set; }
        public string PaymentLocation { get; set; }
        public int amount { get; set; }

        private readonly DB db;
        public DataTable dt { get; set; }
        public int countOfServices { get; set; }
        public DataTable[] dataTables { get; set; }


        public lwyMainModel(ILogger<lwyMainModel> logger, DB db)
        {
            this.db = db;
        }


        public void OnGet(string name)
        {
            dt = db.retrieveServices("Lw003");
            countOfServices = dt.Rows.Count;
            dataTables = new DataTable[countOfServices];
            for (int i = 0; i < countOfServices; i++)
            {
                dataTables[i] = db.retrieveSubtasks(dt.Rows[i][0].ToString(), "Lw003");
            }


        }

        public IActionResult OnPost(string name)
        {
            db.InsertBill(amount, PaymentLocation, paymentGateway, "Lw003", name);
            db.UpdateBillstatus(name);
            return RedirectToPage();
        }
    }
}
