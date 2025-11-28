using Microsoft.AspNetCore.Mvc;
using Concessionaria.Application.Interfaces;
using Concessionaria.Application.DTOs;
using Mapster;

namespace Concessionaria.Web.Controllers
{
    public class VehiclesController : Controller
    {
        private readonly IVehicleService _vehicleService;
        private readonly IBrandService _brandService;

        public VehiclesController(IVehicleService vehicleService, IBrandService brandService)
        {
            _vehicleService = vehicleService;
            _brandService = brandService;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _vehicleService.GetAllAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var v = await _vehicleService.GetByIdAsync(id);
            if (v == null) return NotFound();
            return View(v);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Brands = await _brandService.GetAllAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVehicleViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Brands = await _brandService.GetAllAsync();
                return View(vm);
            }

            await _vehicleService.CreateAsync(vm);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var v = await _vehicleService.GetByIdAsync(id);
            if (v == null) return NotFound();

            var vm = v.Adapt<CreateVehicleViewModel>();
            vm.Id = v.Id;

            ViewBag.Brands = await _brandService.GetAllAsync();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateVehicleViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Brands = await _brandService.GetAllAsync();
                return View(vm);
            }

            var ok = await _vehicleService.UpdateAsync(id, vm);
            if (!ok) return NotFound();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var v = await _vehicleService.GetByIdAsync(id);
            if (v == null) return NotFound();
            return View(v);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ok = await _vehicleService.DeleteAsync(id);
            if (!ok) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            var list = await _vehicleService.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var lower = q.Trim().ToLower();
                list = list.Where(v =>
                    (v.Model ?? string.Empty).ToLower().Contains(lower) ||
                    (v.BrandName ?? string.Empty).ToLower().Contains(lower) ||
                    v.Year.ToString().Contains(lower));
            }
            return Json(list);
        }
    }
}
