using AutoMapper;
using ShipBuilding.Entities;
using ShipBuilding.Repositories.Interfaces;
using ShipBuilding.Types;
using ShipBuilding.Web.Models.DashboardModels;
using ShipBuilding.Web.Models.ShipModels;
using ShipBuilding.Web.Models.ShipProjectModels;
using static ShipBuilding.Settings.UiSettings;

namespace ShipBuilding.Web.Infrastructure
{
    public static class DashboardBuilder
    {
        public static DashboardModel Build(IUnitOfWork unitOfWork, IMapper mapper)
        {
            // Знімок поточних даних, щоб усі обрахунки бачили той самий стан
            var types = unitOfWork.TypeOfShipsRepository.GetAll().ToList();
            var shipyards = unitOfWork.ShipyardsRepository.GetAll().ToList();
            var projects = unitOfWork.ShipProjectsRepository.GetAll().ToList();
            var ships = unitOfWork.ShipsRepository.GetAll().ToList();
            bool hasSingleRoot = types.Count(t => t.Parent is null) == 1;

            return new DashboardModel
            {
                TypesCount = types.Count,
                ShipyardsCount = shipyards.Count,
                ProjectsCount = projects.Count,
                ShipsCount = ships.Count,

                ShipsByStatus = ships
                    .GroupBy(e => e.Status)
                    .OrderBy(g => g.Key == ShipStatus.Unknown ? int.MaxValue : (int)g.Key)
                    .Select(g => new StatusShare
                    {
                        Status = g.Key,
                        Count = g.Count(),
                        Percent = 100.0 * g.Count() / ships.Count
                    })
                    .ToList(),

                Shipyards = shipyards
                    .Select(y => new ShipyardSummary
                    {
                        Id = y.Id,
                        Name = y.Name,
                        CountryName = y.CountryName,
                        ShipsCount = ships.Count(s => ReferenceEquals(s.Shipyard, y)),
                        ProjectsCount = projects.Count(p => ReferenceEquals(p.Shipyard, y))
                    })
                    .OrderByDescending(y => y.ShipsCount)
                    .ThenBy(y => y.Name)
                    .Take(5)
                    .ToList(),

                LatestShips = mapper.Map<List<ShipBrowsingModel>>(ships
                    .Where(e => e.LaunchDate.HasValue)
                    .OrderByDescending(e => e.LaunchDate)
                    .Take(5)),

                Budget = GetBudgetSummary(projects, mapper),

                ProjectsWithoutShips = mapper.Map<List<ShipProjectBrowsingModel>>(projects
                    .Where(p => !ships.Any(s => s.Project?.Id == p.Id))
                    .OrderBy(p => p.Name)),

                ShipsByCategory = ships
                    .GroupBy(s => GetCategory(s.TypeOfShip, skipRoot: hasSingleRoot))
                    .Select(g => new CategoryShare
                    {
                        Id = g.Key?.Id,
                        Name = g.Key?.Name ?? WithoutTypeCaption,
                        Count = g.Count(),
                        Percent = 100.0 * g.Count() / ships.Count
                    })
                    .OrderBy(c => c.Id is null)          // "Без типу" — в кінці
                    .ThenByDescending(c => c.Count)
                    .ThenBy(c => c.Name)
                    .ToList()
            };
        }

        private static BudgetSummary? GetBudgetSummary(List<ShipProject> projects, IMapper mapper)
        {
            var withBudget = projects.Where(p => p.Budget.HasValue).ToList();
            if (withBudget.Count == 0) return null;

            var mostExpensive = withBudget.MaxBy(p => p.Budget!.Value)!;
            return new BudgetSummary
            {
                Total = withBudget.Sum(p => p.Budget!.Value),
                Average = withBudget.Average(p => p.Budget!.Value),
                ProjectsWithBudget = withBudget.Count,
                MostExpensive = mapper.Map<ShipProjectBrowsingModel>(mostExpensive)
            };
        }

        // Категорія — тип верхнього рівня; при єдиному корені — його безпосередній нащадок
        private static TypeOfShip? GetCategory(TypeOfShip? type, bool skipRoot)
        {
            if (type is null) return null;

            var path = new List<TypeOfShip>();          // від типу до кореня
            var visited = new HashSet<TypeOfShip>(ReferenceEqualityComparer.Instance);
            for (var t = type; t is not null && visited.Add(t); t = t.Parent)
                path.Add(t);

            return skipRoot && path.Count >= 2 ? path[^2] : path[^1];
        }
    }
}
