using Microsoft.AspNetCore.Http;

namespace PlacementPortal.BLL.Helper;

public class FileHelper
{

    private static readonly string _resumePath = Path.Combine("wwwroot", "uploads", "resumes");

    // public static async Task<string> SaveResumeAsync(IFormFile file)
    // {
    //     if (file == null || file.Length == 0)
    //         throw new Exception("Invalid file");

    //     var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
    //     var extension = Path.GetExtension(file.FileName).ToLower();

    //     if (!allowedExtensions.Contains(extension))
    //         throw new Exception("Only PDF, DOC, and DOCX files are allowed");

    //     var resumePath = Path.Combine(Directory.GetCurrentDirectory(), _resumePath);

    //     if (!Directory.Exists(resumePath))
    //     {
    //         Directory.CreateDirectory(resumePath);
    //     }

    //     var fileName = Guid.NewGuid().ToString() + extension;
    //     var fullPath = Path.Combine(resumePath, fileName);

    //     using (var stream = new FileStream(fullPath, FileMode.Create))
    //     {
    //         await file.CopyToAsync(stream);
    //     }

    //     // Return relative path (for DB storage or downloading later)
    //     return Path.Combine("uploads", "resumes", fileName);
    // }

    public static async Task<(string, string)> SaveResumeAsync(IFormFile file)
    {
        var resumeFolder = Path.Combine("wwwroot", "resumes");

        if (!Directory.Exists(resumeFolder))
            Directory.CreateDirectory(resumeFolder);
        
        var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };

        var extension = Path.GetExtension(file.FileName).ToLower();

        if (!allowedExtensions.Contains(extension))
            throw new Exception("Only PDF, DOC, and DOCX files are allowed");

        // Extract file name without extension
        var originalFileName = Path.GetFileNameWithoutExtension(file.FileName);
        var fileExtension = Path.GetExtension(file.FileName);

        // Sanitize file name (remove invalid chars)
        var safeName = string.Concat(originalFileName
                            .Where(c => !Path.GetInvalidFileNameChars().Contains(c)));

        // Create new file name
        var uniqueFileName = $"{safeName}_{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(resumeFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        string fileName = Path.Combine("resumes", uniqueFileName);

        

        return (fileName, originalFileName); // relative path to store in DB
    }

}
