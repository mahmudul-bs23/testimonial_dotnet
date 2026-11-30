namespace TestimonialApp.Services;

/// <summary>Validates and stores workspace logos under wwwroot/uploads with random file names.</summary>
public class LogoStorage(IWebHostEnvironment env)
{
    public const long MaxBytes = 1024 * 1024; // 1 MB

    private static readonly Dictionary<string, byte[][]> Signatures = new()
    {
        [".png"] = [[0x89, 0x50, 0x4E, 0x47]],
        [".jpg"] = [[0xFF, 0xD8, 0xFF]],
        [".jpeg"] = [[0xFF, 0xD8, 0xFF]],
        [".webp"] = [[0x52, 0x49, 0x46, 0x46]] // "RIFF"
    };

    private static readonly HashSet<string?> AllowedContentTypes = ["image/png", "image/jpeg", "image/webp"];

    /// <summary>Returns an error message, or null if the file is acceptable.</summary>
    public static string? Validate(IFormFile file)
    {
        if (file.Length == 0) return "The logo file is empty.";
        if (file.Length > MaxBytes) return "The logo must be 1 MB or smaller.";

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Signatures.TryGetValue(ext, out var sigs)) return "The logo must be a PNG, JPG or WebP image.";

        // Check the real file header, not just the extension / content type.
        if (!AllowedContentTypes.Contains(file.ContentType?.ToLowerInvariant()))
            return "The logo must be a PNG, JPG or WebP image.";

        var header = new byte[12];
        using var stream = file.OpenReadStream();
        var read = stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);
        if (!sigs.Any(sig => read >= sig.Length && header.AsSpan(0, sig.Length).SequenceEqual(sig)))
            return "The logo file does not look like a valid image.";
        // WebP = "RIFF" + size + "WEBP" (otherwise it could be any RIFF file, e.g. WAV/AVI)
        if (ext == ".webp" && (read < 12 || !header.AsSpan(8, 4).SequenceEqual("WEBP"u8)))
            return "The logo file does not look like a valid image.";

        return null;
    }

    public async Task<string> SaveAsync(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var dir = Path.Combine(env.WebRootPath, "uploads");
        Directory.CreateDirectory(dir);
        var fileName = $"{Guid.NewGuid():N}{ext}";
        await using var output = File.Create(Path.Combine(dir, fileName));
        await file.CopyToAsync(output);
        return $"/uploads/{fileName}";
    }

    public void Delete(string? logoPath)
    {
        if (string.IsNullOrEmpty(logoPath) || !logoPath.StartsWith("/uploads/")) return;
        var full = Path.Combine(env.WebRootPath, "uploads", Path.GetFileName(logoPath));
        if (File.Exists(full)) File.Delete(full);
    }
}
