using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Semester2class3.Data.Entities;
using Semester2class3.Data;
using Microsoft.EntityFrameworkCore;

namespace Semester2class3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private AppDbContext dbContext;
        public CourseController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;

        }
        [HttpPost]
        //adds parameter which catches value

        public IActionResult AddCourse(Course course)
        {
            dbContext.Course.Add(course);
            dbContext.SaveChanges();
            return Ok("Successfully added");
        }

        [HttpGet]
        public async Task<IActionResult> GetCourse()
        {
            var AllCourses = await dbContext.Course.ToListAsync();
            return Ok(AllCourses);
        }

        [HttpGet("modules")]

        public async Task<IActionResult> GetAllCoursesWithModules()
        {
            var CourseById = await dbContext.Course.Select(c => new { c.CourseId, c.CourseName, c.DurationYears, c.Modules }).ToListAsync();
            return Ok(CourseById);
        }

        [HttpGet("CourseById/modules")]

        public async Task<IActionResult> GetCourseById(int id)
        {
            var CourseById = await dbContext.Course.Where(c=> c.CourseId == id).Select(c => new { c.CourseName,c.Modules.Count,c.Modules }).ToListAsync();
            return Ok(CourseById);
        }
    }

        

    
}


