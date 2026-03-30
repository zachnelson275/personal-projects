using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace RasterToSvgConverter.Services;

/// <summary>
/// Represents a processed image ready for vectorization.
/// </summary>
public class ProcessedImage
{
    public int Width { get; set; }
    public int Height { get; set; }
    public byte[] ImageData { get; set; } = [];
    public List<string> DominantColors { get; set; } = new();
    public string Format { get; set; } = "PNG";
}

/// <summary>
/// Service for image processing and preprocessing.
/// </summary>
public interface IImageProcessingService
{
    /// <summary>
    /// Processes an image stream and prepares it for vectorization.
    /// </summary>
    Task<ProcessedImage> ProcessImageAsync(Stream imageStream, string fileName);
}

/// <summary>
/// Implementation of image processing service.
/// </summary>
public class ImageProcessingService : IImageProcessingService
{
    /// <summary>
    /// Processes an image and prepares it for vectorization by:
    /// - Loading the image
    /// - Extracting dominant colors
    /// - Normalizing format to PNG
    /// </summary>
    public async Task<ProcessedImage> ProcessImageAsync(Stream imageStream, string fileName)
    {
        imageStream.Seek(0, SeekOrigin.Begin);

        // Load image
        using var image = await Image.LoadAsync(imageStream);
        
        var processed = new ProcessedImage
        {
            Width = image.Width,
            Height = image.Height,
            Format = "PNG"
        };

        // Extract dominant colors for reference
        processed.DominantColors = ExtractDominantColors(image);

        // Normalize to PNG format for consistency
        using var outputStream = new MemoryStream();
        await image.SaveAsPngAsync(outputStream);
        processed.ImageData = outputStream.ToArray();

        return processed;
    }

    /// <summary>
    /// Extracts the dominant colors from an image for designer reference.
    /// Uses a simple color quantization approach to identify key colors.
    /// </summary>
    private List<string> ExtractDominantColors(Image image)
    {
        var colorFrequency = new Dictionary<uint, int>();
        
        // Sample pixels from image to identify dominant colors
        var sampleWidth = Math.Min(image.Width, 200);
        var sampleHeight = Math.Min(image.Height, 200);
        var stepX = Math.Max(1, image.Width / sampleWidth);
        var stepY = Math.Max(1, image.Height / sampleHeight);

        image.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < image.Height; y += stepY)
            {
                var row = accessor.GetRowSpan(y);
                for (int x = 0; x < row.Length; x += stepX)
                {
                    var pixel = row[x];
                    var rgba = new Rgba32(pixel.R, pixel.G, pixel.B, pixel.A);
                    var colorValue = rgba.PackedValue;

                    if (colorFrequency.ContainsKey(colorValue))
                        colorFrequency[colorValue]++;
                    else
                        colorFrequency[colorValue] = 1;
                }
            }
        });

        // Get top 16 colors by frequency
        var topColors = colorFrequency
            .OrderByDescending(kvp => kvp.Value)
            .Take(16)
            .Select(kvp =>
            {
                var rgba = new Rgba32(kvp.Key);
                return $"#{rgba.R:X2}{rgba.G:X2}{rgba.B:X2}";
            })
            .ToList();

        return topColors.Count > 0 ? topColors : new List<string> { "#000000" };
    }
}
