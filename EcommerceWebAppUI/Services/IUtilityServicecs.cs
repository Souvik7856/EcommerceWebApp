namespace EcommerceWebAppUI.Services
{
    public interface IUtilityServicecs
    {
        Task<string> SaveImage(string ContainerName, IFromFile file);
        Task<string> EditImage(string ContainerName, IFormFile file, string dbPath);
        Task DeleteImage(string ContainerName,string dbPath);
        
    }

    public interface IFromFile
    {
    }
}
