using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebBanHang_PhamDuongDinhHuy.Models;
using WebBanHang_PhamDuongDinhHuy.Repositories;

namespace WebBanHang_PhamDuongDinhHuy.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public HomeController(IProductRepository productRepository,
                              ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy TẤT CẢ sản phẩm — truyền vào View dạng IEnumerable
            var products = await _productRepository.GetAllAsync();
            var categories = await _categoryRepository.GetAllAsync();

            ViewBag.Categories = categories;
            ViewBag.FeaturedProducts = products.Take(4); // 4 sản phẩm nổi bật

            return View(products); // ← phải là IEnumerable, không phải 1 product
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}