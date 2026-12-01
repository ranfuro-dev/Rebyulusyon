// This line lets us use the Razor Pages features for the Contact page.
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

// This is the address of the Contact page code in this project.
namespace Rebyulusyon.Pages;

// This is the C# side of the Contact page. It checks the form and sends messages by email.
[EnableRateLimiting("ContactMessages")]
public class ContactModel : PageModel
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ContactModel> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    // These values are filled from the matching boxes in Contact.cshtml after the form is sent.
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
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Your message must be between 10 and 1000 characters.")]
    public string Message { get; set; } = "";

    // Real visitors leave this hidden box empty; basic bots often fill every field they find.
    [BindProperty]
    public string? CompanyWebsite { get; set; }

    // These messages let the page tell the visitor whether the email was sent.
    public string? SuccessMessage { get; private set; }
    public string? ErrorMessage { get; private set; }

    // ASP.NET provides the private settings and logger when it creates this page.
    public ContactModel(
        IConfiguration configuration,
        ILogger<ContactModel> logger,
        IHttpClientFactory httpClientFactory)
    {
        _configuration = configuration;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    // "OnGet" runs when someone opens the Contact page.
    public void OnGet()
    {
    }

    // "OnPostAsync" runs when someone clicks "Send message".
    public async Task<IActionResult> OnPostAsync()
    {
        // Silently accept the form from a bot without sending its message to the inbox.
        if (!string.IsNullOrWhiteSpace(CompanyWebsite))
        {
            SuccessMessage = "Your message was sent. Thank you for contacting us!";
            return Page();
        }

        // Do not try sending if any required form value is missing or invalid.
        if (!ModelState.IsValid)
        {
            ErrorMessage = "Please check the form and correct the highlighted fields.";
            return Page();
        }

        // Read the EmailJS service, template, and public key from User Secrets or Render variables.
        var emailJsSettings = _configuration.GetSection("EmailJs");
        var serviceId = emailJsSettings["ServiceId"];
        var templateId = emailJsSettings["TemplateId"];
        var publicKey = emailJsSettings["PublicKey"];

        // Show a safe setup message if any EmailJS setting has not been added yet.
        if (string.IsNullOrWhiteSpace(serviceId)
            || string.IsNullOrWhiteSpace(templateId)
            || string.IsNullOrWhiteSpace(publicKey))
        {
            _logger.LogError("EmailJS contact settings are missing or invalid.");
            ErrorMessage = "Email is not configured yet. Please try again later.";
            return Page();
        }

        try
        {
            // Match these names to the variables in the EmailJS template.
            var emailRequest = new
            {
                service_id = serviceId,
                template_id = templateId,
                user_id = publicKey,
                template_params = new
                {
                    username = Username.Trim(),
                    topic = Subject.Trim(),
                    message = Message.Trim()
                }
            };

            // Send through EmailJS while keeping form validation and spam checks on the server.
            var httpClient = _httpClientFactory.CreateClient();
            using var response = await httpClient.PostAsJsonAsync(
                "https://api.emailjs.com/api/v1.0/email/send",
                emailRequest);

            if (!response.IsSuccessStatusCode)
            {
                // Keep EmailJS's rejection reason in the server logs to help diagnose setup issues.
                // Remove form values and account identifiers first so they are not written to the logs.
                var responseDetails = await response.Content.ReadAsStringAsync();
                foreach (var privateValue in new[]
                {
                    serviceId, templateId, publicKey,
                    Username.Trim(), Subject.Trim(), Message.Trim()
                })
                {
                    if (!string.IsNullOrEmpty(privateValue))
                    {
                        responseDetails = responseDetails.Replace(
                            privateValue, "[redacted]", StringComparison.Ordinal);
                    }
                }

                if (responseDetails.Length > 400)
                {
                    responseDetails = responseDetails[..400];
                }

                _logger.LogError(
                    "EmailJS rejected the contact message with HTTP status {StatusCode}. Response: {ResponseDetails}",
                    (int)response.StatusCode,
                    responseDetails);
                ErrorMessage = "We could not send your message right now. Please try again later.";
                return Page();
            }

            SuccessMessage = "Your message was sent. Thank you for contacting us!";

            // Clear the form after a successful send so it is ready for another message.
            ModelState.Clear();
            Username = "";
            Subject = "";
            Message = "";
        }
        catch (Exception exception)
        {
            // Keep EmailJS technical details in the server log, not on the public page.
            _logger.LogError(exception, "The Contact form message could not be sent through EmailJS.");
            ErrorMessage = "We could not send your message right now. Please try again later.";
        }

        return Page();
    }
}
