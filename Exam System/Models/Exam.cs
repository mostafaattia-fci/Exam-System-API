using System.ComponentModel.DataAnnotations.Schema;

namespace Exam_System.Models
{
    public class Exam : BaseModel
    {
        //public int ID { get; set; }

        public string Title { get; set; }

        public Course Course { get; set; }

        [ForeignKey("Course")]
        public int CourseID { get; set; }
    }
}
