using System.ComponentModel.DataAnnotations.Schema;

namespace Exam_System.Models
{
    public class Course : BaseModel
    {
        //public int ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int Hours { get; set; }

        [ForeignKey("Instructor")]
        public int InstructorID { get; set; }
        public Instructor Instructor { get; set; }

        public ICollection<Exam> Exams { get; set; }

        //public bool IsDeleted = false;

    }
}
