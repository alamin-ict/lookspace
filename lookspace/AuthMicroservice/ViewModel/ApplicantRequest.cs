using LookspaceMicroservice.Model;

namespace LookspaceMicroservice.ViewModel
{
    public class ApplicantRequest
    {
        public string JobPostId { get; set; }

        // Personal Information
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }

        // Professional Information
        public int TotalExperienceYears { get; set; }
        public string? CurrentCompany { get; set; }
        public string? CurrentDesignation { get; set; }

        // Documents
        public string ResumeUrl { get; set; }
        public string? CoverLetter { get; set; }

        // Additional Links
        public string? LinkedInProfileUrl { get; set; }
        public string? PortfolioUrl { get; set; }
        public string? GithubProfileUrl { get; set; }
        public ApplicationStatus Status { get; set; }
        // Application Details
        public string? RecruiterNotes { get; set; }
    }
    public class ApplicantViewModel
    {
        public string Id {  get; set; } 
        public string JobPostId { get; set; }

        // Personal Information
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }

        // Professional Information
        public int TotalExperienceYears { get; set; }
        public string? CurrentCompany { get; set; }
        public string? CurrentDesignation { get; set; }

        // Documents
        public string ResumeUrl { get; set; }
        public string? CoverLetter { get; set; }

        // Additional Links
        public string? LinkedInProfileUrl { get; set; }
        public string? PortfolioUrl { get; set; }
        public string? GithubProfileUrl { get; set; }
        public ApplicationStatus Status { get; set; }

        // Application Details
        public string? RecruiterNotes { get; set; }
    }
}
