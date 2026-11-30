using Microsoft.AspNetCore.Http;
using TestimonialApp.Services;

namespace TestimonialApp.Tests;

public class LogoValidationTests
{
    private static IFormFile File(string name, string contentType, byte[] bytes) =>
        new FormFile(new MemoryStream(bytes), 0, bytes.Length, "Logo", name)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };

    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0];
    private static readonly byte[] Webp = [.. "RIFF"u8, 0, 0, 0, 0, .. "WEBP"u8];
    private static readonly byte[] Wav = [.. "RIFF"u8, 0, 0, 0, 0, .. "WAVE"u8];

    [Fact] public void Valid_png_is_accepted() => Assert.Null(LogoStorage.Validate(File("logo.png", "image/png", Png)));
    [Fact] public void Valid_webp_is_accepted() => Assert.Null(LogoStorage.Validate(File("logo.webp", "image/webp", Webp)));
    [Fact] public void Wav_renamed_to_webp_is_rejected() => Assert.NotNull(LogoStorage.Validate(File("logo.webp", "image/webp", Wav)));
    [Fact] public void Svg_is_rejected() => Assert.NotNull(LogoStorage.Validate(File("logo.svg", "image/svg+xml", "<svg/>"u8.ToArray())));
    [Fact] public void Wrong_content_type_is_rejected() => Assert.NotNull(LogoStorage.Validate(File("logo.png", "text/html", Png)));
    [Fact] public void Png_extension_with_html_content_is_rejected() =>
        Assert.NotNull(LogoStorage.Validate(File("logo.png", "image/png", "<html><script>"u8.ToArray())));

    [Fact]
    public void Over_one_megabyte_is_rejected()
    {
        var big = new byte[LogoStorage.MaxBytes + 1];
        Png.CopyTo(big, 0);
        Assert.NotNull(LogoStorage.Validate(File("logo.png", "image/png", big)));
    }
}
