using AutoMapper;
using ShipBuilding.Entities;
using ShipBuilding.Web.Infrastructure.Mapping;

namespace ShipBuilding.Web.Models.ShipProjectModels
{
    public class ShipProjectProfile : Profile
    {
        public ShipProjectProfile()
        {
            // ShipyardName береться з Shipyard.Name автоматично (flattening)
            CreateMap<ShipProject, ShipProjectBrowsingModel>();
            CreateMap<ShipProject, ShipProjectEditingModel>();

            CreateMap<ShipProjectEditingModel, ShipProject>()
                .ForMember(d => d.Shipyard,
                    o => o.MapFrom<ShipyardByNameResolver, string?>(s => s.ShipyardName));
        }
    }
}
