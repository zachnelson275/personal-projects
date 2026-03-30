using Xunit;
using RasterToSvgConverter.Services;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace RasterToSvgConverter.Tests;

public class ValidationServiceTests
{
    private readonly IValidationService _validationService = new ValidationService();

    [Fact]
    public async Task ValidateImageAsync_WithValidPNG_ReturnsValid()
    {
        // Arrange
        var image = new Image<Rgba32>(100, 100);
        var stream = new MemoryStream();
        await image.SaveAsPngAsync(stream);
        stream.Seek(0, SeekOrigin.Begin);

        // Act
        var result = await _validationService.ValidateImageAsync(stream, "test.png");

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public async Task ValidateImageAsync_WithUnsupportedFormat_ReturnsInvalid()
    {
        // Arrange
        var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("fake image data"));

        // Act
        var result = await _validationService.ValidateImageAsync(stream, "test.bmp");

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("not supported", result.ErrorMessage);
    }

    [Fact]
    public async Task ValidateImageAsync_WithSmallImage_ReturnsWarning()
    {
        // Arrange
        var image = new Image<Rgba32>(50, 50);
        var stream = new MemoryStream();
        await image.SaveAsPngAsync(stream);
        stream.Seek(0, SeekOrigin.Begin);

        // Act
        var result = await _validationService.ValidateImageAsync(stream, "test_small.png");

        // Assert
        Assert.True(result.IsValid);
        Assert.NotEmpty(result.Warnings);
        Assert.Contains("Too Small", result.Warnings[0].Title);
    }

    [Fact]
    public async Task ValidateImageAsync_WithLargeImage_ReturnsWarning()
    {
        // Arrange
        var image = new Image<Rgba32>(10000, 10000);
        var stream = new MemoryStream();
        await image.SaveAsPngAsync(stream);
        stream.Seek(0, SeekOrigin.Begin);

        // Act
        var result = await _validationService.ValidateImageAsync(stream, "test_large.png");

        // Assert
        Assert.True(result.IsValid);
        Assert.NotEmpty(result.Warnings);
        Assert.Contains("Too Large", result.Warnings[0].Title);
    }

    [Fact]
    public async Task ValidateImageAsync_WithPDF_ReturnsWarning()
    {
        // Arrange
        var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("fake pdf"));

        // Act
        var result = await _validationService.ValidateImageAsync(stream, "test.pdf");

        // Assert
        Assert.True(result.IsValid);
        Assert.NotEmpty(result.Warnings);
    }
}
