using System.ComponentModel.DataAnnotations;
using ShipBuilding.Types;
using ShipBuilding.Web.Models.ShipModels;
using ShipBuilding.Web.Models.ShipProjectModels;
using static ShipBuilding.Settings.UiSettings;

namespace ShipBuilding.Web.Models.DashboardModels
{
    public class DashboardModel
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

    public record StatusShare(
        [property: Display(Name = StatusCaption)] ShipStatus Status,
        [property: Display(Name = CountCaption)] int Count,
        [property: Display(Name = PercentCaption)] double Percent);

    public record CategoryShare(
        int? Id,
        [property: Display(Name = CategoryCaption)] string? Name,
        [property: Display(Name = CountCaption)] int Count,
        [property: Display(Name = PercentCaption)] double Percent);

    public record ShipyardSummary(
        int Id,
        [property: Display(Name = ShipyardCaption)] string? Name,
        [property: Display(Name = CountryNameCaption)] string? CountryName,
        [property: Display(Name = ShipsCountCaption)] int ShipsCount,
        [property: Display(Name = ProjectsCountCaption)] int ProjectsCount);

    public record BudgetSummary(
        [property: Display(Name = TotalBudgetCaption)] decimal Total,
        [property: Display(Name = AverageBudgetCaption)] decimal Average,
        [property: Display(Name = ProjectsWithBudgetCaption)] int ProjectsWithBudget,
        [property: Display(Name = MostExpensiveProjectCaption)] ShipProjectBrowsingModel? MostExpensive);
}
