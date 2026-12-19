using WebApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class FilesController() : ControllerBase
{
    [HttpGet("GetListOfImageFiles")]
    public async Task<ActionResult<List<Files>>> GetListOfImageFiles()
    {
        try
        {
            string webFolder = Globals.ImageFilesPath();
            var files = Directory.EnumerateFiles(webFolder)
                .Where(file => _allowedExtensions.Contains(Path.GetExtension(file)))
                .Select(file => new Files { Name = Path.GetFileName(file) })
                .ToList();

            files.RemoveAll(f => f.Name.Equals("empty.png", StringComparison.OrdinalIgnoreCase));
            files.RemoveAll(f => f.Name.Equals("basket.png", StringComparison.OrdinalIgnoreCase));
            files.RemoveAll(f => f.Name.Equals("lions_logo.png", StringComparison.OrdinalIgnoreCase));
            files.RemoveAll(f => f.Name.Equals("have_grp.png", StringComparison.OrdinalIgnoreCase));
            files.RemoveAll(f => f.Name.Equals("grillsennep_grp.png", StringComparison.OrdinalIgnoreCase));
            files.RemoveAll(f => f.Name.Equals("julesennep_grp.png", StringComparison.OrdinalIgnoreCase));

            return Ok(files);
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under GetListOfFiles: {ex}");
            return NotFound("Fejlede under GetListOfFiles");
        }
    }

    [HttpDelete("DeleteImageFile")]
    public async Task<ActionResult<bool>> DeleteImageFile(string filnavn)
    {
        try
        {
            string webFolder = Globals.ImageFilesPath();
            string safeFileName = Path.GetFileName(filnavn);
            string extension = Path.GetExtension(safeFileName);
            if (!_allowedExtensions.Contains(extension))
            {
                return await Task.FromResult(BadRequest(false));
            }

            string fullPath = Path.Combine(webFolder, safeFileName);
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            return await Task.FromResult(Ok(true));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under DeleteImageFile: {ex}");
            return NotFound("Fejlede under DeleteImageFile");
        }
    }

    [HttpPost("UploadImage")]
    [RequestSizeLimit(10_485_760)]
    public async Task<ActionResult> UploadImage(IFormFile? fil)
    {
        try
        {
            if (fil == null || fil.Length == 0)
            {
                return BadRequest("Ingen fil valgt.");
            }

            string webFolder = Globals.ImageFilesPath();

            string safeFileName = Path.GetFileName(fil.FileName);
            string extension = Path.GetExtension(safeFileName);
            if (!_allowedExtensions.Contains(extension))
            {
                return BadRequest("Filtypen er ikke tilladt.");
            }

            Directory.CreateDirectory(webFolder);
            string fullPath = Path.Combine(webFolder, safeFileName);
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await fil.CopyToAsync(stream);
            }

            return Ok(new { fileName = safeFileName });
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under UploadImage: {ex}");
            return NotFound("Fejlede under UploadImage");
        }
    }

    private HashSet<string> _allowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp", ".svg"
    };
}
