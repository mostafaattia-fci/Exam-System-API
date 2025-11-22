using Exam_System.DTO.Instructor;

namespace Exam_System.DTO.Course
{
    public class GetAllCoursesDTO
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public InstructorInfoDTO Instructor { get; set; }
    }
}
