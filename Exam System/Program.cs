using Exam_System.Data;
using Exam_System.Repository;
using Exam_System.Services;
using Microsoft.EntityFrameworkCore;

namespace Exam_System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ExamContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<CourseRepository>();
            builder.Services.AddScoped<ExamRepository>();
            builder.Services.AddScoped<CourseServices>();

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Exam System API V1");
                    c.RoutePrefix = string.Empty; // Swagger UI on root
                });
            }

            app.UseMiddleware<Exam_System.Middleware.ExceptionMiddleware>();
            app.UseHttpsRedirection();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
