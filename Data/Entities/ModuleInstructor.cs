namespace Semester2class3.Data.Entities
{
    public class ModuleInstructor
    {
        public int ModuleInstructorId {  get; set; }
        public int ModuleId {  get; set; }
        public Module Module { get; set; }
        public int InstructorId {  get; set; }
        public Instructor Instructor { get; set; }
    }
}
