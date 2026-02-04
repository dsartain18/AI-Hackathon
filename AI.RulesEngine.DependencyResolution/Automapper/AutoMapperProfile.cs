using AI.RulesEngine.Dto;
using AI.RulesEngine.Entities.Entities;
using AutoMapper;

namespace AI.RulesEngine.DependencyResolution.Automapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Add your AutoMapper mappings here
            // Example:
            // CreateMap<SourceDto, DestinationEntity>().ReverseMap();
            CreateMap<ProductDto, ProductEntity>().ReverseMap();
            CreateMap<ProductRulesDto, ProductRulesEntity>().ReverseMap();  
        }
    }
}
