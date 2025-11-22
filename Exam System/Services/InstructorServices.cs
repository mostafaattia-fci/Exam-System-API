using Exam_System.Models;
using Exam_System.Repository;
using Microsoft.EntityFrameworkCore;

namespace Exam_System.Services
{
    public class InstructorServices
    {
        private readonly InstructorRepository _instructorRepository;

        public InstructorServices(InstructorRepository instructorRepository)
        {
            _instructorRepository = instructorRepository;
        }

        public async Task<List<Instructor>> GetInstructors()
        {
            return await _instructorRepository.GetAll().ToListAsync();
        }

        public async Task<ServiceResult<Instructor>> GetByID(int id)
        {
            var instructor = await _instructorRepository.GetByIDAsync(id);
            if (instructor == null)
                return ServiceResult<Instructor>.Fail("Instructor Not Found");

            return ServiceResult<Instructor>.Ok(instructor, "Instructor Found Successfully");
        }

        public async Task<ServiceResult<Instructor>> GetByIDWithTracking(int id)
        {
            var instructor = await _instructorRepository.GetByIDWithTracking(id);
            if (instructor == null)
                return ServiceResult<Instructor>.Fail("Instructor Not Found");

            return ServiceResult<Instructor>.Ok(instructor, "Instructor Found Successfully");
        }

        public async Task<ServiceResult<bool>> AddInstructor(Instructor instructor)
        {
            if (instructor == null)
                return ServiceResult<bool>.Fail("Instructor Cannot Be Null");

            await _instructorRepository.AddAsync(instructor);
            return ServiceResult<bool>.Ok(true, "Instructor Added Successfully");
        }

        public async Task<ServiceResult<bool>> UpdateInstructor(Instructor instructor)
        {
            if (instructor == null)
                return ServiceResult<bool>.Fail("Instructor Not Found");

            await _instructorRepository.UpdateAsync(instructor);
            return ServiceResult<bool>.Ok(true, "Instructor Updated Successfully");
        }

        public async Task<ServiceResult<bool>> DeleteInstructor(int id)
        {
            var exist = await GetByIDWithTracking(id);
            if (!exist.Success)
                return ServiceResult<bool>.Fail("Instructor Not Found");

            await _instructorRepository.DeleteSoftAsync(id);
            return ServiceResult<bool>.Ok(true, "Instructor Deleted Successfully");
        }
    }
}
