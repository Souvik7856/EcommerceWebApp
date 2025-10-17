using EcommerceWebAppUI.Models;
using EcommerceWebAppUI.ViewModels.ProductsViewModel;

namespace EcommerceWebAppUI.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductWithCategory>> GetAllProductsWithCategoryAsync();
        Task<CreateUpdateProductViewModel> GetProductWithCategoryAsync(int productId);
    }
}
