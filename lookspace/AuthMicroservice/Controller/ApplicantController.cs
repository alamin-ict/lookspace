using LookspaceMicroservice.Service;
using LookspaceMicroservice.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LookspaceMicroservice.Controller
{
    [Authorize]
    [Route("api/")]
    [ApiController]
    public class ApplicantController : ControllerBase
    {
        private readonly IApplicantService _service;
        private readonly IJobService _jobService;
        public ApplicantController(IApplicantService service,IJobService jobService)
        {
            _service = service;
            _jobService = jobService;
        }

    
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            // Retrieve user from context
            //var user = HttpContext.User;
            //var userId = user.FindFirst("Id")?.Value; // Ensure this returns a valid ID
            //var email = user.FindFirst("Email")?.Value;
            var result = await _service.GetAllAsync("userId");
            return Ok(result);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(string id)
        {
            // Retrieve user from context
            //var user = HttpContext.User;
            //var userId = user.FindFirst("Id")?.Value; // Ensure this returns a valid ID
            //var email = user.FindFirst("Email")?.Value;
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create(ApplicantRequest request)
        {
            // Retrieve user from context
            //var user = HttpContext.User;
            //var userId = user.FindFirst("Id")?.Value; // Ensure this returns a valid ID
            //var email = user.FindFirst("Email")?.Value;
            var job = await _jobService.GetByIdAsync(request.JobPostId);
            if(job == null)
            {
                return BadRequest("No such job post existed");
            }
            var result = await _service.CreateAsync(request,job);
            
            return Ok(result);
        }

        [HttpPut("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> Update(string id, ApplicantRequest request)
        {
            // Retrieve user from context
            //var user = HttpContext.User;
            //var userId = user.FindFirst("Id")?.Value; // Ensure this returns a valid ID
            //var email = user.FindFirst("Email")?.Value;
            var job = await _service.GetByIdAsync(id);
            if (job == null)
            {
                return NotFound("No applicant found with this id");
            }
            var result = await _service.UpdateAsync(job, request);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> Delete(string id)
        {
            // Retrieve user from context
            //var user = HttpContext.User;
            //var userId = user.FindFirst("Id")?.Value; // Ensure this returns a valid ID
            //var email = user.FindFirst("Email")?.Value;
            var job = await _service.GetByIdAsync(id);
            if (job == null)
            {
                return NotFound("No applicant found with this id");
            }
            var deleted = await _service.DeleteAsync(job);

            if (!deleted)
                return BadRequest("Fail to delete this applicant");

            return Ok(new
            {
                Message = "Job deleted successfully"
            });
        }

    }
    
}
