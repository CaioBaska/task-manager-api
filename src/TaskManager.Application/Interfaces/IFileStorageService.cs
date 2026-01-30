namespace TaskManager.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveAsync(string fileName, Stream content);
    }
}
