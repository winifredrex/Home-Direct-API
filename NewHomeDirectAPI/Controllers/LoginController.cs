using Microsoft.AspNetCore.Mvc;
using HomeDirectAPI.Data;
using HomeDirectAPI.Models;
using System.Linq;

namespace HomeDirectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        // -----------------------
        // GET all users (for admin/testing)
        // -----------------------
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.Users
                .Select(u => new
                {
                    u.Id,
                    u.First_Name,
                    u.Last_Name,
                    u.Email,
                    u.Created_At
                })
                .ToList();

            return Ok(users);
        }

        // -----------------------
        // GET single user by id
        // -----------------------
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var user = _context.Users
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.First_Name,
                    u.Last_Name,
                    u.Email,
                    u.Created_At
                })
                .FirstOrDefault();

            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        // -----------------------
        // POST - login/authenticate
        // -----------------------
        [HttpPost]
        public IActionResult Login([FromBody] LoginDto login) // 👈 Use the DTO here!
        {
            if (login == null || string.IsNullOrEmpty(login.Email) || string.IsNullOrEmpty(login.Password))
                return BadRequest("Email and password are required.");

            var user = _context.Users
                    .FirstOrDefault(u => u.Email == login.Email && u.Password == login.Password);
            if (user == null)
                return Unauthorized("Invalid email or password.");

            return Ok(new
            {
                Message = "Login successful",
                FirstName = user.First_Name,
                LastName = user.Last_Name,
                Email = user.Email
            });
        }

        // -----------------------
        // PUT - update user info
        // -----------------------
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found.");

            user.First_Name = updatedUser.First_Name ?? user.First_Name;
            user.Last_Name = updatedUser.Last_Name ?? user.Last_Name;
            user.Email = updatedUser.Email ?? user.Email;
            user.Password = updatedUser.Password ?? user.Password;

            _context.SaveChanges();

            return Ok(new { Message = "User updated successfully" });
        }

        // -----------------------
        // DELETE - remove user
        // -----------------------
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found.");

            _context.Users.Remove(user);
            _context.SaveChanges();

            return Ok(new { Message = "User deleted successfully" });
        }
    }
}
