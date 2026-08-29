using LookspaceMicroservice.Controller;
using LookspaceMicroservice.Model;
using LookspaceMicroservice.Repository;
using LookspaceMicroservice.ViewModel;
using System;

namespace LookspaceMicroservice.Service
{
    public interface IApplicantService
    {
        Task<Applicant> CreateAsync(ApplicantRequest request, JobPost job);
        Task<Applicant?> UpdateAsync(Applicant applicantion, ApplicantRequest request);
        Task<bool> DeleteAsync(Applicant job);
        Task<Applicant?> GetByIdAsync(string id);
        Task<List<Applicant>> GetAllAsync(string userId);
        Task<List<Applicant>> GetByJobPostIdAsync(string jobPostId);
        Task<List<Applicant>> GetByJobPostIdsAsync(List<string> jobPostIds);
    }
    public class ApplicantService : IApplicantService
    {
        private readonly IApplicantRepository _applicantRepo;
        private readonly IEmailService _emailService;
        private readonly IJobRepository _jobRepository;
        public ApplicantService(IApplicantRepository applicantRepo, IJobRepository jobRepository,
            IEmailService emailService)
        {
            _applicantRepo = applicantRepo;
            _emailService = emailService;
            _jobRepository = jobRepository;


        }

        public async Task<Applicant> CreateAsync(ApplicantRequest request, JobPost job)
        {
            var applicant = new Applicant
            {
                Id = Guid.NewGuid(),
                JobPostId = request.JobPostId,
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                TotalExperienceYears = request.TotalExperienceYears,
                CurrentCompany = request.CurrentCompany,
                CurrentDesignation = request.CurrentDesignation,
                RecruiterNotes = request.RecruiterNotes,
                ResumeUrl = request.ResumeUrl,
                CoverLetter = request.CoverLetter,

                LinkedInProfileUrl = request.LinkedInProfileUrl,
                PortfolioUrl = request.PortfolioUrl,
                GithubProfileUrl = request.GithubProfileUrl,

                Status = ApplicationStatus.Pending,

                CreatedDate = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false
            };

            var data = await _applicantRepo.AddAsync(applicant);
            if (data == 1)
            {

                var isSend = await _emailService.SendApplicantApplicationEmailAsync(applicant, job);
                return applicant;
            }
            return null;
        }

        public async Task<Applicant?> UpdateAsync(Applicant applicant, ApplicantRequest request)
        {
            if (applicant == null)
                return null;

            applicant.FullName = request.FullName;
            applicant.Email = request.Email;
            applicant.PhoneNumber = request.PhoneNumber;

            applicant.TotalExperienceYears = request.TotalExperienceYears;
            applicant.CurrentCompany = request.CurrentCompany;
            applicant.CurrentDesignation = request.CurrentDesignation;

            applicant.ResumeUrl = request.ResumeUrl;
            applicant.CoverLetter = request.CoverLetter;

            applicant.LinkedInProfileUrl = request.LinkedInProfileUrl;
            applicant.PortfolioUrl = request.PortfolioUrl;
            applicant.GithubProfileUrl = request.GithubProfileUrl;
            applicant.RecruiterNotes = request.RecruiterNotes;
            applicant.UpdatedDate = DateTime.UtcNow;
            applicant.Status = request.Status;
            await _applicantRepo.UpdateAsync(applicant);

            return applicant;
        }

        public async Task<bool> DeleteAsync(Applicant applicant)
        {
            if (applicant == null)
                return false;

            // Soft delete (recommended)
            applicant.IsDeleted = true;
            applicant.IsActive = false;
            applicant.UpdatedDate = DateTime.UtcNow;

            await _applicantRepo.RemoveAsync(applicant);

            return true;
        }

        public async Task<Applicant?> GetByIdAsync(string id)
        {


            var applicants = await _applicantRepo
                .FindAsync(x => x.Id.ToString() == id && !x.IsDeleted);
            if (applicants == null)
            {
                return null;
            }
            return applicants.FirstOrDefault();
        }

        public async Task<List<Applicant>> GetAllAsync(string userId)
        {
            var applicants = await _applicantRepo.GetAllAsync();
            if (applicants == null)
            {
                return null;
            }
            return applicants.ToList();
        }
        public async Task<List<Applicant>> GetByJobPostIdAsync(string jobPostId)
        {


            var data = await _applicantRepo
                .FindAsync(x => x.JobPostId == jobPostId && !x.IsDeleted);
            if (data == null || !data.Any())
            {
                return null;
            }
            return data.ToList();
        }
        public async Task<List<Applicant>> GetByJobPostIdsAsync(List<string> jobPostIds)
        {
            try
            {

                var data = await _applicantRepo
                    .FindAsync(x => jobPostIds.Contains(x.JobPostId) && !x.IsDeleted);
                if (data == null || !data.Any())
                {
                    return null;
                }
                return data.ToList();
            }
            catch (Exception e)
            {

            }
            return null;
        }

    }
}
