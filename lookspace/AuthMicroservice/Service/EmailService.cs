using System.Net;
using System.Net.Mail;
using LookspaceMicroservice.Model;
using LookspaceMicroservice.ViewModel;
using Microsoft.Extensions.Options;

namespace LookspaceMicroservice.Service
{
    public interface IEmailService
    {
        Task<bool> SendSmsAsync(string mobileNumber, string message);
        Task<bool> SendApplicantApplicationEmailAsync(
               Applicant applicant,
               JobPost jobPost);
        public class EmailService : IEmailService
        {
            private readonly SmtpSettings _smtpSettings;
            private readonly HttpClient _httpClient;
            private readonly IConfiguration _configuration;



            public EmailService(IOptions<SmtpSettings> smtpSettings, HttpClient httpClient, IConfiguration configuration)
            {
                _smtpSettings = smtpSettings.Value;
                _httpClient = httpClient;
                _configuration = configuration;
            }

            public async Task<bool> SendApplicantApplicationEmailAsync(
                Applicant applicant,
                JobPost jobPost)
            {
                if (applicant == null || jobPost == null)
                    return false;

                if (string.IsNullOrWhiteSpace(jobPost.ContactEmail))
                    return false;

                try
                {
                    using var smtpClient = new SmtpClient(
                        _smtpSettings.Server,
                        _smtpSettings.Port)
                    {
                        Credentials = new NetworkCredential(
                            _smtpSettings.User,
                            _smtpSettings.Password
                        ),
                        EnableSsl = _smtpSettings.EnableSsl,
                        DeliveryMethod = SmtpDeliveryMethod.Network,
                        UseDefaultCredentials = false
                    };

                    using var mailMessage = new MailMessage
                    {
                        From = new MailAddress(
                            _smtpSettings.FromEmail,
                            "Look Space"
                        ),

                        To =
            {
                jobPost.ContactEmail
            },

                        Subject = $"New Job Application - {jobPost.Title}",
                        IsBodyHtml = true
                    };

                    mailMessage.Body = $@"
<html>
<body style='font-family: Arial, sans-serif; color: #333;'>

    <h2 style='color:#2c3e50;'>
        New Job Application Received
    </h2>

    <p>
        A new applicant has applied for the following position:
    </p>

    <hr />

    <h3>Job Information</h3>

    <p>
        <strong>Job Title:</strong> {jobPost.Title}
    </p>

    <p>
        <strong>Department:</strong> {jobPost.Department ?? "N/A"}
    </p>

    <p>
        <strong>Location:</strong> {jobPost.Location}
    </p>

    <p>
        <strong>Employment Type:</strong> {jobPost.EmploymentType}
    </p>

    <hr />

    <h3>Applicant Information</h3>

    <p>
        <strong>Full Name:</strong> {applicant.FullName}
    </p>

    <p>
        <strong>Email:</strong> {applicant.Email}
    </p>

    <p>
        <strong>Phone:</strong> {applicant.PhoneNumber ?? "N/A"}
    </p>

    <p>
        <strong>Total Experience:</strong> 
        {applicant.TotalExperienceYears} year(s)
    </p>

    <p>
        <strong>Current Company:</strong> 
        {applicant.CurrentCompany ?? "N/A"}
    </p>

    <p>
        <strong>Current Designation:</strong> 
        {applicant.CurrentDesignation ?? "N/A"}
    </p>

    <hr />

    <h3>Additional Information</h3>

    <p>
        <strong>LinkedIn:</strong>
        {(string.IsNullOrWhiteSpace(applicant.LinkedInProfileUrl)
                        ? "N/A"
                        : $"<a href='{applicant.LinkedInProfileUrl}'>View Profile</a>")}
    </p>

    <p>
        <strong>Portfolio:</strong>
        {(string.IsNullOrWhiteSpace(applicant.PortfolioUrl)
                        ? "N/A"
                        : $"<a href='{applicant.PortfolioUrl}'>View Portfolio</a>")}
    </p>

    <p>
        <strong>GitHub:</strong>
        {(string.IsNullOrWhiteSpace(applicant.GithubProfileUrl)
                        ? "N/A"
                        : $"<a href='{applicant.GithubProfileUrl}'>View GitHub</a>")}
    </p>

    <p>
        <strong>Resume:</strong>
        <a href='{applicant.ResumeUrl}'>View Resume</a>
    </p>

    <hr />

    <h3>Cover Letter</h3>

    <p>
        {applicant.CoverLetter ?? "No cover letter provided."}
    </p>

    <hr />

    <p>
        <strong>Application Status:</strong> {applicant.Status}
    </p>

    <p style='margin-top:30px;'>
        Please review the applicant's profile and application.
    </p>

    <p>
        <strong>InTeam Health</strong>
    </p>

</body>
</html>";

                    await smtpClient.SendMailAsync(mailMessage);

                    return true;
                }
                catch (SmtpException ex)
                {
                    Console.WriteLine($"SMTP Error Code: {ex.StatusCode}");
                    Console.WriteLine($"SMTP Message: {ex.Message}");
                    throw;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"General Error: {ex.Message}");
                    throw;
                }
            }

            public async Task<bool> SendSmsAsync(string mobileNumber, string message)
            {
                try
                {
                    var apiUrl = _configuration["SmsSettings:ApiUrl"];
                    var apiKey = _configuration["SmsSettings:ApiKey"];
                    var userName = _configuration["SmsSettings:UserName"];
                    var senderName = _configuration["SmsSettings:SenderName"];
                    var type = _configuration["SmsSettings:TransactionType"];

                    // 🔴 Validate config before sending
                    if (string.IsNullOrWhiteSpace(apiUrl) ||
                        string.IsNullOrWhiteSpace(apiKey) ||
                        string.IsNullOrWhiteSpace(userName) ||
                        string.IsNullOrWhiteSpace(senderName))
                    {
                        throw new Exception("SMS configuration is missing in appsettings.json");
                    }

                    string encodedMessage = Uri.EscapeDataString(message);

                    string fullUrl =
                        $"{apiUrl}?" +
                        $"UserName={userName}" +
                        $"&Apikey={apiKey}" +
                        $"&MobileNumber={mobileNumber}" +
                        $"&SenderName={senderName}" +
                        $"&TransactionType={type}" +
                        $"&Message={encodedMessage}";

                    var response = await _httpClient.GetAsync(fullUrl);

                    var result = await response.Content.ReadAsStringAsync();
                    if (result.Contains("IP Black List") || response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        Console.WriteLine("SMS blocked: IP not whitelisted in provider panel");
                        return false;
                    }
                    Console.WriteLine($"SMS Response: {result}");

                    return response.IsSuccessStatusCode;

                    Console.WriteLine($"SMS Response: {result}");

                    return response.IsSuccessStatusCode;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SMS Error: {ex.Message}");
                    return false;
                }
            }

        }
    }
}
