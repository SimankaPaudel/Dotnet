using System.ComponentModel.DataAnnotations;

namespace Semester2class3.DTO.Request
{
    public class LoginDto
    {
        [Required,EmailAddress]
        public string Email {  get; set; }
        [Required]
        public string Password { get; set; }
    }
}
