using System.Text;

namespace RasterToSvgConverter.Services;

/// <summary>
/// Service for generating SVG documents from vectorized paths.
/// </summary>
public interface ISvgGenerationService
{
    /// <summary>
    /// Generates an SVG document from vectorized paths.
    /// </summary>
    string GenerateSvg(List<VectorPath> paths, int viewBoxWidth, int viewBoxHeight, List<string> dominantColors);
}

/// <summary>
/// Implementation of SVG generation service.
/// </summary>
public class SvgGenerationService : ISvgGenerationService
{
    public string GenerateSvg(List<VectorPath> paths, int viewBoxWidth, int viewBoxHeight, List<string> dominantColors)
    {
        var svg = new StringBuilder();

        // SVG header with viewBox
        svg.AppendLine($@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""no""?>");
        svg.AppendLine($@"<svg xmlns=""http://www.w3.org/2000/svg""");
        svg.AppendLine($@"     xmlns:xlink=""http://www.w3.org/1999/xlink""");
        svg.AppendLine($@"     viewBox=""0 0 {viewBoxWidth} {viewBoxHeight}""");
        svg.AppendLine($@"     width=""{viewBoxWidth}""");
        svg.AppendLine($@"     height=""{viewBoxHeight}""");
        svg.AppendLine($@"     version=""1.1"">");
        
        svg.AppendLine();
        
        // Add comment with color palette for designer reference
        svg.AppendLine("  <!-- Color Palette (for designer reference) -->");
        svg.AppendLine(@"  <defs>");
        svg.AppendLine(@"    <style type=""text/css"">");
        svg.AppendLine(@"      /* Dominant colors identified in original image for reference: */");
        foreach (var color in dominantColors.Take(16))
        {
            svg.AppendLine($@"      /* {color} */");
        }
        svg.AppendLine(@"    </style>");
        svg.AppendLine(@"  </defs>");
        
        svg.AppendLine();
        svg.AppendLine(@"  <!-- Vectorized paths -->");
        svg.AppendLine(@"  <g id=""paths"">");

        // Add paths, grouped logically
        for (int i = 0; i < paths.Count; i++)
        {
            var path = paths[i];
            var pathData = BuildPathData(path);
            
            if (!string.IsNullOrEmpty(pathData))
            {
                var fillColor = path.FillColor ?? dominantColors.FirstOrDefault() ?? "#000000";
                var groupId = $"path-group-{i}";
                
                svg.AppendLine($@"    <g id=""{groupId}"">");
                svg.AppendLine($@"      <path d=""{pathData}""");
                svg.AppendLine($@"            fill=""{fillColor}""");
                svg.AppendLine($@"            stroke=""none""");
                svg.AppendLine($@"            fill-rule=""evenodd""/>");
                svg.AppendLine($@"    </g>");
            }
        }

        svg.AppendLine(@"  </g>");
        svg.AppendLine();
        svg.AppendLine("</svg>");

        return svg.ToString();
    }

    /// <summary>
    /// Builds SVG path data (d attribute) from a vector path.
    /// Uses the simplified path with move and line commands.
    /// </summary>
    private string BuildPathData(VectorPath path)
    {
        if (path.Points.Count < 2)
            return string.Empty;

        var pathData = new StringBuilder();

        // Move to first point
        pathData.Append($"M {path.Points[0].X} {path.Points[0].Y}");

        // Line to each subsequent point
        for (int i = 1; i < path.Points.Count; i++)
        {
            pathData.Append($" L {path.Points[i].X} {path.Points[i].Y}");
        }

        // Close path if it's a closed shape
        if (path.IsClosed && path.Points.Count > 2)
        {
            pathData.Append(" Z");
        }

        // Optimize: remove adjacent duplicate commands
        var optimized = OptimizePathData(pathData.ToString());
        return optimized;
    }

    /// <summary>
    /// Optimizes path data by removing unnecessary intermediate points
    /// that are collinear with their neighbors.
    /// </summary>
    private string OptimizePathData(string pathData)
    {
        // For now, return as-is. Could implement further optimization here.
        // Example: detect straight line segments and use relative commands for compression.
        return pathData;
    }
}
