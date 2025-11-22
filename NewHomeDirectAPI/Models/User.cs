using System;
using System.ComponentModel.DataAnnotations;

namespace HomeDirectAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string? First_Name { get; set; }

        [Required]
        public string? Last_Name { get; set; }

        [Required]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }

        public DateTime? Created_At { get; set; }

        // Profile fields
        public string? Role { get; set; }          // tenant or landlord
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Bio { get; set; }
        public string? ProfileImageUrl { get; set; }
    }
}