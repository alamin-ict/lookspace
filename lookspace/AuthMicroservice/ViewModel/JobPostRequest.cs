using LookspaceMicroservice.Model;

namespace LookspaceMicroservice.ViewModel
{
    public class JobPostRequest
    {
        // Basic Information
        public string Title { get; set; }
        public string? Department { get; set; }
        public EmployeeType EmployeeType { get; set; }

        // Location & Work Schedule
        public string Location { get; set; }
        public string WorkingHours { get; set; }
        public EmploymentType EmploymentType { get; set; }

        // Job Details
        public string JobSummary { get; set; }
        public string Responsibilities { get; set; }
        public string Requirements { get; set; }
        public string PreferredQualifications { get; set; }
        public string? Benefits { get; set; }

        // Experience
        public int MinimumExperienceYears { get; set; }
        public int? MaximumExperienceYears { get; set; }

        // Salary
        public decimal? MinimumSalary { get; set; }
        public decimal? MaximumSalary { get; set; }
        public string Currency { get; set; }

        // Contact Information
        public string ContactEmail { get; set; }
        public string? ContactPhone { get; set; }

        // Application
        public DateTime? ApplicationDeadline { get; set; }
        public DateTime? JobPostCreationDate { get; set; }

        public string? ApplicationUrl { get; set; }

        // Media
        public string? BannerImageUrl { get; set; }

        // Status
        public bool IsPublished { get; set; }
    }
    public class JobPostViewModel
    {
        // Basic Information
        public string Id {  get; set; } 
        public string Title { get; set; }
        public string? Department { get; set; }
        public EmployeeType EmployeeType { get; set; }

        // Location & Work Schedule
        public string Location { get; set; }
        public string WorkingHours { get; set; }
        public EmploymentType EmploymentType { get; set; }

        // Job Details
        public string JobSummary { get; set; }
        public string Responsibilities { get; set; }
        public string Requirements { get; set; }
        public string PreferredQualifications { get; set; }
        public string? Benefits { get; set; }

        // Experience
        public int MinimumExperienceYears { get; set; }
        public int? MaximumExperienceYears { get; set; }

        // Salary
        public decimal? MinimumSalary { get; set; }
        public decimal? MaximumSalary { get; set; }
        public string Currency { get; set; }

        // Contact Information
        public string ContactEmail { get; set; }
        public string? ContactPhone { get; set; }

        // Application
        public DateTime? ApplicationDeadline { get; set; }
        public DateTime? JobPostCreationDate { get; set; }
        public string? ApplicationUrl { get; set; }

        // Media
        public string? BannerImageUrl { get; set; }

        // Status
        public bool IsPublished { get; set; }
        public List<ApplicantViewModel> Applicants { get; set; }    = new List<ApplicantViewModel>();
    }
}
