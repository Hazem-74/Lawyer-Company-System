using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DashCompany.Models.Shared
{
    public class clntUser
    {
        [BindProperty(SupportsGet = true)]
        [Required(ErrorMessage = "*Required")]
        public string ClientName { get; set; }
        [BindProperty(SupportsGet = true)]
        [Required(ErrorMessage = "*Required")]
        public string ClientCode { get; set; }
    }
}
