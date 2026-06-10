using Microsoft.AspNetCore.Components.Forms;

namespace CoffeeShopApp.Services;

public class ImageUploadService(IWebHostEnvironment env)
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private const long MaxFileSize = 5 * 1024 * 1024;

    public async Task<string?> SaveProductImageAsync(IBrowserFile? file)
    {
        if (file is null) return null;

        var ext = Path.GetExtension(file.Name).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidOperationException("Допустимые форматы: JPG, PNG, WEBP, GIF");

        if (file.Size > MaxFileSize)
            throw new InvalidOperationException("Размер файла не должен превышать 5 МБ");

        var dir = Path.Combine(env.WebRootPath, "images", "products");
        Directory.CreateDirectory(dir);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var path = Path.Combine(dir, fileName);

        await using var stream = File.Create(path);
        await file.OpenReadStream(MaxFileSize).CopyToAsync(stream);

        return $"/images/products/{fileName}";
    }

    public void DeleteImage(string? imagePath)
    {
        if (string.IsNullOrEmpty(imagePath)) return;
        var relative = imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(env.WebRootPath, relative);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}
