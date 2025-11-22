using Exam_System.ViewModels.InstructorViewModel;

namespace Exam_System.ViewModels.CourseViewModels
{
    public class GetAllCoursesViewModel
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public InstructorInfoViewModel Instructor { get; set; }

    }
}
