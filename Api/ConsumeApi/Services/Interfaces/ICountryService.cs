using ConsumeApi.DTOs.Country;

namespace ConsumeApi.Services.Interfaces
{
    public interface ICountryService
    {
        Task CreateAsync(CountryCreateDto model);
        Task<IEnumerable<CountryDto>> GetAllAsync();
        Task<CountryDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task EditAsync(int id,CountryEditDto model);
    }
}