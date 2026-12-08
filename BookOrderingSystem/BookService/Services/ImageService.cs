using BookService.Interfaces;

namespace BookService.Services
{
    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 5 * 1024 * 1024;

        private readonly string[] _allowedExtensions =
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        public ImageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> UploadImageAsync(IFormFile image)
        {
            if (image == null || image.Length == 0)
                throw new ArgumentException("Please select an image.");

            if (image.Length > MaxFileSize)
                throw new ArgumentException("Image size cannot exceed 5 MB.");

            string extension = Path.GetExtension(image.FileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(extension))
                throw new ArgumentException(
                    "Only JPG, JPEG, PNG and WEBP images are allowed.");

            // Check the actual file signature, not just its extension.
            byte[] header = new byte[12];

            using (var stream = image.OpenReadStream())
            {
                int bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length));

                if (!IsValidImage(header, bytesRead, extension))
                    throw new ArgumentException("The uploaded file is not a valid image.");
            }

            string webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            string folderPath = Path.Combine(
                webRoot, "images", "books");

            Directory.CreateDirectory(folderPath);

            string fileName = $"{Guid.NewGuid()}{extension}";

            string fullPath = Path.Combine(folderPath, fileName);

            using (var fileStream = new FileStream(fullPath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }

            return $"/images/books/{fileName}";
        }

        public void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            string fileName = Path.GetFileName(imageUrl);

            if (string.IsNullOrWhiteSpace(fileName))
                return;

            string webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            string folderPath = Path.GetFullPath(
                Path.Combine(webRoot, "images", "books"));

            string fullPath = Path.GetFullPath(
                Path.Combine(folderPath, fileName));

            if (!fullPath.StartsWith(
                    folderPath + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        private static bool IsValidImage(
            byte[] header, int length, string extension)
        {
            if (extension == ".jpg" || extension == ".jpeg")
            {
                return length >= 3 &&
                       header[0] == 0xFF &&
                       header[1] == 0xD8 &&
                       header[2] == 0xFF;
            }

            if (extension == ".png")
            {
                return length >= 8 &&
                       header[0] == 0x89 &&
                       header[1] == 0x50 &&
                       header[2] == 0x4E &&
                       header[3] == 0x47 &&
                       header[4] == 0x0D &&
                       header[5] == 0x0A &&
                       header[6] == 0x1A &&
                       header[7] == 0x0A;
            }

            if (extension == ".webp")
            {
                return length >= 12 &&
                       header[0] == (byte)'R' &&
                       header[1] == (byte)'I' &&
                       header[2] == (byte)'F' &&
                       header[3] == (byte)'F' &&
                       header[8] == (byte)'W' &&
                       header[9] == (byte)'E' &&
                       header[10] == (byte)'B' &&
                       header[11] == (byte)'P';
            }

            return false;
        }
    }
}