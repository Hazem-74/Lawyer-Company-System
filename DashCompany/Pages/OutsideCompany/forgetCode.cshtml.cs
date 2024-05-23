using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DashCompany.Models.Shared;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Mail;

namespace DashCompany.Pages.OutsideCompany
{
    public class forgetCodeModel : PageModel
    {
        private readonly DB _db;

        public forgetCodeModel()
        {
            _db = new DB();
        }

        [BindProperty]
        [Required]
        [EmailAddress]
        public string UserEmail { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string clientCode = _db.GetClientCodeByEmail(UserEmail);

            if (clientCode != null)
            {
                SendEmail(UserEmail, clientCode);
                return Page();
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Email not found.");
                return Page();
            }
        }

        private void SendEmail(string email, string clientCode)
        {
            var fromAddress = new MailAddress("user21@dashcmp.com", "Dash Company");
            var toAddress = new MailAddress(email);
            const string fromPassword = "password21";
            const string subject = "Your Client Code";
            string body = $"Your client code is: {clientCode}";

            var smtp = new SmtpClient
            {
                Host = "smtp.example.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };
            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body
            })
            {
                smtp.Send(message);
            }
        }
    }
}
