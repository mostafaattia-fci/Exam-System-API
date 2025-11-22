using Exam_System.Data;
using Exam_System.Models;

namespace Exam_System.Repository
{
    public class InstructorRepository : GeneralRepository<Instructor>
    {
        private readonly ExamContext _examContext;

        public InstructorRepository(ExamContext examContext) : base(examContext)
        {
            _examContext = examContext;
        }
    }
}
