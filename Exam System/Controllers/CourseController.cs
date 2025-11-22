using Exam_System.Models;
using Exam_System.Services;
using Exam_System.ViewModels.CourseViewModels;
using Exam_System.ViewModels.InstructorViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Exam_System.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly CourseServices _courseServices;


        public CourseController(CourseServices courseServices)
        {

            _courseServices = courseServices;
        }


        [HttpPost]
        public async Task<bool> AddCourse(Course course)
        {
            await _courseServices.AddCourse(course);
            return true;
        }


        [HttpGet]
        public IEnumerable<GetAllCoursesViewModel> GetCourses()
        {
            var courses = _courseServices.GetCourses();
            var List = new List<GetAllCoursesViewModel>();

            foreach (var course in courses)
            {
                List.Add(new GetAllCoursesViewModel
                {
                    Name = course.Name,
                    ID = course.ID,
                    Description = course.Description,
                    Instructor = new InstructorInfoViewModel
                    {
                        ID = course.Instructor.ID,
                        FullName = course.Instructor.Name,
                    }
                });
            }
            return List;
        }


        [HttpGet]
        public async Task<Course> GetCourseByID(int id)
        {
            var course = await _courseServices.GetCourseByID(id);
            return course;
        }

        [HttpDelete]
        public async Task<bool> DeleteCourse(int id)
        {
            await _courseServices.DeleteCourse(id);
            return true;

        }
    }
}
