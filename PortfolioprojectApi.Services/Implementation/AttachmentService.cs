using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using PortfolioProject.Data.Entities;
using PortfolioprojectApi.Core.Abstract;


namespace PortfolioprojectApi.Services.Implementation
{
    public class AttachmentService : IAttachmentService
    {
        private readonly string _storagePath;

        public AttachmentService(IConfiguration config)
        {
            _storagePath = Path.Combine(Directory.GetCurrentDirectory(), "FileStorage");

            if (!Directory.Exists(_storagePath))
                Directory.CreateDirectory(_storagePath);
        }

        public async Task<Attachments> UploadFileAsync(IFormFile file, string folderName, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("الملف غير صالح");

            var folderPath = Path.Combine(_storagePath, folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(folderPath, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            return new Attachments
            {
                FileName = uniqueFileName,
                OriginalFileName = file.FileName,
                FilePath = filePath,
                ContentType = file.ContentType,
                Size = file.Length,
                UploadedAt = DateTime.UtcNow
            };
        }

        public async Task DeleteFileAsync(string filePath)
        {
            if (File.Exists(filePath))
            {
                await Task.Run(() => File.Delete(filePath));
            }
        }
    }
}
