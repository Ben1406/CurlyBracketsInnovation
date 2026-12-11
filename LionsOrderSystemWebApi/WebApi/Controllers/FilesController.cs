using WebApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class FilesController(IWebHostEnvironment env) : ControllerBase
{
    [HttpGet("GetListOfFiles")]
    public async Task<ActionResult<List<Files>>> GetListOfFiles()
    {
        try
        {
            string webFolder = Path.Combine(env.ContentRootPath, "website/images");
            webFolder = webFolder.Replace(@"api\", "");

            #if DEBUG
                webFolder = @"C:\git\CurlyBracketsInnovation\LionsOrderSystem\website\images";
            #endif

            Log.Write("WebFolder: " + webFolder);

            var fileNames = Directory.GetFiles(webFolder).Select(Path.GetFileName).ToList();

            var files = new List<Files>();
            foreach (var file in fileNames)
            {
                if (!string.IsNullOrEmpty(file))
                {
                    files.Add(new Files() { Name = file });
                }
            }

            return Ok(files);
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetListOfFiles: {ex}");
            return NotFound("Fejlede under GetListOfFiles");
        }
    }

    //[HttpPost("UploadImage")]
    //[RequestSizeLimit(10_485_760)]
    //public async Task<ActionResult> UploadImage(IFormFile? file)
    //{
    //    try
    //    {
    //        if (file is null || file.Length == 0)
    //        {
    //            return BadRequest(new { message = "No file uploaded." });
    //        }

    //        if (!AllowedMimeTypes.Contains(file.ContentType))
    //        {
    //            return BadRequest(new { message = "Invalid image format." });
    //        }

    //        var webRoot = env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
    //        var uploadPath = Path.Combine(webRoot, "website/images");

    //        var safeFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
    //        var fullPath = Path.Combine(uploadPath, safeFileName);

    //        await using var stream = new FileStream(fullPath, FileMode.Create);
    //        await file.CopyToAsync(stream);

    //        return Ok(new { fileName = safeFileName });
    //    }
    //    catch (Exception ex)
    //    {
    //        Log.Write($"Fejlede under UploadImage: {ex}");
    //        return NotFound("Fejlede under UploadImage");
    //    }
    //}

    //private static readonly string[] AllowedMimeTypes =
    //[
    //    "image/jpeg",
    //    "image/png",
    //    "image/webp"
    //];
}
