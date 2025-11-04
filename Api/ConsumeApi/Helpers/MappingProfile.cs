using AutoMapper;
using ConsumeApi.DTOs.Country;
using ConsumeApi.Models;

namespace ConsumeApi.Helpers
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Country, CountryDto>();
            CreateMap<CountryCreateDto, Country>();
            CreateMap<CountryEditDto, Country>();
        }
    }
}
