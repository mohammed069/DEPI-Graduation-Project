using MissingPersons.BLL.Models;

namespace MissingPersons.MVC.Helpers;

public class ImageUploader
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    private readonly IWebHostEnvironment _env;

    public ImageUploader(IWebHostEnvironment env)
    {
        _env = env;
    }

    // بيحفظ الصور ويرجّع قايمة الروابط (مثلاً /images/reports/abc.jpg)
    public async Task<Result<List<string>>> SaveAsync(IEnumerable<IFormFile> files, string folder)
    {
        var list = files.Where(f => f != null && f.Length > 0).ToList();

        // 1) نتأكد من كل الصور الأول قبل ما نحفظ أي حاجة
        foreach (var file in list)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(ext))
                return Result<List<string>>.Failure("Images must be jpg, jpeg, png or webp.");

            if (file.Length > MaxFileSize)
                return Result<List<string>>.Failure("Each image must be 5 MB or smaller.");

            if (!await LooksLikeImageAsync(file))
                return Result<List<string>>.Failure($"'{file.FileName}' is not a valid image.");
        }

        // 2) نحفظهم
        var dir = Path.Combine(_env.WebRootPath, "images", folder);
        Directory.CreateDirectory(dir);

        var urls = new List<string>();
        try
        {
            foreach (var file in list)
            {
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                var name = $"{Guid.NewGuid()}{ext}";

                using var stream = new FileStream(Path.Combine(dir, name), FileMode.Create);
                await file.CopyToAsync(stream);

                urls.Add($"/images/{folder}/{name}");
            }
        }
        catch (IOException)
        {
            Delete(urls); // لو حصل خطأ نمسح اللي اتحفظ
            return Result<List<string>>.Failure("Could not save the images.");
        }

        return Result<List<string>>.Success(urls);
    }

    // بيمسح الصور (نستخدمه لو حفظ البلاغ فشل)
    public void Delete(IEnumerable<string> urls)
    {
        foreach (var url in urls)
        {
            var path = Path.Combine(_env.WebRootPath, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    // نتأكد إن الملف صورة فعلًا من أول بايتات فيه، مش من الامتداد بس
    private static async Task<bool> LooksLikeImageAsync(IFormFile file)
    {
        var header = new byte[12];
        using var stream = file.OpenReadStream();
        var read = await stream.ReadAsync(header, 0, header.Length);
        if (read < 12) return false;

        var isJpg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        var isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
        var isWebp = header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F'
                  && header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P';

        return isJpg ||  isPng || isWebp;
    }
}
