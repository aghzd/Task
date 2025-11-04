using AutoMapper;
using ConsumeApi.Data;
using ConsumeApi.DTOs.Country;
using ConsumeApi.Models;
using ConsumeApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsumeApi.Services
{
    public class CountryService : ICountryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public CountryService(AppDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task CreateAsync(CountryCreateDto model)
        {
            await _context.Countries.AddAsync(_mapper.Map<Country>(model));
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null)
                throw new Exception("Country not found");
            _context.Countries.Remove(country);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(int id, CountryEditDto model)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null)
                throw new Exception("Country not found");
             _context.Countries.Update(_mapper.Map(model,country));
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CountryDto>> GetAllAsync()
        {
            var countries = await _context.Countries.ToListAsync();
            return _mapper.Map<IEnumerable<CountryDto>>(countries);
        }

        public async Task<CountryDto> GetByIdAsync(int id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country == null)
                throw new Exception("Country not found");
            return  _mapper.Map<CountryDto>(country);
        }
    }
}