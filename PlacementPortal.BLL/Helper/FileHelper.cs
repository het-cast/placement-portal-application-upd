using Microsoft.AspNetCore.Http;

namespace PlacementPortal.BLL.Helper;

public class FileHelper
{
    public static async Task<(string, string)> SaveResumeAsync(IFormFile file)
    {
        string resumeFolder = Path.Combine("wwwroot", "resumes");

        if (!Directory.Exists(resumeFolder))
            Directory.CreateDirectory(resumeFolder);

        var allowedExtensions = new[] { ".pdf" };

        var extension = Path.GetExtension(file.FileName).ToLower();

        if (!allowedExtensions.Contains(extension))
            throw new Exception("Only PDF files are allowed.");

        var originalFileName = Path.GetFileNameWithoutExtension(file.FileName);
        var fileExtension = Path.GetExtension(file.FileName);

        var safeName = string.Concat(originalFileName
                            .Where(c => !Path.GetInvalidFileNameChars().Contains(c)));

        var uniqueFileName = $"{safeName}_{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(resumeFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        string relativePath = Path.Combine("resumes", uniqueFileName).Replace("\\", "/");

        return (relativePath, originalFileName);
    }
}
