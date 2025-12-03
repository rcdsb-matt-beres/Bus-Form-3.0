using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace BusForm.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }
        // 1. Property to hold the message displayed on the page
        [BindProperty] // Required to allow this property to be set/read by the page
        public string Message { get; set; } = "Click this button to send an email";

        // Runs when the page is first loaded via a GET request
        public void OnGet()
        {
            // Initialization or data fetching logic can go here
        }

        // 2. The function that runs when the button is clicked
        // The name must be 'OnPost' + the handler name ("UpdateMessage")
        public IActionResult OnPostUpdateMessage()
        {
            // --- 1. Construct the Email Message ---
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("Registration & Transfer", "Bus-Form@rcdsb.on.ca"));
            email.To.Add(new MailboxAddress("Matt Beres", "beresm@rcdsb.on.ca"));
            email.Subject = "Button Click Notification";

            // Create the body of the email (HTML is recommended)
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $"<p>The **Update Message** button was clicked at {DateTime.Now}!</p>",
                TextBody = $"The Update Message button was clicked at {DateTime.Now}!"
            };

            email.Body = bodyBuilder.ToMessageBody();

            // --- 2. Send the Email using SMTP ---
            using (var client = new SmtpClient())
            {
                // **SMTP SERVER CONFIGURATION**
                // Replace these values with your email provider's SMTP details
                var smtpHost = "mail.rcdsb.on.ca";
                var smtpPort = 25; // Standard port for secure TLS/STARTTLS
                //var smtpUsername = "Bus-Form@rcdsb.on.ca";
                //var smtpPassword = "";

                try
                {
                    // Connect to the SMTP server
                    client.Connect(smtpHost, smtpPort, SecureSocketOptions.StartTls);

                    // Authenticate
                    //client.Authenticate(smtpUsername, smtpPassword);

                    // Send the message
                    client.Send(email);

                    this.Message = "Email sent successfully AND button function ran!";
                }
                catch (Exception ex)
                {
                    // Handle any connection or authentication errors
                    this.Message = $"Error sending email: {ex.Message}";
                }
                finally
                {
                    // Disconnect from the SMTP server
                    client.Disconnect(true);
                }
            }

            // Return the page to refresh the view with the new message
            return Page();
        }
    }
}
