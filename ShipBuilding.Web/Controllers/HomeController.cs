using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ShipBuilding.Repositories.Interfaces;
using ShipBuilding.Web.Infrastructure;
using ShipBuilding.Web.Infrastructure.Paging;
using ShipBuilding.Web.Models;
using ShipBuilding.Web.Models.ShipModels;
using ShipBuilding.Web.Models.ShipProjectModels;
using ShipBuilding.Web.Models.ShipyardModels;
using System.Diagnostics;

namespace ShipBuilding.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStatisticsRepository _statisticsRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public HomeController(IStatisticsRepository statisticsRepository, IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _statisticsRepository = statisticsRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            return View(_statisticsRepository.GetDashboard());
        }

        public IActionResult TypeOfShips(int page = 1)
        {
            // Плоский список у порядку ієрархії: батьківський тип, за ним його підтипи
            var model = TreeBuilder.BuildFlatList(_unitOfWork.TypeOfShipsRepository.GetAll(), _mapper)
                .ToPagedList(page);
            return View(model);
        }

        public IActionResult Shipyards(int page = 1)
        {
            var model = _mapper.Map<List<ShipyardBrowsingModel>>(_unitOfWork.ShipyardsRepository.GetAll())
                .OrderBy(e => e.Name)
                .ToPagedList(page);
            return View(model);
        }

        public IActionResult ShipProjects(int page = 1)
        {
            var model = _mapper.Map<List<ShipProjectBrowsingModel>>(_unitOfWork.ShipProjectsRepository.GetAll())
                .OrderBy(e => e.Name)
                .ToPagedList(page);
            return View(model);
        }

        public IActionResult Ships(int page = 1)
        {
            var model = _mapper.Map<List<ShipBrowsingModel>>(_unitOfWork.ShipsRepository.GetAll())
                //.OrderBy(e => e.Name)
                .ToPagedList(page);
            return View(model);
        }

        // Сторінка необроблених помилок поза режимом розробки (див. UseExceptionHandler у Program.cs)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
