using ShipBuilding.Types;

namespace ShipBuilding.Web.Infrastructure.Extensions
{
    public static class ShipStatusStyling
    {
        private const string LightColor = "light";

        public static string GetBootstrapColor(this ShipStatus status) => status switch
        {
            ShipStatus.InService      => "success",
            ShipStatus.UnderRepair    => "warning",
            ShipStatus.InReserve      => "secondary",
            ShipStatus.Decommissioned => "danger",
            _                         => LightColor
        };

        public static string GetBootstrapTextColor(this ShipStatus status) =>
            status.GetBootstrapColor() == LightColor ? "dark" : "white";
    }
}
