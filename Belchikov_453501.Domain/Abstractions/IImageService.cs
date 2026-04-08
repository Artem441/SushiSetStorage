namespace Belchikov_453501.Domain.Abstractions;

public interface IImageService
{
    string GetImagePath(int id);
    bool ImageExists(int id);
    Task SaveImageAsync(int id, Stream imageStream);
    void EnsureDirectoryExists();
}