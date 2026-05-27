using AutoMapper;
using ControlGastos.Domain.Entities;
using ControlGastos.Web.DTOs;

namespace ControlGastos.Web.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Categoria, CategoriaDto>().ReverseMap();
        CreateMap<Transaccion, TransaccionDto>()
            .ForMember(d => d.CategoriaNombre, o => o.MapFrom(s => s.Categoria != null ? s.Categoria.Nombre : ""))
            .ForMember(d => d.CategoriaTipo, o => o.MapFrom(s => s.Categoria != null ? s.Categoria.Tipo.ToString() : ""));
        CreateMap<TransaccionDto, Transaccion>();
    }
}
