using AutoMapper;
using ShipBuilding.Entities;
using ShipBuilding.Web.Infrastructure.Mapping;

namespace ShipBuilding.Web.Models.ShipModels
{
    public class ShipProfile : Profile
    {
        public ShipProfile()
        {
            // ShipyardName, TypeOfShipName, ProjectName беруться з Shipyard.Name,
            // TypeOfShip.Name, Project.Name автоматично (flattening)
            CreateMap<Ship, ShipBrowsingModel>();
            CreateMap<Ship, ShipEditingModel>();

            CreateMap<ShipEditingModel, Ship>()
                .ForMember(d => d.Shipyard,
                    o => o.MapFrom<ShipyardByNameResolver, string?>(s => s.ShipyardName))
                .ForMember(d => d.TypeOfShip,
                    o => o.MapFrom<TypeOfShipByNameResolver, string?>(s => s.TypeOfShipName))
                .ForMember(d => d.Project,
                    o => o.MapFrom<ShipProjectByNameResolver, string?>(s => s.ProjectName));
        }
    }
}
