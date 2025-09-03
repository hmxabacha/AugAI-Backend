using AugAI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using AugAI.Models;
using Microsoft.Identity.Client;
using Microsoft.AspNetCore.StaticFiles;


[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    private readonly AugAIDbContext _context;

    public FilesController(IWebHostEnvironment env, AugAIDbContext context)
    {
        _env = env;
        _context = context;
    }

    [HttpPost("upload/{userId}")]
    public async Task<IActionResult> UploadFile(int userId, IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        var existingFile = await _context.Files
            .FirstOrDefaultAsync(f => f.UserId == userId && f.FileName == file.FileName);

        if (existingFile != null)
        {
            return Conflict(new { message = "This file already exists for the user." });
        }

        // Upload folder path
        var uploadsFolder = Path.Combine(_env.ContentRootPath, "Uploads");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        // File path on disk
        var filePath = Path.Combine(uploadsFolder, file.FileName);

        // Save file to disk
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // ✅ Generate public URL
        var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/{file.FileName}";

        // Save metadata in DB
        var storedFile = new FileEntity
        {
            UserId = userId,
            FileName = file.FileName,
            FileUrl = fileUrl,       // ✅ Store URL, not disk path
            FileType = file.ContentType,
            UploadedAt = DateTime.Now
        };

        _context.Files.Add(storedFile);
        await _context.SaveChangesAsync();

        return Ok(new { message = "File uploaded", file = storedFile });
    }


    [HttpGet("{userId}")]
    public async Task<IActionResult> GetFiles(int userId)
    {
        var files = await _context.Files
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.UploadedAt)
            .ToListAsync();

        return Ok(files);
    }

    [HttpGet("download/{id}")]
    public async Task<IActionResult> DownloadFile(int id)
    {
        var fileRecord = await _context.Files.FindAsync(id);
        if (fileRecord == null)
            return NotFound(new { message = "File not found" });

        var filePath = Path.Combine(_env.ContentRootPath, "uploads", fileRecord.FileName);

        if (!System.IO.File.Exists(filePath))
            return NotFound(new { message = "File missing on server" });

        var contentType = GetContentType(fileRecord.FileName);
        var bytes = await System.IO.File.ReadAllBytesAsync(filePath);

        return File(bytes, contentType);
    }

    private string GetContentType(string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return ext switch
        {
            ".pdf" => "application/pdf",
            ".txt" => "text/plain",
            ".csv" => "text/csv",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".xls" => "application/vnd.ms-excel",
            _ => "application/octet-stream"
        };
    }

}
