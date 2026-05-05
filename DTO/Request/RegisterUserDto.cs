using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace Semester2class3.DTO.Request
{
    public class RegisterUserDto
    {
        [Required,StringLength(80)]
        public string FirstName {  get; set; }
        [Required,StringLength(80)]
        public string LastName { get; set; } = string.Empty;
        [Required]
        public string Phone { get; set; } = string.Empty;
        [Required,EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string Password {  get; set; } = string.Empty;
        [Required, Range(16, 122)]
        public int Age {  get; set; }
    }
}
