using ShipBuilding.Web.Models.DashboardModels;

namespace ShipBuilding.Web.Services
{
    // Будівельник (GoF): кожен крок будує одну частину панелі
    public interface IDashboardBuilder
    {
        void BuildCounts();
        void BuildShipsByStatus();
        void BuildShipsByCategory();
        void BuildBudget();
        void BuildTopShipyards(int count);
        void BuildLatestShips(int count);
        void BuildProjectsWithoutShips();

        DashboardModel GetResult();
    }
}
