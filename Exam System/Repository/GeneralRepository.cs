using Exam_System.Data;
using Exam_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Exam_System.Repository
{
    public class GeneralRepository<T> where T : BaseModel
    {
        ExamContext _examContext;
        DbSet<T> _dbSet;

        public GeneralRepository(ExamContext examContext)
        {
            _examContext = examContext;
            _dbSet = _examContext.Set<T>();
        }

        public IQueryable<T> GetAll()
        {
            return _dbSet.Where(x => !x.IsDeleted);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _examContext.SaveChangesAsync();
        }

        public async Task<T> GetByIDAsync(int id)
        {
            var res = await _dbSet.FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted).ConfigureAwait(false);
            return res;
        }

        public async Task<T> GetByIDWithTracking(int id)
        {
            var res = await _dbSet.AsTracking().FirstOrDefaultAsync(x => x.ID == id);
            return res;
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _examContext.SaveChangesAsync();
        }

        public async Task<bool> DeleteSoftAsync(int id)
        {
            var res = await GetByIDWithTracking(id);
            if (res == null) return false;
            res.IsDeleted = true;
            await _examContext.SaveChangesAsync();
            return true;
        }
    }
}
