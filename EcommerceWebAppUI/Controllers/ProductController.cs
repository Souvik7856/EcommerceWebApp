using EcommerceWebAppUI.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceWebAppUI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        #region API Call
        public async Task<IActionResult> AllProducts()
        {
            var products = await _productService.GetAllProductsWithCategoryAsync();            
            return Json(new {data = products});
        }
        #endregion
        //public IActionResult Index()
        //{
        //    return View();
        //}
        //[HttpGet]
        //public IActionResult CreateUpdate(int Id) 
        //{
        //    return View();
        //}
        //[HttpPost]
        //public IActionResult CreateUpdate(int Id)
        //{
        //    return View();
        //}
        //[HttpPost]
        //public IActionResult Delete(int Id)
        //{
        //    return View();
        //}
    }
}
