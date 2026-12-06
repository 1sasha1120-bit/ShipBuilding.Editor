using System.ComponentModel.DataAnnotations;
using ShipBuilding.Types;
using ShipBuilding.Web.Models.ShipModels;
using ShipBuilding.Web.Models.ShipProjectModels;
using static ShipBuilding.Settings.UiSettings;

namespace ShipBuilding.Web.Models.DashboardModels
{
    public record DashboardModel
    {
        [Display(Name = TypeOfShipsHeader)]
        public int TypesCount { get; init; }

        [Display(Name = ShipyardsHeader)]
        public int ShipyardsCount { get; init; }

        [Display(Name = ProjectsHeader)]
        public int ProjectsCount { get; init; }

        [Display(Name = ShipsHeader)]
        public int ShipsCount { get; init; }

        [Display(Name = ShipsByStatusHeader)]
        public IReadOnlyList<StatusShare> ShipsByStatus { get; init; } = [];

        [Display(Name = TopShipyardsHeader)]
        public IReadOnlyList<ShipyardSummary> Shipyards { get; init; } = [];

        [Display(Name = LatestShipsHeader)]
        public IReadOnlyList<ShipBrowsingModel> LatestShips { get; init; } = [];

        [Display(Name = BudgetHeader)]
        public BudgetSummary? Budget { get; init; }

        [Display(Name = ProjectsWithoutShipsHeader)]
        public IReadOnlyList<ShipProjectBrowsingModel> ProjectsWithoutShips { get; init; } = [];

        [Display(Name = ShipsByCategoryHeader)]
        public IReadOnlyList<CategoryShare> ShipsByCategory { get; init; } = [];
    }

    public record StatusShare
    {
        [Display(Name = StatusCaption)]
        public ShipStatus Status { get; init; }

        [Display(Name = CountCaption)]
        public int Count { get; init; }

        [Display(Name = PercentCaption)]
        public double Percent { get; init; }
    }

    public record CategoryShare
    {
        public int? Id { get; init; }

        [Display(Name = CategoryCaption)]
        public string? Name { get; init; }

        [Display(Name = CountCaption)]
        public int Count { get; init; }

        [Display(Name = PercentCaption)]
        public double Percent { get; init; }
    }

    public record ShipyardSummary
    {
        public int Id { get; init; }

        [Display(Name = ShipyardCaption)]
        public string? Name { get; init; }

        [Display(Name = CountryNameCaption)]
        public string? CountryName { get; init; }

        [Display(Name = ShipsCountCaption)]
        public int ShipsCount { get; init; }

        [Display(Name = ProjectsCountCaption)]
        public int ProjectsCount { get; init; }
    }

    public record BudgetSummary
    {
        [Display(Name = TotalBudgetCaption)]
        public decimal Total { get; init; }

        [Display(Name = AverageBudgetCaption)]
        public decimal Average { get; init; }

        [Display(Name = ProjectsWithBudgetCaption)]
        public int ProjectsWithBudget { get; init; }

        [Display(Name = MostExpensiveProjectCaption)]
        public ShipProjectBrowsingModel? MostExpensive { get; init; }
    }
}
