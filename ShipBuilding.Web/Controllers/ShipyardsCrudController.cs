using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ShipBuilding.Entities;
using ShipBuilding.Repositories.Extensions;
using ShipBuilding.Repositories.Interfaces;
using ShipBuilding.Web.Models.ShipyardModels;
using static ShipBuilding.Settings.UiSettings;
using static ShipBuilding.Web.Resources.WebMessages;

namespace ShipBuilding.Web.Controllers
{
    public class ShipyardsCrudController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IShipyardsRepository _repository;
        private readonly IEnumerable<Shipyard> _objects;

        public ShipyardsCrudController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _repository = _unitOfWork.ShipyardsRepository;
            _objects = _repository.GetAll();
        }

        // ---------------------------------------------------------------------------

        public IActionResult Index(ShipyardsFilter filter,
            ShipyardsSortingInfo sortingInfo, string? sortFieldName)
        {
            filter      ??= new();
            sortingInfo ??= new();
            var data = _mapper.Map<List<ShipyardBrowsingModel>>(_objects);
            var model = new ShipyardSelectionModel(filter, sortingInfo, data, sortFieldName);
            return View(model);
        }

        // ---------------------------------------------------------------------------

        [HttpGet]
        public ActionResult Details(int id)
        {
            var obj = _repository.GetById(id);
            if (obj == null) return NotFound();

            return View(_mapper.Map<ShipyardEditingModel>(obj));
        }

        // ---------------------------------------------------------------------------

        [HttpGet]
        public ActionResult Create() => View(new ShipyardEditingModel());

        [HttpPost]
        public ActionResult Create(ShipyardEditingModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _mapper.Map<Shipyard>(model);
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
                        TempData["message"] = CreatedMessage(ShipyardCaption, obj.Key);
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("",
                            CreatingErrorMessage(ShipyardCaption, ex.Message));
                    }
                }
            }
            return View(model);
        }

        // ---------------------------------------------------------------------------

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var obj = _repository.GetById(id);
            if (obj == null) return NotFound();
            return View(_mapper.Map<ShipyardEditingModel>(obj));
        }

        [HttpPost]
        public ActionResult Edit(ShipyardEditingModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _mapper.Map<Shipyard>(model);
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
                        TempData["message"] = UpdatedMessage(ShipyardCaption, obj.Key);
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("",
                            UpdatingErrorMessage(ShipyardCaption, ex.Message));
                    }
                }
            }
            return View(model);
        }

        // ---------------------------------------------------------------------------

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var obj = _objects.FirstOrDefault(e => e.Id == id);
            if (obj == null) return NotFound();
            return View(_mapper.Map<ShipyardEditingModel>(obj));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var obj = _objects.FirstOrDefault(e => e.Id == id);
            if (obj == null)
            {
                TempData["message"] = NotFoundMessage(ShipyardCaption, id);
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
                TempData["message"] = DeletedMessage(ShipyardCaption, obj.Key);
            }
            return RedirectToAction("Index");
        }
    }
}
