using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using DashCompany.Models.Shared;
using System.Data;

namespace DashCompany.Pages.InsideCompany.Manager
{
    public class mngMainModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Fname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Lname { get; set; }

        [BindProperty(SupportsGet = true)]
        public string companyId { get; set; }

        //==================
        [BindProperty(SupportsGet = true)]
        public string searchString { get; set; }

        private readonly DB Mang_Main_db;
        private readonly DB Mang_Main_info_db;
        public DataTable Mang_Main_dt { get; set; }
        public DataTable Mang_Main_info_dt { get; set; }

        public mngMainModel(DB Mang_Main_db, DB Mang_Main_info_db)
        {
            this.Mang_Main_db = Mang_Main_db;
            this.Mang_Main_info_db = Mang_Main_info_db;
        }
        //============================================

        public IActionResult OnGet()
        {
            //=============
            Mang_Main_dt = Mang_Main_db.Mang_Main_Table();
            Mang_Main_info_dt = Mang_Main_info_db.Mang_Main_Table_info();

            if (!string.IsNullOrEmpty(searchString))
            {
                Mang_Main_dt = SearchTable(Mang_Main_dt, searchString);

                Mang_Main_info_dt = SearchTable(Mang_Main_info_dt, searchString);

            }
            searchString = " ";

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("companyId")))
            {
                return RedirectToPage("/OutsideCompany/login");
            }
            else
            {
                companyId = HttpContext.Session.GetString("companyId")!;
                Fname = HttpContext.Session.GetString("firstName")!;
                Lname = HttpContext.Session.GetString("lastName")!;

                return Page();
            }
        }

        public IActionResult OnPostViewStatistics()
        {
            return RedirectToPage("/InsideCompany/Statistics/Statistics");
        }
        public IActionResult OnPostForget()
        {
            HttpContext.Session.SetString("companyId", string.Empty);
            HttpContext.Session.SetString("firstName", string.Empty);
            HttpContext.Session.SetString("lastName", string.Empty);
            return RedirectToPage("/OutsideCompany/login");
        }


        private DataTable SearchTable(DataTable dataTable, string searchString)
        {
            DataTable finalTable = dataTable.Clone();

            foreach (DataRow row in dataTable.Rows)
            {
                // Assuming first name is in column 0 and last name is in column 1
                if (row[0].ToString().Contains(searchString) /*|| row[1].ToString().Contains(searchString)*/)
                {
                    finalTable.ImportRow(row);
                }
            }

            return finalTable;
        }
        //================================================
    }
}
