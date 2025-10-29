using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DashCompany.Models.Shared;

namespace DashCompany.Pages.OutsideCompany
{
    public class requestFormModel : PageModel
    {
        private readonly DB _db;

        [BindProperty]
        public string PhoneNumber { get; set; }
        [BindProperty]
        public string Address { get; set; }
        [BindProperty]
        public string Company_Name { get; set; }
        [BindProperty]
        public string Company_Email { get; set; }
        [BindProperty]
        public string Commercial_Office_Name { get; set; }
        [BindProperty]
        public string Company_Type { get; set; }
        [BindProperty]
        public float Foreign_Contribution_Percent { get; set; }
        [BindProperty]
        public string Company_Status_Directors { get; set; }
        [BindProperty]
        public string Board_Status { get; set; }
        [BindProperty]
        public int Commercial_Record_History { get; set; }
        [BindProperty]
        public string Service { get; set; }

        public requestFormModel(DB db)
        {
            _db = db;
        }

        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            // Insert user and company records
            _db.InsertUser(Address, PhoneNumber, Company_Email);
            _db.InsertInCC(Address, PhoneNumber, Company_Name, Company_Email, Commercial_Office_Name, Company_Type,
                            Foreign_Contribution_Percent, Company_Status_Directors, Board_Status, Commercial_Record_History);

            // Insert service record
            _db.InsertService(Service, Company_Email);

            return RedirectToPage("/OutsideCompany/Client_Tracking");
        }
    }
}
