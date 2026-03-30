using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace RasterToSvgConverter.Services;

/// <summary>
/// Represents a vector path in the vectorized image.
/// </summary>
public class VectorPath
{
    public List<(int X, int Y)> Points { get; set; } = new();
    public string? FillColor { get; set; }
    public string? StrokeColor { get; set; }
    public float StrokeWidth { get; set; } = 1f;
    public bool IsClosed { get; set; }
}

/// <summary>
/// Service for vectorizing raster images using edge detection and contour tracing.
/// </summary>
public interface IVectorizationService
{
    /// <summary>
    /// Vectorizes a processed image to extract paths and shapes.
    /// </summary>
    Task<List<VectorPath>> VectorizeImageAsync(ProcessedImage image);
}

/// <summary>
/// Implementation of vectorization service using simplified edge detection and tracing.
/// </summary>
public class VectorizationService : IVectorizationService
{
    private const int EDGE_THRESHOLD = 128;
    private const int MIN_PATH_LENGTH = 3;

    public async Task<List<VectorPath>> VectorizeImageAsync(ProcessedImage image)
    {
        return await Task.Run(() =>
        {
            using var ms = new MemoryStream(image.ImageData);
            using var img = Image.Load(ms);
            
            // Convert to grayscale for edge detection
            img.Mutate(x => x.Grayscale());

            // Detect edges
            var edgeMap = DetectEdges(img);

            // Extract paths from edges
            var paths = ExtractPaths(edgeMap, img.Width, img.Height);

            // Simplify and optimize paths
            SimplifyPaths(paths);

            return paths;
        });
    }

    /// <summary>
    /// Detects edges in an image using Sobel edge detection.
    /// </summary>
    private bool[,] DetectEdges(Image image)
    {
        var width = image.Width;
        var height = image.Height;
        var edges = new bool[height, width];

        image.ProcessPixelRows(accessor =>
        {
            for (int y = 1; y < height - 1; y++)
            {
                var rowAbove = accessor.GetRowSpan(y - 1);
                var rowCurrent = accessor.GetRowSpan(y);
                var rowBelow = accessor.GetRowSpan(y + 1);

                for (int x = 1; x < width - 1; x++)
                {
                    // Sobel operators
                    int gx = -rowAbove[x - 1].R - 2 * rowCurrent[x - 1].R - rowBelow[x - 1].R
                           + rowAbove[x + 1].R + 2 * rowCurrent[x + 1].R + rowBelow[x + 1].R;

                    int gy = -rowAbove[x - 1].R - 2 * rowAbove[x].R - rowAbove[x + 1].R
                           + rowBelow[x - 1].R + 2 * rowBelow[x].R + rowBelow[x + 1].R;

                    int magnitude = (int)Math.Sqrt(gx * gx + gy * gy);
                    edges[y, x] = magnitude > EDGE_THRESHOLD;
                }
            }
        });

        return edges;
    }

    /// <summary>
    /// Extracts vector paths from edge map using contour tracing.
    /// </summary>
    private List<VectorPath> ExtractPaths(bool[,] edges, int width, int height)
    {
        var paths = new List<VectorPath>();
        var visited = new bool[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (edges[y, x] && !visited[y, x])
                {
                    var path = TraceContour(edges, visited, x, y, width, height);
                    if (path.Points.Count >= MIN_PATH_LENGTH)
                    {
                        paths.Add(path);
                    }
                }
            }
        }

