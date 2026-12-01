using System.ComponentModel.DataAnnotations;
using static ShipBuilding.Settings.UiSettings;

namespace ShipBuilding.Web.Models.ShipModels
{
    public class ShipBrowsingModel
    {
        public int Id { get; set; }

        [Display(Name = NameCaption)]
        public string? Name { get; set; }

        [Display(Name = RegistrationNumberCaption)]
        public string? RegistrationNumber { get; set; }

        [Display(Name = LaunchDateCaption)]
        [DataType(DataType.Date)]
        public DateTime? LaunchDate { get; set; }

        [Display(Name = ShipyardCaption)]
        public string? ShipyardName { get; set; }

        [Display(Name = TypeOfShipCaption)]
        public string? TypeOfShipName { get; set; }
    }
}
