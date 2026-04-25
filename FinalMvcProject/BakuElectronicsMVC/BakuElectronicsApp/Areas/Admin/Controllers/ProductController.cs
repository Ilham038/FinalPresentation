using BakuElectronicsApp.Helpers.Constants;
using BakuElectronicsApp.Services.Interfaces;
using BakuElectronicsApp.ViewModels.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BakuElectronicsApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = $"{Role.SuperAdmin},{Role.Admin}")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ISubCategoryService _subCategoryService;

        public ProductController(
            IProductService productService,
            ISubCategoryService subCategoryService)
        {
            _productService = productService;
            _subCategoryService = subCategoryService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _productService.GetAllAsync();
            return View(data);
        }

        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                var data = await _productService.GetByIdAsync(id);
                return View(data);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> Create()
        {
            ProductCreateVM vm = new()
            {
                Categories = await _subCategoryService.GetCategorySelectItemsAsync(),
                SubCategories = []
            };

            vm.Specifications.Add(new ProductSpecificationItemVM());

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateVM vm)
        {
            vm.Categories = await _subCategoryService.GetCategorySelectItemsAsync();
            vm.SubCategories = await _subCategoryService.GetSubCategorySelectItemsAsync(vm.CategoryId);

            if (vm.Specifications is null || !vm.Specifications.Any())
                vm.Specifications = [new ProductSpecificationItemVM()];

            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                await _productService.CreateAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var data = await _productService.GetEditModelAsync(id);

                if (data.Specifications is null || !data.Specifications.Any())
                    data.Specifications = [new ProductSpecificationItemVM()];

                return View(data);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductEditVM vm)
        {
            await LoadEditFallbackDataAsync(vm);

            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                await _productService.EditAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadEditFallbackDataAsync(vm);
                return View(vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _productService.DeleteAsync(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSubCategories(int categoryId)
        {
            var data = await _subCategoryService.GetSubCategorySelectItemsAsync(categoryId);

            var result = data.Select(x => new
            {
                value = x.Value,
                text = x.Text
            });

            return Json(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int id)
        {
            try
            {
                await _productService.DeleteImageAsync(id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private async Task LoadEditFallbackDataAsync(ProductEditVM vm)
        {
            vm.Categories = await _subCategoryService.GetCategorySelectItemsAsync();
            vm.SubCategories = await _subCategoryService.GetSubCategorySelectItemsAsync(vm.CategoryId);

            try
            {
                var existing = await _productService.GetEditModelAsync(vm.Id);
                vm.ExistingImages = existing.ExistingImages;
                vm.ExistingMainImage = existing.ExistingMainImage;
            }
            catch (KeyNotFoundException)
            {
            }

            if (vm.Specifications is null || !vm.Specifications.Any())
                vm.Specifications = [new ProductSpecificationItemVM()];
        }
    }
}
