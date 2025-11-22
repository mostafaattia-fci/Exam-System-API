using Exam_System.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Exam_System.Data
{
    public class ExamContext : DbContext
    {
        public DbSet<Course> Courses { get; set; }
        public DbSet<Exam> Exams { get; set; }

        public ExamContext(DbContextOptions<ExamContext> options) : base(options)
        {
        }

        public ExamContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=ExamSystem;Integrated Security=True;Encrypt=False;Trust Server Certificate=True")
                .LogTo(log => Debug.WriteLine(log, LogLevel.Information))
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                .EnableSensitiveDataLogging(true);
        }

    }
}
