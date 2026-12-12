using ControlDeBrigadas.API.Dtos.Brigadas;
using ControlDeBrigadas.API.Entities;

namespace ControlDeBrigadas.API.Mappers
{
    public class MappersEntitiesAndDtos
    {
        public static List<BrigadaListDto> ListEntityToListDto(List<BrigadaEntity> entity)
        {
            //**Filtrar la lista de entidades para que solo se incluyan las propiedades necesarias para el DTO**
            return entity.Select(brigada => new BrigadaListDto
            {
                BrigadaType = brigada.BrigadaType,
                Description = brigada.Description,
                MembersCount = brigada.MembersCount,
                Active = brigada.Active,
            }).ToList();
            
        }
    }
}