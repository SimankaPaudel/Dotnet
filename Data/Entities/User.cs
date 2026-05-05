using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Semester2class3.Data.Entities
{
    public class User: IdentityUser<Guid>
    {
        [Required,StringLength(80)]
        public string FirstName {  get; set; }

        [Required, StringLength(80)]
        public string LastName { get; set; }
        = string.Empty;
        [Required,Range(16,122)]
        public int Age { get; set; }    
    }
}
