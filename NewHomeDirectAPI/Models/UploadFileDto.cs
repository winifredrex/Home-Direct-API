using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HomeDirectAPI.Models
{
    // DTO used specifically for file uploads via form data.
    public class UploadFileDto
    {
        // This is the file parameter that will be sent in the form-data request body.
        [Required]
        public IFormFile? File { get; set; }
    }
}