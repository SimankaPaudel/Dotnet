namespace Semester2class3.Data.Entities
{
    public class Instructor
    {
        public int InstructorId {  get; set; }
        public string FirstName {  get; set; }
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; }
        public DateTime HireDate {  get; set; }
    }
}
