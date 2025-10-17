using Dapper;
using EcommerceWebAppUI.Data;
using EcommerceWebAppUI.Models;
using System.Data;
using System.Reflection.Metadata;

namespace EcommerceWebAppUI.Services.Implementions
{
    public class CategoryService : ICategoryService
    {
        private readonly DapperContext _context;

        public CategoryService(DapperContext context)
        {
            _context = context;
        }

        public async Task AddCategoryAsync(Category category)
        {
            var Parameters = new
            {

                category.Name,
                category.DisplayOrder,
                category.CreatedDateTime
            };
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync("SpAddCategory", Parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task DeleteCategoryAsync(int id)
        {
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync("SpDeleteCategory", new { Id = id }, commandType: CommandType.StoredProcedure);

            }
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            using(var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<Category>("SpGetAllCategory", commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            using (var connection = _context.CreateConnection())
            {
                return await connection.QuerySingleOrDefaultAsync<Category>("SpGetCategoryById", new { Id = id }, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            var parameters = new
            {
                category.Id,
                category.Name,
                category.DisplayOrder,
                category.CreatedDateTime
            };
            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync("SpEditCategory",parameters, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
