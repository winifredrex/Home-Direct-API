 // LoginDto.cs
using System.ComponentModel.DataAnnotations;

namespace HomeDirectAPI.Models
{
    // This model only includes the fields needed for the login request
    public class LoginDto
    {
        [Required]
        public string ? Email { get; set; }

        [Required]
        public string ? Password { get; set; }
    }
}