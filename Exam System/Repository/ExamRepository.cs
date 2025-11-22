using Exam_System.Data;
using Exam_System.Models;

namespace Exam_System.Repository
{
    public class ExamRepository : GeneralRepository<Exam>
    {
        private readonly ExamContext _examContext;

        public ExamRepository(ExamContext examContext) : base(examContext)
        {
            _examContext = examContext;
        }

        public bool isExist(int examID)
        {
            return _examContext.Exams.Any(e => e.ID == examID && !e.IsDeleted);
        }

        public void RemoveExam(int examID, int courseID)
        {
            if (!isExist(examID))
            {
                throw new Exception("Exam Not Found");
            }

        }
    }
}
