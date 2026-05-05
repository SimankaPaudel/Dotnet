namespace Semester2class3.Data.Entities
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public Student student { get; set; }
        public int CourseId {  get; set; }
        public Course Course { get; set; }
        public DateTime EnrolledDate {  get; set; }

    }
}
