using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.BLL.Services.Attachement
{
    public class AttachementService : IAttachementService
    {
        private readonly long _maxFileSize = (5 * 1024 * 1024);
        private readonly ILogger _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly string[] _allowedExtensions = { ".png", ".jpeg", ".jpg" };
        public AttachementService(ILogger<AttachementService> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) return false;
            var filePath = Path.Combine(_environment.ContentRootPath, folderName, fileName);
            try
            {
                if (!File.Exists(filePath)) return false;
                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed To Delete File {fileName}");
                throw;
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) return null;
            var filePath = Path.Combine(_environment.ContentRootPath, folderName, fileName);
            if (!File.Exists(filePath)) return null;

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var extension = Path.GetExtension(fileName);
            var contentType = extension switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };

            return (stream, contentType);
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream == null || !fileStream.CanRead) return null;

            if (fileStream.Length == 0) return null;

            if (fileStream.Length > _maxFileSize)
            {
                _logger.LogError($"File Rejected  : File Too Large {fileStream.Length} Bytes");
                return null;
            }

            var extension = Path.GetExtension(fileName);
            if(string.IsNullOrWhiteSpace(extension) || !_allowedExtensions.Contains(extension))
            {
                _logger.LogError($"File Rejected  : extension -{extension}- is invalid ");
                return null;
            }

            var uploadsFolder = Path.Combine(_environment.ContentRootPath, folderName);
            Directory.CreateDirectory(uploadsFolder);


            var storedFileName = $"{Guid.NewGuid()}{fileName}";
            var filePath = Path.Combine(uploadsFolder, storedFileName);

            try
            {
                using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);

                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed To Upload File {fileName}");
                throw;
            }

        }
    }
}
