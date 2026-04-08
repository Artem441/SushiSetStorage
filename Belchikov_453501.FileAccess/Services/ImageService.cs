using Microsoft.VisualBasic;

namespace Belchikov_453501.FileAccess.Services;

using Domain.Abstractions;

public class ImageService(string baseDirectory) : IImageService
{
    private readonly string _imageDirectory = Path.Combine(baseDirectory, "Images/");

    public string GetImagePath(int id) => Path.Combine(_imageDirectory, $"{id}.jpg");

    public bool ImageExists(int id) => File.Exists(GetImagePath(id));

    public async Task SaveImageAsync(int id, Stream imageStream)
    {
        EnsureDirectoryExists();
        var destPath = GetImagePath(id);
        await using var destStream = File.OpenWrite(destPath);
        await imageStream.CopyToAsync(destStream);
    }
    
    public void EnsureDirectoryExists()
    {
        Directory.CreateDirectory(_imageDirectory);
    }
}