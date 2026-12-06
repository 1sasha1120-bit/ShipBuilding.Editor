using AutoMapper;
using ShipBuilding.Entities;
using ShipBuilding.Repositories.Interfaces;
using ShipBuilding.Types;
using ShipBuilding.Web.Models.DashboardModels;
using ShipBuilding.Web.Models.ShipModels;
using ShipBuilding.Web.Models.ShipProjectModels;
using static ShipBuilding.Settings.UiSettings;

namespace ShipBuilding.Web.Services
{
    // Конкретний будівельник (GoF): рахує частини панелі зі знімка даних
    public class DashboardBuilder : IDashboardBuilder
    {
        private readonly IMapper _mapper;
        private readonly List<TypeOfShip> _types;
        private readonly List<Shipyard> _shipyards;
        private readonly List<ShipProject> _projects;
        private readonly List<Ship> _ships;

        private DashboardModel _model = new();

        public DashboardBuilder(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _mapper = mapper;

            // Знімок поточних даних, щоб усі кроки бачили той самий стан
            _types = unitOfWork.TypeOfShipsRepository.GetAll().ToList();
            _shipyards = unitOfWork.ShipyardsRepository.GetAll().ToList();
            _projects = unitOfWork.ShipProjectsRepository.GetAll().ToList();
            _ships = unitOfWork.ShipsRepository.GetAll().ToList();
        }

        public void BuildCounts()
        {
            _model = _model with
            {
                TypesCount = _types.Count,
                ShipyardsCount = _shipyards.Count,
                ProjectsCount = _projects.Count,
                ShipsCount = _ships.Count
            };
        }

        public void BuildShipsByStatus()
        {
            _model = _model with
            {
                ShipsByStatus = _ships
                    .GroupBy(e => e.Status)
                    .OrderBy(g => g.Key == ShipStatus.Unknown ? int.MaxValue : (int)g.Key)
                    .Select(g => new StatusShare
                    {
                        Status = g.Key,
                        Count = g.Count(),
                        Percent = 100.0 * g.Count() / _ships.Count
                    })
                    .ToList()
            };
        }

        public void BuildShipsByCategory()
        {
            bool hasSingleRoot = _types.Count(t => t.Parent is null) == 1;

            _model = _model with
            {
                ShipsByCategory = _ships
                    .GroupBy(s => GetCategory(s.TypeOfShip, skipRoot: hasSingleRoot))
                    .Select(g => new CategoryShare
                    {
                        Id = g.Key?.Id,
                        Name = g.Key?.Name ?? WithoutTypeCaption,
                        Count = g.Count(),
                        Percent = 100.0 * g.Count() / _ships.Count
                    })
                    .OrderBy(c => c.Id is null)          // "Без типу" — в кінці
                    .ThenByDescending(c => c.Count)
                    .ThenBy(c => c.Name)
                    .ToList()
            };
        }

        public void BuildBudget()
        {
            var withBudget = _projects.Where(p => p.Budget.HasValue).ToList();
            if (withBudget.Count == 0) return;

            var mostExpensive = withBudget.MaxBy(p => p.Budget!.Value)!;
            _model = _model with
            {
                Budget = new BudgetSummary
                {
                    Total = withBudget.Sum(p => p.Budget!.Value),
                    Average = withBudget.Average(p => p.Budget!.Value),
                    ProjectsWithBudget = withBudget.Count,
                    MostExpensive = _mapper.Map<ShipProjectBrowsingModel>(mostExpensive)
                }
            };
        }

        public void BuildTopShipyards(int count)
        {
            _model = _model with
            {
                Shipyards = _shipyards
                    .Select(y => new ShipyardSummary
                    {
                        Id = y.Id,
                        Name = y.Name,
                        CountryName = y.CountryName,
                        ShipsCount = _ships.Count(s => ReferenceEquals(s.Shipyard, y)),
                        ProjectsCount = _projects.Count(p => ReferenceEquals(p.Shipyard, y))
                    })
                    .OrderByDescending(y => y.ShipsCount)
                    .ThenBy(y => y.Name)
                    .Take(count)
                    .ToList()
            };
        }

        public void BuildLatestShips(int count)
        {
            _model = _model with
            {
                LatestShips = _mapper.Map<List<ShipBrowsingModel>>(_ships
                    .Where(e => e.LaunchDate.HasValue)
                    .OrderByDescending(e => e.LaunchDate)
                    .Take(count))
            };
        }

        public void BuildProjectsWithoutShips()
        {
            _model = _model with
            {
                ProjectsWithoutShips = _mapper.Map<List<ShipProjectBrowsingModel>>(_projects
                    .Where(p => !_ships.Any(s => s.Project?.Id == p.Id))
                    .OrderBy(p => p.Name))
            };
        }

        public DashboardModel GetResult() => _model;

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
