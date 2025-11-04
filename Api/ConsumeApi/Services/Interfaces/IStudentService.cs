using ConsumeApi.DTOs.Student;

namespace ConsumeApi.Services.Interfaces
{
    public interface IStudentService
    {
        Task CreateAsync(StudentCreateDto model);
        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<StudentDto> GetByIdAsync(int id);
        Task EditAsync(int id, StudentEditDto model);
        Task DeleteAsync(int id);
    }
}
