using Dapper;
using EcommerceWebAppUI.Data;
using EcommerceWebAppUI.Models;
using EcommerceWebAppUI.ViewModels.ProductsViewModel;
using System.Data;

namespace EcommerceWebAppUI.Services.Implementions
{
    public class ProductService : IProductService
    {
        private readonly DapperContext _context;
        public ProductService(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductWithCategory>> GetAllProductsWithCategoryAsync()
        {
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<ProductWithCategory>("SpGetAllProductsWithCategory", commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<CreateUpdateProductViewModel> GetProductWithCategoryAsync(int productId)
        {
            using (var connection = _context.CreateConnection())
            {
                return await connection.QuerySingleOrDefaultAsync<CreateUpdateProductViewModel>("SpGetProductById", new { ProductId = productId}, commandType: CommandType.StoredProcedure);
            }
        }
    }
    
    
    





}
