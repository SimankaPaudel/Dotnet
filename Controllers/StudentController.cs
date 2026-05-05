//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Options;
//using Semester2class3.Models;

//namespace Semester2class3.Controllers
//{
//    [ApiController]
//    [Route("[controller]")]
//    public class StudentsController : ControllerBase
//    {
//        // In-memory list to store students
//        private static List<StudentModel> students = new List<StudentModel>();

//        // Add Student
//        [HttpPost("add")]
//        public IActionResult Add(StudentModel student)
//        {
//            students.Add(student);
//            return Created("", student);
//        }

//        // Get all students
//        [HttpGet("getall")]
//        public ActionResult<List<StudentModel>> GetAllStudents()
//        {
//            return Ok(students);
//        }

//        // Get student by ID
//        [HttpGet("{id:int}")]
//        public IActionResult GetStudentById(int id)
//        {
//            StudentModel? student = students.FirstOrDefault(s => s.Id == id);

//            if (student == null)
//            {
//                return NotFound($"Student having id: {id} is not found");
//            }

//            return Ok(student);
//        }

//        // Update student
//        [HttpPut("update/{id:int}")]
//        public IActionResult Update(int id, StudentModel updatedStudent)
//        {
//            StudentModel? student = students.FirstOrDefault(s => s.Id == id);

//            if (student == null)
//            {
//                return NotFound($"Student having id: {id} is not found");
//            }

//            student.Name = updatedStudent.Name;
//            student.Age = updatedStudent.Age;
//            student.Email = updatedStudent.Email;

//            return Ok(student);
//        }

//        // Delete student
//        [HttpDelete("delete/{id:int}")]
//        public IActionResult DeleteStudent(int id)
//        {
//            StudentModel? student = students.FirstOrDefault(s => s.Id == id);

//            if (student == null)
//            {
//                return NotFound($"Student having id: {id} is not found");
//            }

//            students.Remove(student);

//            return Ok($"Student with id {id} deleted successfully");
//        }

//        // Get student data from appsettings.json using IOptions
//        [HttpGet("setting")]
//        public IActionResult GetStudentFromSetting(IOptions<Student> options)
//        {
//            // IOptions automatically binds the Student section
//            // from appsettings.json to the Student class

//            Student student = options.Value;

//            return Ok(student);

//            /*
            

//            int id = Convert.ToInt32(config["Student:Id"]);
//            string name = config["Student:Name"];
//            string email = config["Student:Email"];
//            int age = Convert.ToInt32(config["Student:Age"]);

//            return Ok(new { Id = id, Name = name, Email = email, Age = age });

//            */
//        }
//    }
//}