using System.ComponentModel.DataAnnotations;

namespace Semester2class3.Data.Entities
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        [StringLength(50)]
        public string CourseName { get; set; } = string.Empty;
        public int DurationYears { get; set; }
        public List<Module>? Modules { get; set; }   
        
    }
}

