namespace ProductApi.Application.Interfaces;

public interface IBlobStorageService
{
    Task<string> UploadImageAsync(Stream fileStream, string fileName, string contentType);
    Task<(Stream Content, string ContentType)?> DownloadImageAsync(string fileName);
    Task DeleteImageAsync(string fileName);
}
