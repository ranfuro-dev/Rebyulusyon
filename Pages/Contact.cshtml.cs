// This line lets us use the form fields and Razor Pages features.
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

// This is the address of the Contact page code in this project.
namespace Rebyulusyon.Pages;

// This is the C# side of the Contact page. It gives the browser the EmailJS settings.
public class ContactModel : PageModel
{
    private readonly IConfiguration _configuration;

    // These EmailJS values are read from User Secrets locally or Render variables online.
    public string EmailJsServiceId { get; private set; } = "";
    public string EmailJsTemplateId { get; private set; } = "";
    public string EmailJsPublicKey { get; private set; } = "";

    // These values are filled from the matching boxes in Contact.cshtml if JavaScript is unavailable.
    [BindProperty]
    [Required(ErrorMessage = "Please enter your username.")]
    [StringLength(20)]
    public string Username { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Please choose a subject.")]
    [StringLength(100)]
    public string Subject { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Please enter a message.")]
    [StringLength(1000, MinimumLength = 10)]
    public string Message { get; set; } = "";

    // Real visitors leave this hidden box empty; basic bots often fill every field they find.
    [BindProperty]
    public string? CompanyWebsite { get; set; }

    // This message is shown if a visitor submits without the EmailJS browser script.
    public string? ErrorMessage { get; private set; }

    // ASP.NET provides the private configuration when it creates this page.
    public ContactModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // "OnGet" runs when someone opens the Contact page.
    public void OnGet()
    {
        LoadEmailJsSettings();
    }

    // The EmailJS browser SDK handles normal submissions; this is a fallback if JavaScript is off.
    [EnableRateLimiting("ContactMessages")]
    public IActionResult OnPost()
    {
        LoadEmailJsSettings();
        ErrorMessage = "Please enable JavaScript to send your message.";
        return Page();
    }

    // This keeps the public EmailJS settings in one place for both page requests.
    private void LoadEmailJsSettings()
    {
        var emailJsSettings = _configuration.GetSection("EmailJs");
        EmailJsServiceId = emailJsSettings["ServiceId"] ?? "";
        EmailJsTemplateId = emailJsSettings["TemplateId"] ?? "";
        EmailJsPublicKey = emailJsSettings["PublicKey"] ?? "";
    }
}
