using Exam_System.Data;
using Exam_System.Models;

namespace Exam_System.Repository
{
    public class CourseRepository : GeneralRepository<Course>
    {
        private readonly ExamContext _examcontext;

        public CourseRepository(ExamContext examContext) : base(examContext)
        {
            _examcontext = examContext;
        }

        public bool IsExist(int courseID)
        {
            return _examcontext.Courses.Any(c => c.ID == courseID && !c.IsDeleted);
        }

        //    public IQueryable<Course> GetAllCourses()
        //    {
        //        return _examcontext.Courses.Where(c => c.IsDeleted == false);
        //    }

        //    public async Task<bool> AddCourseAsync(Course course)
        //    {
        //        if (course != null)
        //        {
        //            await _examcontext.Courses.AddAsync(course);
        //            return true;
        //        }

        //        return false;
        //    }

        //    public async Task<Course> GetCourseByIDAsync(int id)
        //    {
        //        var course = await _examcontext.Courses.AsTracking()
        //            .FirstOrDefaultAsync(c => c.ID == id && c.IsDeleted == false);
        //        return course;
        //    }

        //    public async Task<bool> DeleteCourseSoftAsync(int id)
        //    {
        //        var course = await _examcontext.Courses.AsTracking()
        //            .Where(c => c.ID == id)
        //            .FirstOrDefaultAsync();

        //        if (course != null)
        //        {
        //            course.IsDeleted = true;
        //            await _examcontext.SaveChangesAsync();
        //            return true;
        //        }
        //        return false;
        //    }

        //    public async Task SaveChangesAsync()
        //    {
        //        await _examcontext.SaveChangesAsync();
        //    }
        //}
    }
}
