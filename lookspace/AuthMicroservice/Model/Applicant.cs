namespace LookspaceMicroservice.Model
{
    public class Applicant : BaseEntity
    {
        // Relationship
        public string JobPostId { get; set; }
        //public JobPost? JobPost { get; set; }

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

        // Application Details
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

        public string? RecruiterNotes { get; set; }

    }

    public enum ApplicationStatus
    {
        Pending = 1,
        Reviewing = 2,
        Shortlisted = 3,
        InterviewScheduled = 4,
        Selected = 5,
        Rejected = 6,
        Withdrawn = 7
    }
}