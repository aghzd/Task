using ConsumeApi.Data;
using ConsumeApi.DTOs.Student;
using ConsumeApi.Services.Interfaces;

namespace ConsumeApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        public StudentService(AppDbContext context)
        {
            _context = context;
        }
        public Task CreateAsync(StudentCreateDto model)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task EditAsync(int id, StudentEditDto model)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<StudentDto> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
