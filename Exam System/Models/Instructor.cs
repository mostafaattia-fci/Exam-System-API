namespace Exam_System.Models
{
    public class Instructor : BaseModel
    {
        public string FullName { get; set; } = null;

        public string Email { get; set; } = null;

        public string Password { get; set; } = null;

        public ICollection<Course> Courses { get; set; } = new List<Course>();



    }
}
