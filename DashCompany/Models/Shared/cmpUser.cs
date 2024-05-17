using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace DashCompany.Models.Shared
{
    public class cmpUser
    {

        [BindProperty(SupportsGet = true)]
        [Required(ErrorMessage = "*Required")]
        public string password { get; set; }

        [BindProperty(SupportsGet = true)]
        [Required(ErrorMessage = "*Required")]
        [EmailAddress(ErrorMessage = "Please Enter Valid Email")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@dashcmp\.com$", ErrorMessage = "This is Members Inside the company only !!")]
        public string email { get; set; }

        [BindProperty(SupportsGet = true)]
        public string firstName { get; set; }

        [BindProperty(SupportsGet = true)]
        public string lastName { get; set; }

        [BindProperty(SupportsGet = true)]
        public string companyId { get; set; }
    }
}
