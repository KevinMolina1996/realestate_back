namespace RealEstate.Application.Interfaces;

public interface IImageService
{
    Task<string> UploadAsync(string base64Image, string fileName, string hostBase);
}