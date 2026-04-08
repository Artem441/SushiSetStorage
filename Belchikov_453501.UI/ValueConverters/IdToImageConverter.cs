using System.Globalization;
using Belchikov_453501.Domain.Abstractions;

namespace Belchikov_453501.UI.ValueConverters;

public class IdToImageConverter : IValueConverter
{
    private readonly IImageService _imageService =
        Microsoft.Maui.Controls.Application.Current!
            .Handler
            .MauiContext
            .Services
            .GetRequiredService<IImageService>();


    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not int id || id <= 0)
            return "placeholder.jpg";
        return _imageService.ImageExists(id)
            ? ImageSource.FromFile(_imageService.GetImagePath(id))
            : "placeholder.jpg";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}