namespace BookService.Interfaces
{
    public interface IImageService
    {
        Task<string> UploadImageAsync(IFormFile image);

        void DeleteImage(string? imageUrl);
    }
}
