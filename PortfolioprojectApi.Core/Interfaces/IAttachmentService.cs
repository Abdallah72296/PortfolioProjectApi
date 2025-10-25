using Microsoft.AspNetCore.Http;
using PortfolioProject.Data.Entities;

namespace PortfolioprojectApi.Core.Abstract
{
    public interface IAttachmentService
    {
        Task<Attachments> UploadFileAsync(IFormFile file, string folderName, CancellationToken cancellationToken);
        Task DeleteFileAsync(string filePath);
    }
}
