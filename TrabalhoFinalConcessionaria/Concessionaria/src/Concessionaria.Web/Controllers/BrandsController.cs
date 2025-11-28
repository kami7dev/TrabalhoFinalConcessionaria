using Microsoft.AspNetCore.Mvc;
using Concessionaria.Application.Interfaces;
using Concessionaria.Application.DTOs;

namespace Concessionaria.Web.Controllers
{
    public class BrandsController : Controller
    {
        private readonly IBrandService _brandService;

        public BrandsController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _brandService.GetAllAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBrandViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            await _brandService.CreateAsync(vm);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var brand = await _brandService.GetByIdAsync(id);
            if (brand == null) return NotFound();

            var vm = brand.Adapt<CreateBrandViewModel>();
            vm.Id = brand.Id;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateBrandViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var ok = await _brandService.UpdateAsync(id, vm);
            if (!ok) return NotFound();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var b = await _brandService.GetByIdAsync(id);
            if (b == null) return NotFound();
            return View(b);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ok = await _brandService.DeleteAsync(id);
            if (!ok) return NotFound();
            return RedirectToAction(nameof(Index));
        }
    }
}
