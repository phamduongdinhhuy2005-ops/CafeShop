using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebBanHang_PhamDuongDinhHuy.Models;
using WebBanHang_PhamDuongDinhHuy.Repositories;

namespace WebBanHang_PhamDuongDinhHuy.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductController(IProductRepository productRepository,
                                 ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index(int? categoryId, string? search)
        {
            IEnumerable<Product> products;

            if (!string.IsNullOrEmpty(search))
            {
                products = await _productRepository.SearchAsync(search);
                ViewBag.SearchKeyword = search;
            }
            else if (categoryId.HasValue)
            {
                products = await _productRepository.GetByCategoryAsync(categoryId.Value);
                ViewBag.SelectedCategory = categoryId;
            }
            else
            {
                products = await _productRepository.GetAllAsync();
            }

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View(products);
        }

        public async Task<IActionResult> Display(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();

            var related = await _productRepository.GetByCategoryAsync(product.CategoryId);
            ViewBag.RelatedProducts = related.Where(p => p.Id != id).Take(4);
            return View(product);
        }

        public async Task<IActionResult> Add()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Product product, IFormFile? imageUrl)
        {
            if (ModelState.IsValid)
            {
                product.ImageUrl = imageUrl != null
                    ? await SaveImage(imageUrl)
                    : "/images/products/default-coffee.jpg";

                await _productRepository.AddAsync(product);
                TempData["Success"] = $"Sản phẩm \"{product.Name}\" đã được thêm!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(
                await _categoryRepository.GetAllAsync(), "Id", "Name");
            return View(product);
        }

        public async Task<IActionResult> Update(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();

            ViewBag.Categories = new SelectList(
                await _categoryRepository.GetAllAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, Product product, IFormFile? imageUrl)
        {
            ModelState.Remove("ImageUrl");
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var existing = await _productRepository.GetByIdAsync(id);
                if (existing == null) return NotFound();

                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.Description = product.Description;
                existing.CategoryId = product.CategoryId;
                existing.ImageUrl = imageUrl != null
                    ? await SaveImage(imageUrl)
                    : existing.ImageUrl;

                await _productRepository.UpdateAsync(existing);
                TempData["Success"] = $"Sản phẩm \"{product.Name}\" đã được cập nhật!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(
                await _categoryRepository.GetAllAsync(), "Id", "Name");
            return View(product);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product != null)
                TempData["Success"] = $"Sản phẩm \"{product.Name}\" đã được xóa!";
            await _productRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveImage(IFormFile image)
        {
            // Kiểm tra định dạng file
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return "/images/products/default-coffee.jpg";

            var folder = Path.Combine("wwwroot", "images", "products");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString() + extension;
            var path = Path.Combine(folder, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await image.CopyToAsync(stream);

            return "/images/products/" + fileName;
        }
    }
}