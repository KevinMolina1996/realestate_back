using RealEstate.Application.Interfaces;

namespace RealEstate.Application.Services;

public class ImageService : IImageService
{
    private const string ImagesFolder = "wwwroot/images";

    public async Task<string> UploadAsync(string base64Image, string fileName, string hostBase)
    {
        var imageBytes = Convert.FromBase64String(base64Image);
        Directory.CreateDirectory(ImagesFolder);

        var filePath = Path.Combine(ImagesFolder, fileName);
        await File.WriteAllBytesAsync(filePath, imageBytes);

        return $"{hostBase}/images/{fileName}";
    }
}