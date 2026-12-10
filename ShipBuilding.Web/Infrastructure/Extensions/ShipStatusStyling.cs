using ShipBuilding.Types;

namespace ShipBuilding.Web.Infrastructure.Extensions
{
    public static class ShipStatusStyling
    {
        public static string GetBootstrapColor(this ShipStatus status) => status switch
        {
            ShipStatus.InService      => "success",
            ShipStatus.UnderRepair    => "warning",
            ShipStatus.InReserve      => "secondary",
            ShipStatus.Decommissioned => "danger",
            _                         => "light"
        };
    }
}
