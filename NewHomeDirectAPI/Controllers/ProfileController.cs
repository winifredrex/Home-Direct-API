using Microsoft.AspNetCore.Mvc;
using HomeDirectAPI.Data;
using HomeDirectAPI.Models;
// Added for file handling:
using System;
using System.IO; 
using Microsoft.AspNetCore.Http; 
using System.Linq; 

namespace HomeDirectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        // -----------------------
        // GET - get user profile by id
        // -----------------------
        [HttpGet("{id}")]
        public IActionResult GetProfile(int id)
        {
            var user = _context.Users
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.First_Name,
                    u.Last_Name,
                    u.Email,
                    u.Role,
                    u.Phone,
                    u.Address,
                    u.City,
                    u.State,
                    u.Bio,
                    u.ProfileImageUrl
                })
                .FirstOrDefault();

            if (user == null) return NotFound("User not found.");

            return Ok(user);
        }

        // -----------------------
        // PUT - complete or update profile
        // -----------------------
     [HttpPut("{id}")]
        public IActionResult CompleteProfile(int id, [FromBody] User profileData)
        {
            if (profileData == null)
                return BadRequest("Profile data is required.");

            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found.");

            // Map fields from the input to the existing user
            user.Role = profileData.Role;
            user.Phone = profileData.Phone;
            user.Address = profileData.Address;
            user.City = profileData.City;
            user.State = profileData.State;
            user.Bio = profileData.Bio;
            user.ProfileImageUrl = profileData.ProfileImageUrl;

            _context.SaveChanges();

            return Ok(new { Message = "Profile completed/updated successfully" });
        }

        // -----------------------
        // Optional: upload profile image - FIXED FOR SWAGGER
        // -----------------------
        [HttpPost("{id}/upload-image")]
        // 💡 FIX: Use a DTO (UploadFileDto) to wrap the IFormFile. 
        // This resolves the conflict Swashbuckle has when inspecting IFormFile parameters.
        public IActionResult UploadProfileImage(int id, [FromForm] UploadFileDto uploadDto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound("User not found.");
            
            // Access the file via the DTO
            var file = uploadDto.File; 

            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            // Ensure the directory exists (helpful during deployment)
            var uploadDir = Path.Combine("wwwroot", "images", "profiles");
            if (!Directory.Exists(uploadDir))
            {
                Directory.CreateDirectory(uploadDir);
            }

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadDir, fileName);

            try
            {
                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

                user.ProfileImageUrl = $"/images/profiles/{fileName}";
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                // Log and return a server error if file saving fails
                System.Console.WriteLine($"File Upload Error: {ex.Message}");
                return StatusCode(500, "Could not save the file on the server.");
            }

            return Ok(new { Message = "Profile image uploaded", ImageUrl = user.ProfileImageUrl });
        }
    }
}