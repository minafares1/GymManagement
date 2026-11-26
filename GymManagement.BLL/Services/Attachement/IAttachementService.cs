using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.BLL.Services.Attachement
{
    public interface IAttachementService
    {
        Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);

        bool Delete(string fileName, string folderName);
        (Stream stream, string contentType)? GetFile(string fileName, string folderName);

    }
}
