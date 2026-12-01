using AutoMapper;
using ShipBuilding.Entities;

namespace ShipBuilding.Web.Models.ShipyardModels
{
    public class ShipyardProfile : Profile
    {
        public ShipyardProfile()
        {
            CreateMap<Shipyard, ShipyardBrowsingModel>();
            CreateMap<Shipyard, ShipyardEditingModel>();
            CreateMap<ShipyardEditingModel, Shipyard>();
        }
    }
}
