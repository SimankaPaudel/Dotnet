using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;

namespace Semester2class3.DTO.Request
{
    public class ModuleCreateDTO
    {
        [Required]
        public string Title {  get; set; }

        [Range(10,30)]
        public int Credits {  get; set; }
        [Range(1,int.MaxValue)]
        public int CourseId {  get; set; }
    }
}
