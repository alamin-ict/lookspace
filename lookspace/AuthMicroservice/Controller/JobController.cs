using LookspaceMicroservice.Model;
using LookspaceMicroservice.Service;
using LookspaceMicroservice.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Crypto.Prng;

namespace LookspaceMicroservice.Controller
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {

        private readonly IJobService _service;

        public JobController(IJobService service)
        {
            _service = service;
        }

        [HttpGet("allJobPostByUser")]
        public async Task<IActionResult> GetAllByUser()
        {
            // Retrieve user from context
            var user = HttpContext.User;
            var userId = user.FindFirst("Id")?.Value; // Ensure this returns a valid ID
            var email = user.FindFirst("Email")?.Value;
            var result = await _service.GetAllByUserAsync();
            if (result == null)
            {
                return Ok(null);
            }
            return Ok(result);
        }
        
        
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                // Retrieve user from context
                //var user = HttpContext.User;
                //var userId = user.FindFirst("Id")?.Value; // Ensure this returns a valid ID
                //var email = user.FindFirst("Email")?.Value;
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPublicById(string id)
        {
            var result = await _service.GetByIdAsync(id);

            return Ok(result);
        }


        [HttpGet("includingApplicant/{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            //// Retrieve user from context
            var user = HttpContext.User;
            var userId = user.FindFirst("Id")?.Value; // Ensure this returns a valid ID
            var email = user.FindFirst("Email")?.Value;
            var result = await _service.GetByIdIncludingApplicantsAsync(id);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(JobPostRequest request)
        {
            // Retrieve user from context
            var user = HttpContext.User;
            var userId = user.FindFirst("Id")?.Value; // Ensure this returns a valid ID
            var email = user.FindFirst("Email")?.Value;
            var result = await _service.CreateAsync(request, userId);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, JobPostRequest request)
        {
            // Retrieve user from context
            var user = HttpContext.User;
            var userId = user.FindFirst("Id")?.Value; // Ensure this returns a valid ID
            var email = user.FindFirst("Email")?.Value;
            var job = await _service.GetByIdAsync(id);
            if (job == null)
            {
                return NotFound("No job post found with this id");
            }
            var result = await _service.UpdateAsync(job, request);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            // Retrieve user from context
            var user = HttpContext.User;
            var userId = user.FindFirst("Id")?.Value; // Ensure this returns a valid ID
            var email = user.FindFirst("Email")?.Value;
            var job = await _service.GetByIdAsync(id);
            if (job == null)
            {
                return NotFound("No job post found with this id");
            }
            var deleted = await _service.DeleteAsync(job);

            if (!deleted)
                return BadRequest("Fail to delete this job post");

            return Ok(new
            {
                Message = "Job deleted successfully"
            });
        }

        [HttpPost("uploadPhoto")]
        [AllowAnonymous]
        public async Task<IActionResult> UploadProfilePhotoAsync(IFormFile file)
        {

            string PhotoUrl = null;
            if (file == null || file.Length == 0)
            {
                return BadRequest(new
                {
                    message = "No file uploaded or file is empty.",
                    PhotoUrl,

                });
            }

            // Validate file extension
            var allowedExtensions = new[] { ".png", ".jpg", ".jpeg", ".ico", ".gif", ".pdf", ".docx" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                return BadRequest(new
                {
                    message = "Invalid file type. Only .png, .jpg, .jpeg, .ico,.pdf,.docx files are allowed.",
                    PhotoUrl,

                });
            }



            // Ensure the upload directory exists
            string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            // Save the photo to the file system
            string fileName = Guid.NewGuid() + fileExtension; // Generate unique file name
            string filePath = Path.Combine(uploadPath, fileName);



            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Generate the public URL for the uploaded file
            PhotoUrl = $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";
            // Return success response with the photo details
            return Ok(new
            {
                message = "File uploaded successfully.",
                PhotoUrl


            });


        }


    }

}
