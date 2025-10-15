using EcommerceWebAppUI.Models;

namespace EcommerceWebAppUI.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductWithCategory>> GetAllProductsWithCategoryAsync();
    }
}
