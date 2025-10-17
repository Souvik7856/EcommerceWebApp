using EcommerceWebAppUI.Services;
using EcommerceWebAppUI.ViewModels.ProductsViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceWebAppUI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        #region API Call
        public async Task<IActionResult> AllProducts()
        {
            var products = await _productService.GetAllProductsWithCategoryAsync();            
            return Json(new {data = products});
        }
        #endregion
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> CreateUpdate(int Id)
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.CategoryList = new SelectList(categories, "Id", "Name");
            if(Id == 0)
            {
                return View();
            }
            else
            {
                var productWithCategory = await _productService.GetProductWithCategoryAsync(Id);
                return View(productWithCategory);
            }
            
        }
        [HttpPost]
        public async Task<IActionResult> CreateUpdate(CreateUpdateProductViewModel CrePro)
        {
            return View();
        }
        //[HttpPost]
        //public IActionResult Delete(int Id)
        //{
        //    return View();
        //}
    }
}
