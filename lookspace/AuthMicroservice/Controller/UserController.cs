using LookspaceMicroservice.Model;
using LookspaceMicroservice.Repository;
using LookspaceMicroservice.Service;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Net.Http;
using System.Reflection.Metadata;
using Google.Apis.Auth;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Identity; // For JsonConvert
namespace LookspaceMicroservice.Controller
{
    [Route("api/")]
    [Controller]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger _logger;
        private readonly HttpClient _httpClient;
        private readonly ILoginService loginService;
        public UserController(IUserService userService,  HttpClient httpClient, ILogger<UserController> logger, ILoginService loginService)
        {
            this.loginService = loginService;
            _userService = userService;
            _httpClient = httpClient;
            _logger = logger;
            this.loginService = loginService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser(
    [FromBody] RegisterUserRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {

                //// ✅ Validate request.userName
                //if (request?.userName == null)
                //    return BadRequest("UserName section is missing");

                string? email = request.userName.Email;
                string? mobileNumber = request.userName.MobileNumber;

                if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(mobileNumber))
                    return BadRequest("Either Email or MobileNumber is required.");

                string name = !string.IsNullOrWhiteSpace(email) ? email : mobileNumber!;

                // ✅ Check if user already exists
                var userExist = await _userService.ExistedUserAsync(email, mobileNumber);

                // ✅ Handle existing user
                if (userExist != null)
                {
                    string status = userExist.Status?.ToLower() ?? "active";
                    if (status == "active")
                    {
                        return Ok(new
                        {
                            message = "Already existed such user",
                            user = userExist
                        });
                    }

                    // ✅ Update inactive user
                    userExist.Status = "active";
                    userExist.Email = email ?? userExist.Email;
                    userExist.PhoneNumber = mobileNumber ?? userExist.PhoneNumber;
                    userExist.FirstName = request.userName.FirstName;
                    userExist.LastName = request.userName.LastName;
                    userExist.PasswordHash = request.Password;

                    userExist = await _userService.UpdatedUser(userExist);
                }
                else
                {
                    // ✅ Register new user
                    userExist = await _userService.RegisterUserAsync(request);
                }
                // Retrieve or assign user role
                var userRole = await loginService.GetUserRoleAsync(userExist.Id.ToString()) ??
                               await _userService.RegisterUserRoleAsync(userExist.Id.ToString(), request.Role);

                if (userRole == null)
                {
                    return Unauthorized(new { Message = "Failed to assign user role." });
                }

                // ✅ Final response
                return Ok(new
                {
                    message = "User registered successfully",
                    user = userExist,
                    role = userRole,
                });
            }
            catch (Exception ex)
            {
                // Optional: log the error using ILogger here
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred.",
                    details = ex.Message
                });
            }
        }



        [HttpPost("delete")]
        public async Task<IActionResult> DeleteUser(
    [FromBody] LoginModel request)
        {
            // Validate AppKey and retrieve the associated application


            // Authenticate user
            var user = await _userService.AuthenticateUserAsync(request.Username, request.Password);
            if (user == null)
            {
                return NotFound(new { message = "User not found or invalid credentials." });
            }

            // Retrieve user role
            var userRole = await loginService.GetUserRoleAsync(user.Id.ToString());

            // Deactivate user and role
            var isDeleted = await _userService.DeactiveUserAndRole(user, userRole);
            if (!isDeleted)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Unable to delete user data." });
            }

            return Ok(new { message = "User data deleted successfully." });
        }


      


        [HttpPost("LoginWithGoogle")]
        public async Task<IActionResult> LoginWithGoogle([FromBody] GoogleWithLoginViewModel request)
        {
            try
            {
                // Validate the input
                if (string.IsNullOrWhiteSpace(request.appKey) || string.IsNullOrWhiteSpace(request.code) ||
                    string.IsNullOrWhiteSpace(request.clientId) || string.IsNullOrWhiteSpace(request.clientSecret) ||
                    string.IsNullOrWhiteSpace(request.redirectUrl) || string.IsNullOrWhiteSpace(request.role))
                {
                    return BadRequest(new { Message = "Missing required fields." });
                }

              

                // Prepare the request to Google's OAuth2 token endpoint
                const string tokenEndpoint = "https://oauth2.googleapis.com/token";
                // Create the request body
                var requestBody = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("code", request.code),
                    new KeyValuePair<string, string>("client_id", request.clientId),
                    new KeyValuePair<string, string>("client_secret", request.clientSecret),
                    new KeyValuePair<string, string>("redirect_uri", request.redirectUrl),
                    new KeyValuePair<string, string>("grant_type", "authorization_code")
              });


                using var response = await _httpClient.PostAsync(tokenEndpoint, requestBody);

                if (!response.IsSuccessStatusCode)
                {
                    var errorDetails = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning($"Token exchange failed: {errorDetails}");
                    return BadRequest(new
                    {
                        Message = "Failed to exchange authorization code for tokens.",
                        StatusCode = (int)response.StatusCode,
                        Details = errorDetails
                    });
                }

                // Parse the response content
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonConvert.DeserializeObject<GoogleTokenResponse>(jsonResponse);

                // Validate Google ID token
                var payload = await GoogleJsonWebSignature.ValidateAsync(tokenResponse.IdToken);
                if (payload == null)
                {
                    return Unauthorized(new { Message = "Invalid Google ID token." });
                }

                // Extract user information
                var email = payload.Email;
                var fullName = payload.Name?.Trim() ?? string.Empty;
                var nameParts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var firstName = nameParts.FirstOrDefault() ?? string.Empty;
                var lastName = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : string.Empty;

                // Create or find the user
                var user = await _userService.FindOrCreateUserForLoginWithGoogleAsync(
                   request.role, firstName, lastName, fullName, email);

                if (user == null)
                {
                    return Unauthorized(new { Message = "Failed to create or retrieve the user." });
                }

                // Retrieve or assign user role
                var userRole = await loginService.GetUserRoleAsync(user.Id.ToString()) ??
                               await _userService.RegisterUserRoleAsync(user.Id.ToString(), request.role);

                if (userRole == null)
                {
                    return Unauthorized(new { Message = "Failed to assign user role." });
                }
                
                // Generate token
                var tokenString = _userService.GetToken(user, userRole.RoleName);

                return Ok(new
                {
                    UserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Role = userRole.RoleName,
                    MobileNumber = user.PhoneNumber,
                    Token = tokenString
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during Google login.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "An error occurred while processing your request." });
            }
        }



    }
    public class LoginWithFacebookViewModel
    {
        public string FacebookToken { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhotoUrl { get; set; }
        public string AppId { get; set; }

    }
    public class GoogleWithLoginViewModel
    {
        public string code { get; set; }
        public string redirectUrl { get; set; }
        public string appKey { get; set; }
        public string clientId { get; set; }
        public string clientSecret { get; set; }
        public string role { get; set; }
    }
    public class RegisterUserRequest
    {
        [Required]
        public UserName userName { get; set; }

        [Required]
        public string Password { get; set; }
        [Required]
        public string Role { get; set; }

    }


    [AtLeastOneRequired]
    public class UserName
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? MobileNumber { get; set; }
    }
    public class GoogleLoginViewModel
    {
        public string id_name { get; set; }
        public string display_name { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string firebase_token { get; set; }
        public string appId { get; set; }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class ResetPasswordRequest
    {
        public string Email { get; set; }
        public string NewPassword { get; set; }
    }
    public class GoogleTokenResponse
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonProperty("id_token")]
        public string IdToken { get; set; }
    }
    public class Messages
    {
        public bool Status { get; set; }

        public bool IsAuthorized { get; set; } = true;

        public string Message { get; set; }

        public string MessageType { get; set; }

        public object Result { get; set; }

    }

}
