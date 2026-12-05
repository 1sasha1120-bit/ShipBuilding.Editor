using AutoMapper;
using ShipBuilding.Entities;
using ShipBuilding.Web.Infrastructure.Mapping;

namespace ShipBuilding.Web.Models.TypeOfShipModels
{
    public class TypeOfShipProfile : Profile
    {
        public TypeOfShipProfile()
        {
            // ParentId і ParentName беруться з Parent.Id і Parent.Name автоматично (flattening);
            // Depth і Children для дерева заповнює TypeOfShipSelectionModel
            CreateMap<TypeOfShip, TypeOfShipBrowsingModel>();
            CreateMap<TypeOfShip, TypeOfShipEditingModel>();

            CreateMap<TypeOfShipEditingModel, TypeOfShip>()
                .ForMember(d => d.Parent,
                    o => o.MapFrom<TypeOfShipByNameResolver, string?>(s => s.ParentName));
        }
    }
}
