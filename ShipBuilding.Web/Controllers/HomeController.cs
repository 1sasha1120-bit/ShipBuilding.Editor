using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ShipBuilding.Repositories.Interfaces;
using ShipBuilding.Web.Models;
using ShipBuilding.Web.Models.ShipModels;
using ShipBuilding.Web.Models.ShipProjectModels;
using ShipBuilding.Web.Models.ShipyardModels;
using ShipBuilding.Web.Models.TypeOfShipModels;
using ShipBuilding.Web.Services;
using System.Diagnostics;

namespace ShipBuilding.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public HomeController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var builder = new DashboardBuilder(_unitOfWork, _mapper);
            new DashboardDirector(builder).BuildFullDashboard();
            return View(builder.GetResult());
        }

        public IActionResult TypeOfShips()
        {
            var model = _mapper.Map<List<TypeOfShipBrowsingModel>>(_unitOfWork.TypeOfShipsRepository.GetAll())
                .OrderBy(e => e.Name)
                .ToList();
            return View(model);
        }

        public IActionResult Shipyards()
        {
            var model = _mapper.Map<List<ShipyardBrowsingModel>>(_unitOfWork.ShipyardsRepository.GetAll())
                .OrderBy(e => e.Name)
                .ToList();
            return View(model);
        }

        public IActionResult ShipProjects()
        {
            var model = _mapper.Map<List<ShipProjectBrowsingModel>>(_unitOfWork.ShipProjectsRepository.GetAll())
                .OrderBy(e => e.Name)
                .ToList();
            return View(model);
        }

        public IActionResult Ships()
        {
            var model = _mapper.Map<List<ShipBrowsingModel>>(_unitOfWork.ShipsRepository.GetAll())
                //.OrderBy(e => e.Name)
                .ToList();
            return View(model);
        }

        public IActionResult About()
        {
            return View();
        }

        // Сторінка необроблених помилок поза режимом розробки (див. UseExceptionHandler у Program.cs)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
