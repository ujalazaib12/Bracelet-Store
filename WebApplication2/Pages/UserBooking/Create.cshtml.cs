using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Pages.UserBooking
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public CreateModel(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [BindProperty]

        public WebApplication2.Models.UserBooking UserBooking { get; set; }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.UserBookings.Add(UserBooking);
            await _context.SaveChangesAsync();

            // Send confirmation email to the user who booked
            var subject = "Booking Confirmation";
            var body = $"<p>Dear {UserBooking.Name},</p>" +
             $"<p>Thank you for your booking! We are excited to confirm that we have received your order details.</p>" +
             $"<p><strong>Contact Number:</strong> {UserBooking.ContactNumber}</p>" +
             $"<p><strong>Address:</strong> {UserBooking.Address}</p>" +
             $"<p>Our team is now processing your order, and you can expect it to arrive very soon.</p>" +
             $"<p>If you have any questions or need further assistance, feel free to reach out to us.</p>" +
             $"<p>Thank you for choosing us. We appreciate your business!</p>" +
             $"<p>Best regards,<br/>The [Your Company Name] Team</p>"
           ;


            await _emailService.SendEmailAsync(UserBooking.Email, subject, body);

            return RedirectToPage("/UserBooking/Success");
        }

    }


}
//    // List of other users' emails (hardcoded example)
//    var otherUsers = new List<string>
//{
//    "user1@example.com",
//    "user2@example.com"
//};