namespace ShipBuilding.Web.Services
{
    // Директор (GoF): знає, які кроки і в якому порядку складають панель
    public class DashboardDirector
    {
        private const int TopCount = 5;

        private readonly IDashboardBuilder _builder;

        public DashboardDirector(IDashboardBuilder builder)
        {
            _builder = builder;
        }

        // Повна панель головної сторінки
        public void BuildFullDashboard()
        {
            _builder.BuildCounts();
            _builder.BuildShipsByStatus();
            _builder.BuildShipsByCategory();
            _builder.BuildBudget();
            _builder.BuildTopShipyards(TopCount);
            _builder.BuildLatestShips(TopCount);
            _builder.BuildProjectsWithoutShips();
        }
    }
}
