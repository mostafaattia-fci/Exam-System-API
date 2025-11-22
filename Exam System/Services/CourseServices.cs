using Exam_System.DTO.Course;
using Exam_System.DTO.Instructor;
using Exam_System.Models;
using Exam_System.Repository;

namespace Exam_System.Services
{
    public class CourseServices
    {
        //private readonly GeneralRepository<Course> _courseRepository;

        //public CourseServices(GeneralRepository<Course> courseRepository)
        //{
        //    _courseRepository = courseRepository;
        //}
        private readonly CourseRepository _courseRepository;
        private readonly ExamRepository _examRepository;


        public CourseServices(CourseRepository courseRepository, ExamRepository examRepository)
        {
            _courseRepository = courseRepository;
            _examRepository = examRepository;
        }

        public IEnumerable<GetAllCoursesDTO> GetCourses()
        {
            var courses = _courseRepository.GetAll().ToList();
            foreach (var course in courses)
            {
                yield return new GetAllCoursesDTO
                {
                    ID = course.ID,
                    Name = course.Name,
                    Description = course.Description,
                    Instructor = new InstructorInfoDTO
                    {
                        ID = course.Instructor.ID,
                        Name = course.Instructor.FullName
                    }
                };
            }
        }

        public async Task<ServiceResult<Course>> GetCourseByID(int id)
        {
            try
            {
                var course = await _courseRepository.GetByIDAsync(id);
                if (course == null)
                    return ServiceResult<Course>.Fail("Course Is Not Found");

                return new ServiceResult<Course>
                {
                    Success = true,
                    Data = course,
                    Message = "Course Retrived Successfully"
                };
            }

            catch (Exception ex)
            {
                return ServiceResult<Course>.Fail($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResult<Course>> GetCourseByIDWithTracking(int id)
        {

        }

        public async Task AddCourse(Course course)
        {
            await _courseRepository.AddAsync(course);
        }

        public async Task Update(Course course)
        {
            await _courseRepository.UpdateAsync(course);
        }

        public async Task<bool> DeleteCourse(int id)
        {
            var result = await _courseRepository.DeleteSoftAsync(id);
            return result;
        }
    }
}
