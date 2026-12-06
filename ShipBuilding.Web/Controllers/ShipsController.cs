using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ShipBuilding.Entities;
using ShipBuilding.Repositories.Extensions;
using ShipBuilding.Repositories.Interfaces;
using ShipBuilding.Web.Models.ShipModels;
using static ShipBuilding.Settings.UiSettings;
using static ShipBuilding.Web.Resources.WebMessages;

namespace ShipBuilding.Web.Controllers
{
    public class ShipsCrudController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IShipsRepository _repository;

        public ShipsCrudController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _repository = _unitOfWork.ShipsRepository;
        }

        // ---------------------------------------------------------------------------

        public IActionResult Index(ShipsFilter filter,
            ShipsSortingInfo sortingInfo, string? sortFieldName)
        {
            filter ??= new();
            sortingInfo ??= new();
            filter.ShipyardSelectList = SelectListCreator.CreateShipyardSelectList(_unitOfWork, filter.ShipyardName);
            filter.TypeOfShipSelectList = SelectListCreator.CreateTypeOfShipSelectList(_unitOfWork, filter.TypeOfShipName);
            var data = _mapper.Map<List<ShipBrowsingModel>>(_repository.GetAll());
            var model = new ShipSelectionModel(filter, sortingInfo, data, sortFieldName);
            return View(model);
        }

        // ---------------------------------------------------------------------------

        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                var obj = _repository.GetById(id);
                if (obj == null) return NotFound();

                return View(_mapper.Map<ShipEditingModel>(obj));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // ---------------------------------------------------------------------------

        [HttpGet]
        public IActionResult Create()
        {
            var model = new ShipEditingModel();
            FillSelectLists(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(ShipEditingModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _mapper.Map<Ship>(model);
                if (!obj.CheckCreation(_unitOfWork, out string? message))
                {
                    ModelState.AddModelError("", message!);
                }
                else
                {
                    try
                    {
                        _repository.Add(obj);
                        _unitOfWork.Save();

                        TempData["message"] = CreatedMessage(ShipCaption, obj.Key);
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("",
                            CreatingErrorMessage(ShipCaption, ex.Message));
                    }
                }
            }
            FillSelectLists(model);
            return View(model);
        }

        // ---------------------------------------------------------------------------

        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var obj = _repository.GetById(id);
                if (obj == null) return NotFound();

                var model = _mapper.Map<ShipEditingModel>(obj);
                FillSelectLists(model);
                return View(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult Edit(ShipEditingModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _mapper.Map<Ship>(model);
                if (!obj.CheckUpdating(_unitOfWork, out string message))
                {
                    ModelState.AddModelError("", message);
                }
                else
                {
                    try
                    {
                        _repository.Update(obj);
                        _unitOfWork.Save();

                        TempData["message"] = UpdatedMessage(ShipCaption, obj.Key);
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("",
                            UpdatingErrorMessage(ShipCaption, ex.Message));
                    }
                }
            }
            FillSelectLists(model);
            return View(model);
        }

        // ---------------------------------------------------------------------------

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var obj = _repository.GetAll().FirstOrDefault(e => e.Id == id);
            if (obj == null) return NotFound();

            return View(_mapper.Map<ShipEditingModel>(obj));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken] // для захисту від CSRF-атак
        public IActionResult DeleteConfirmed(int id)
        {
            var obj = _repository.GetAll().FirstOrDefault(e => e.Id == id);
            if (obj == null)
            {
                TempData["message"] = NotFoundMessage(ShipCaption, id);
            }
            else
            {
                _repository.Delete(id);
                _unitOfWork.Save();
                TempData["message"] = DeletedMessage(ShipCaption, obj.Key);
            }
            return RedirectToAction("Index");
        }

        // ---------------------------------------------------------------------------

        // Списки для випадних меню форми з поточним вибором
        private void FillSelectLists(ShipEditingModel model)
        {
            model.ShipyardSelectList = SelectListCreator.CreateShipyardSelectList(_unitOfWork, model.ShipyardName);
            model.TypeOfShipSelectList = SelectListCreator.CreateTypeOfShipSelectList(_unitOfWork, model.TypeOfShipName);
            model.ProjectSelectList = SelectListCreator.CreateProjectSelectList(_unitOfWork, model.ProjectName);
        }
    }
}
