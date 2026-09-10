using LookspaceMicroservice.Controller;
using LookspaceMicroservice.Model;
using LookspaceMicroservice.Repository;
using LookspaceMicroservice.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace LookspaceMicroservice.Service
{
    public interface IJobService
    {
        Task<JobPost> CreateAsync(JobPostRequest request, string userId);
        Task<JobPost?> UpdateAsync(JobPost job, JobPostRequest request);
        Task<bool> DeleteAsync(JobPost job);
        Task<JobPost?> GetByIdAsync(string id);
        Task<List<JobPostDto>> GetAllAsync();
        Task<List<JobPostDto>> GetAllByUserAsync();
        Task<JobPostViewModel?> GetByIdIncludingApplicantsAsync(string id);

    }
    public class JobService : IJobService
    {
        private readonly IJobRepository _repository;
        private readonly IApplicantService _appService;

        public JobService(IJobRepository repository, IApplicantService app)
        {
            _repository = repository;
            _appService = app;
        }

        public async Task<JobPost> CreateAsync(JobPostRequest request, string userId)
        {
            var job = new JobPost
            {
                Title = request.Title,
                Department = request.Department,
                EmployeeType = request.EmployeeType,
                EmploymentType = request.EmploymentType,
                Location = request.Location,
                WorkingHours = request.WorkingHours,
                JobSummary = request.JobSummary,
                Responsibilities = request.Responsibilities,
                JobPostCreationDate = request.JobPostCreationDate ?? DateTime.UtcNow,
                Requirements = request.Requirements,
                PreferredQualifications = request.PreferredQualifications,
                MinimumExperienceYears = request.MinimumExperienceYears,
                MaximumExperienceYears = request.MaximumExperienceYears,
                MinimumSalary = request.MinimumSalary,
                MaximumSalary = request.MaximumSalary,
                Currency = request.Currency,
                ContactEmail = request.ContactEmail,
                Benefits = request.Benefits,
                ContactPhone = request.ContactPhone,
                ApplicationDeadline = request.ApplicationDeadline,
                ApplicationUrl = request.ApplicationUrl,
                BannerImageUrl = request.BannerImageUrl,
                IsPublished = request.IsPublished,
                CreatedBy = userId,
                UserId = userId
            };

            var data = await _repository.AddAsync(job);
            if (data == 1) { }
            return job;
        }
        public async Task<JobPost?> UpdateAsync(JobPost job, JobPostRequest request)
        {


            job.Title = request.Title;
            job.Department = request.Department;
            job.EmployeeType = request.EmployeeType;
            job.EmploymentType = request.EmploymentType;
            job.Location = request.Location;
            job.WorkingHours = request.WorkingHours;
            job.JobSummary = request.JobSummary;
            job.Responsibilities = request.Responsibilities;
            job.Requirements = request.Requirements;
            job.PreferredQualifications = request.PreferredQualifications;
            job.MinimumExperienceYears = request.MinimumExperienceYears;
            job.MaximumExperienceYears = request.MaximumExperienceYears;
            job.MinimumSalary = request.MinimumSalary;
            job.MaximumSalary = request.MaximumSalary;
            job.JobPostCreationDate = request.JobPostCreationDate ?? job.JobPostCreationDate;
            job.Currency = request.Currency;
            job.ContactEmail = request.ContactEmail;
            job.ContactPhone = request.ContactPhone;
            job.ApplicationDeadline = request.ApplicationDeadline;
            job.ApplicationUrl = request.ApplicationUrl;
            job.BannerImageUrl = request.BannerImageUrl;
            job.IsPublished = request.IsPublished;
            job.UpdatedBy = job.UserId;
            job.UpdatedDate = job.UpdatedDate;
            job.Benefits = job.Benefits;
            await _repository.UpdateAsync(job);

            return job;
        }
        public async Task<bool> DeleteAsync(JobPost job)
        {
            var data = await _repository.RemoveAsync(job);
            if (data == 1)
            {
                return true;
            }
            return false;
        }
        public async Task<JobPostViewModel?> GetByIdIncludingApplicantsAsync(string id)
        {
            var jobs = await _repository.FindAsync(a => a.Id.ToString() == id);
            if (jobs == null || !jobs.Any())
            {
                return null;
            }
            var job = jobs.FirstOrDefault();
            if (job == null)
                return null;

            var applicants = await _appService.GetByJobPostIdAsync(id);

            return new JobPostViewModel
            {
                Id = job.Id.ToString(),
                Title = job.Title,
                Department = job.Department,
                EmployeeType = job.EmployeeType,

                Location = job.Location,
                WorkingHours = job.WorkingHours,
                EmploymentType = job.EmploymentType,

                JobSummary = job.JobSummary,
                Responsibilities = job.Responsibilities,
                Requirements = job.Requirements,
                PreferredQualifications = job.PreferredQualifications,
                Benefits = job.Benefits,

                MinimumExperienceYears = job.MinimumExperienceYears,
                MaximumExperienceYears = job.MaximumExperienceYears,
                JobPostCreationDate = job.JobPostCreationDate,
                MinimumSalary = job.MinimumSalary,
                MaximumSalary = job.MaximumSalary,
                Currency = job.Currency,

                ContactEmail = job.ContactEmail,
                ContactPhone = job.ContactPhone,

                ApplicationDeadline = job.ApplicationDeadline,
                ApplicationUrl = job.ApplicationUrl,

                BannerImageUrl = job.BannerImageUrl,
                IsPublished = job.IsPublished,

                Applicants = applicants != null ? applicants.Select(a => new ApplicantViewModel
                {
                    Id = a.Id.ToString(),
                    JobPostId = a.JobPostId.ToString(),

                    FullName = a.FullName,
                    Email = a.Email,
                    PhoneNumber = a.PhoneNumber,

                    TotalExperienceYears = a.TotalExperienceYears,
                    CurrentCompany = a.CurrentCompany,
                    CurrentDesignation = a.CurrentDesignation,

                    ResumeUrl = a.ResumeUrl,
                    CoverLetter = a.CoverLetter,
                    Status = a.Status,
                    LinkedInProfileUrl = a.LinkedInProfileUrl,
                    PortfolioUrl = a.PortfolioUrl,
                    GithubProfileUrl = a.GithubProfileUrl,

                    RecruiterNotes = a.RecruiterNotes
                }).ToList() : new List<ApplicantViewModel>()
            };
        }
        public async Task<JobPost?> GetByIdAsync(string id)
        {
            var jobs = await _repository.FindAsync(a => a.Id.ToString() == id);
            if (jobs == null || !jobs.Any())
            {
                return null;
            }
            return jobs.FirstOrDefault();
        }
        public async Task<List<JobPostDto>> GetAllAsync()
        {
            var todayDate = (DateTime.Now).Date;
            var jobs = await _repository.FindAsync(a => a.ApplicationDeadline.HasValue && a.ApplicationDeadline.Value.Date >= todayDate
            && a.IsActive && a.IsPublished && !a.IsDeleted);

            if (jobs == null || !jobs.Any())
                return new List<JobPostDto>();

            //var jobIds = jobs.Select(x => x.Id.ToString()).ToList();

            //var applicants = await _appService.GetByJobPostIdsAsync(jobIds);

            //var applicantCounts = (applicants ?? new List<Applicant>())
            //    .GroupBy(a => a.JobPostId)
            //    .ToDictionary(g => g.Key, g => g.Count());

            return jobs.Select(job => new JobPostDto
            {
                Id = job.Id.ToString(),
                UserId = job.UserId,
                Title = job.Title,
                Department = job.Department,
                EmployeeType = job.EmployeeType,
                Location = job.Location,
                WorkingHours = job.WorkingHours,
                EmploymentType = job.EmploymentType,
                JobSummary = job.JobSummary,
                Responsibilities = job.Responsibilities,
                Requirements = job.Requirements,
                PreferredQualifications = job.PreferredQualifications,
                Benefits = job.Benefits,

                JobPostCreationDate = job.JobPostCreationDate,

                MinimumExperienceYears = job.MinimumExperienceYears,
                MaximumExperienceYears = job.MaximumExperienceYears,
                MinimumSalary = job.MinimumSalary,
                MaximumSalary = job.MaximumSalary,
                Currency = job.Currency,
                ContactEmail = job.ContactEmail,
                ContactPhone = job.ContactPhone,
                ApplicationDeadline = job.ApplicationDeadline,
                ApplicationUrl = job.ApplicationUrl,
                BannerImageUrl = job.BannerImageUrl,
                IsPublished = job.IsPublished,

                //TotalApplicant = applicantCounts.TryGetValue(
                //    job.Id.ToString(),
                //    out var count)
                //        ? count
                //        : 0

            }).ToList();
        }
        public async Task<List<JobPostDto>> GetAllByUserAsync()
        {
            var jobs = await _repository.GetAllAsync();

            if (jobs == null || !jobs.Any())
                return new List<JobPostDto>();

            var jobIds = jobs.Select(x => x.Id.ToString()).ToList();

            var applicants = await _appService.GetByJobPostIdsAsync(jobIds);

            var applicantCounts = (applicants ?? new List<Applicant>())
      .GroupBy(a => a.JobPostId)
      .ToDictionary(g => g.Key, g => g.Count());

            return jobs.Select(job => new JobPostDto
            {
                Id = job.Id.ToString(),
                UserId = job.UserId,
                Title = job.Title,
                Department = job.Department,
                EmployeeType = job.EmployeeType,
                Location = job.Location,
                WorkingHours = job.WorkingHours,
                EmploymentType = job.EmploymentType,
                JobSummary = job.JobSummary,
                Responsibilities = job.Responsibilities,
                Requirements = job.Requirements,
                PreferredQualifications = job.PreferredQualifications,
                Benefits = job.Benefits,
                JobPostCreationDate = job.JobPostCreationDate,
                MinimumExperienceYears = job.MinimumExperienceYears,
                MaximumExperienceYears = job.MaximumExperienceYears,
                MinimumSalary = job.MinimumSalary,
                MaximumSalary = job.MaximumSalary,
                Currency = job.Currency,
                ContactEmail = job.ContactEmail,
                ContactPhone = job.ContactPhone,
                ApplicationDeadline = job.ApplicationDeadline,
                ApplicationUrl = job.ApplicationUrl,
                BannerImageUrl = job.BannerImageUrl,
                IsPublished = job.IsPublished,

                TotalApplicant = applicantCounts.TryGetValue(job.Id.ToString(), out var count)
                    ? count
                    : 0
            }).ToList();
        }

    }
}
