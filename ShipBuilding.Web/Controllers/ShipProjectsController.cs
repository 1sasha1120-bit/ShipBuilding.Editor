using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ShipBuilding.Entities;
using ShipBuilding.Repositories.Extensions;
using ShipBuilding.Repositories.Interfaces;
using ShipBuilding.Web.Models.ShipProjectModels;
using static ShipBuilding.Settings.UiSettings;
using static ShipBuilding.Web.Resources.WebMessages;

namespace ShipBuilding.Web.Controllers
{
    public class ShipProjectsCrudController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IShipProjectsRepository _repository;

        public ShipProjectsCrudController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _repository = _unitOfWork.ShipProjectsRepository;
        }

        // ---------------------------------------------------------------------------

        public IActionResult Index(ShipProjectsFilter filter,
           ShipProjectsSortingInfo sortingInfo, string? sortFieldName)
        {
            filter      ??= new();
            sortingInfo ??= new();
            filter.ShipyardSelectList = SelectListCreator.CreateShipyardSelectList(_unitOfWork, filter.ShipyardName);
            var data = _mapper.Map<List<ShipProjectBrowsingModel>>(_repository.GetAll());
            var model = new ShipProjectSelectionModel(filter, sortingInfo, data, sortFieldName);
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

                return View(_mapper.Map<ShipProjectEditingModel>(obj));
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
            var model = new ShipProjectEditingModel
            {
                ShipyardSelectList = SelectListCreator.CreateShipyardSelectList(_unitOfWork)
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(ShipProjectEditingModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _mapper.Map<ShipProject>(model);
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

                        TempData["message"] = CreatedMessage(ProjectCaption, obj.Key);
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("",
                            CreatingErrorMessage(ProjectCaption, ex.Message));
                    }
                }
            }
            model.ShipyardSelectList = SelectListCreator.CreateShipyardSelectList(_unitOfWork, model.ShipyardName);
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

                var model = _mapper.Map<ShipProjectEditingModel>(obj);
                model.ShipyardSelectList = SelectListCreator.CreateShipyardSelectList(_unitOfWork, model.ShipyardName);
                return View(model);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult Edit(ShipProjectEditingModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _mapper.Map<ShipProject>(model);
                if (!obj.CheckUpdating(_unitOfWork, out string? message))
                {
                    ModelState.AddModelError("", message!);
                }
                else
                {
                    try
                    {
                        _repository.Update(obj);
                        _unitOfWork.Save();

                        TempData["message"] = UpdatedMessage(ProjectCaption, obj.Key);
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("",
                            UpdatingErrorMessage(ProjectCaption, ex.Message));
                    }
                }
            }
            model.ShipyardSelectList = SelectListCreator.CreateShipyardSelectList(_unitOfWork, model.ShipyardName);
            return View(model);
        }

        // ---------------------------------------------------------------------------

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var obj = _repository.GetAll().FirstOrDefault(e => e.Id == id);
            if (obj == null) return NotFound();

            return View(_mapper.Map<ShipProjectEditingModel>(obj));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var obj = _repository.GetAll().FirstOrDefault(e => e.Id == id);
            if (obj == null)
            {
                TempData["message"] = NotFoundMessage(ProjectCaption, id);
            }
            else
            {
                if (!obj.CheckDeleting(_unitOfWork, out string? message))
                {
                    TempData["error"] = message;
                    return RedirectToAction("Delete", new { id });
                }
                _repository.Delete(id);
                _unitOfWork.Save();
                TempData["message"] = DeletedMessage(ProjectCaption, obj.Key);
            }
            return RedirectToAction("Index");
        }
    }
}
