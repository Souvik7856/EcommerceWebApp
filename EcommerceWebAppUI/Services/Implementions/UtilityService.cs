
namespace EcommerceWebAppUI.Services.Implementions
{
    public class UtilityService : IUtilityServicecs
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _contextAccessor;

        public UtilityService(IWebHostEnvironment webHostEnvironment, IHttpContextAccessor contextAccessor)
        {
            _webHostEnvironment = webHostEnvironment;
            _contextAccessor = contextAccessor;
        }
        //https://localhost:7277/ContainerName/ghyu-iopuy-jkiop-kliop.jpg

        public Task DeleteImage(string ContainerName, string dbPath)
        {
            if (string.IsNullOrEmpty(dbPath))
            {
                return Task.CompletedTask;
            }
            var filename = Path.GetFileName(dbPath);
            var completedPath = Path.Combine(_webHostEnvironment.WebRootPath, ContainerName, filename);
            if(File.Exists(completedPath))
            {
                File.Delete(completedPath);
            }
            return Task.CompletedTask;
        }

        public async Task<string> EditImage(string ContainerName, IFormFile file, string dbPath)
        {
            await DeleteImage(ContainerName, dbPath);
            return await SaveImage(ContainerName, (IFromFile)file);
        }

        //private Task<string> SaveImage(string containerName, IFormFile file)
        //{
        //    throw new NotImplementedException();
        //}

        public Task<string> SaveImage(string ContainerName, IFromFile file)
        {
            
        }
    }
}
