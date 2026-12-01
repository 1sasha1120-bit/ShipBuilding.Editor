using ShipBuilding.Statistics.Dashboard;

namespace ShipBuilding.Repositories.Interfaces
{
    /// <summary>
    /// Репозиторій лише для читання: зведення й обрахунки над даними предметної області.
    /// </summary>
    public interface IStatisticsRepository
    {
        DashboardModel GetDashboard();
    }
}
