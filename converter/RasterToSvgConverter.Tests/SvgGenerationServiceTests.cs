using Xunit;
using RasterToSvgConverter.Services;

namespace RasterToSvgConverter.Tests;

public class SvgGenerationServiceTests
{
    private readonly ISvgGenerationService _svgGenerationService = new SvgGenerationService();

    [Fact]
    public void GenerateSvg_WithValidPaths_GeneratesValidSvgString()
    {
        // Arrange
        var paths = new List<VectorPath>
        {
            new VectorPath
            {
                Points = new List<(int, int)> { (0, 0), (100, 0), (100, 100), (0, 100) },
                FillColor = "#FF0000",
                IsClosed = true
            }
        };
        var dominantColors = new List<string> { "#FF0000", "#00FF00" };

        // Act
        var svg = _svgGenerationService.GenerateSvg(paths, 200, 200, dominantColors);

        // Assert
        Assert.NotEmpty(svg);
        Assert.Contains("<?xml", svg);
        Assert.Contains("<svg", svg);
        Assert.Contains("viewBox=\"0 0 200 200\"", svg);
        Assert.Contains("<path", svg);
        Assert.Contains("M 0 0", svg);
        Assert.Contains("</svg>", svg);
    }

    [Fact]
    public void GenerateSvg_WithEmptyPaths_GeneratesValidSvg()
    {
        // Arrange
        var paths = new List<VectorPath>();
        var dominantColors = new List<string> { "#000000" };

        // Act
        var svg = _svgGenerationService.GenerateSvg(paths, 100, 100, dominantColors);

        // Assert
        Assert.NotEmpty(svg);
        Assert.Contains("<svg", svg);
        Assert.Contains("</svg>", svg);
    }

    [Fact]
    public void GenerateSvg_IncludesColorPalette()
    {
        // Arrange
        var paths = new List<VectorPath>();
        var dominantColors = new List<string> { "#FF0000", "#00FF00", "#0000FF" };

        // Act
        var svg = _svgGenerationService.GenerateSvg(paths, 100, 100, dominantColors);

        // Assert
        Assert.Contains("Color Palette", svg);
        Assert.Contains("#FF0000", svg);
        Assert.Contains("#00FF00", svg);
        Assert.Contains("#0000FF", svg);
    }

    [Fact]
    public void GenerateSvg_ContainsGroupedPaths()
    {
        // Arrange
        var paths = new List<VectorPath>
        {
            new VectorPath { Points = new List<(int, int)> { (0, 0), (10, 10) }, IsClosed = false },
            new VectorPath { Points = new List<(int, int)> { (20, 20), (30, 30) }, IsClosed = false }
        };

        // Act
        var svg = _svgGenerationService.GenerateSvg(paths, 100, 100, new List<string>());

        // Assert
        Assert.Contains("path-group-0", svg);
        Assert.Contains("path-group-1", svg);
    }
}