        return paths;
    }

    /// <summary>
    /// Traces a single contour from a starting edge point.
    /// </summary>
    private VectorPath TraceContour(bool[,] edges, bool[,] visited, int startX, int startY, int width, int height)
    {
        var path = new VectorPath { IsClosed = true };
        var points = new List<(int X, int Y)>();

        int x = startX, y = startY;
        int prevX = startX, prevY = startY;
        int direction = 0; // 0=right, 1=down, 2=left, 3=up

        var maxIterations = width * height * 2;
        int iterations = 0;

        do
        {
            visited[y, x] = true;
            points.Add((x, y));

            // Find next edge pixel
            bool found = false;
            for (int dir = 0; dir < 8; dir++)
            {
                int nextDir = (direction + dir) % 8;
                var (nextX, nextY) = GetNextPixel(x, y, nextDir);

                if (nextX >= 0 && nextX < width && nextY >= 0 && nextY < height 
                    && edges[nextY, nextX] && !(nextX == prevX && nextY == prevY))
                {
                    prevX = x;
                    prevY = y;
                    x = nextX;
                    y = nextY;
                    direction = nextDir;
                    found = true;
                    break;
                }
            }

            if (!found) break;
            iterations++;
        } while ((x != startX || y != startY) && iterations < maxIterations);

        path.Points = points;
        return path;
    }

    /// <summary>
    /// Gets the next pixel in a given direction (8-connected).
    /// </summary>
    private (int X, int Y) GetNextPixel(int x, int y, int direction)
    {
        return direction switch
        {
            0 => (x + 1, y),     // Right
            1 => (x + 1, y + 1), // Down-right
            2 => (x, y + 1),     // Down
            3 => (x - 1, y + 1), // Down-left
            4 => (x - 1, y),     // Left
            5 => (x - 1, y - 1), // Up-left
            6 => (x, y - 1),     // Up
            7 => (x + 1, y - 1), // Up-right
            _ => (x, y)
        };
    }

    /// <summary>
    /// Simplifies paths by reducing point count while preserving shape.
    /// Uses Douglas-Peucker algorithm.
    /// </summary>
    private void SimplifyPaths(List<VectorPath> paths)
    {
        const float epsilon = 2.0f;

        foreach (var path in paths)
        {
            if (path.Points.Count > MIN_PATH_LENGTH)
            {
                path.Points = SimplifyPath(path.Points, epsilon).ToList();
            }
        }
    }

    /// <summary>
    /// Douglas-Peucker algorithm for path simplification.
    /// </summary>
    private List<(int X, int Y)> SimplifyPath(List<(int X, int Y)> points, float epsilon)
    {
        if (points.Count < 3)
            return points;

        float maxDist = 0;
        int maxIndex = 0;

        for (int i = 1; i < points.Count - 1; i++)
        {
            float dist = PointToLineDistance(points[i], points[0], points[points.Count - 1]);
            if (dist > maxDist)
            {
                maxDist = dist;
                maxIndex = i;
            }
        }

        if (maxDist > epsilon)
        {
            var left = SimplifyPath(points.Take(maxIndex + 1).ToList(), epsilon);
            var right = SimplifyPath(points.Skip(maxIndex).ToList(), epsilon);
            
            return left.Concat(right.Skip(1)).ToList();
        }

        return new List<(int X, int Y)> { points[0], points[points.Count - 1] };
    }

    /// <summary>
    /// Calculates perpendicular distance from a point to a line.
    /// </summary>
    private float PointToLineDistance((int X, int Y) point, (int X, int Y) lineStart, (int X, int Y) lineEnd)
    {
        float dx = lineEnd.X - lineStart.X;
        float dy = lineEnd.Y - lineStart.Y;
        float magnitudeSq = dx * dx + dy * dy;

        if (magnitudeSq == 0)
            return (float)Math.Sqrt(
                Math.Pow(point.X - lineStart.X, 2) + 
                Math.Pow(point.Y - lineStart.Y, 2));

        float u = ((point.X - lineStart.X) * dx + (point.Y - lineStart.Y) * dy) / magnitudeSq;
        u = Math.Max(0, Math.Min(1, u));

        float projX = lineStart.X + u * dx;
        float projY = lineStart.Y + u * dy;

        return (float)Math.Sqrt(
            Math.Pow(point.X - projX, 2) + 
            Math.Pow(point.Y - projY, 2));
    }
}
