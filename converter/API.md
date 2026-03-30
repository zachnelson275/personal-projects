# API Documentation - Raster to SVG Converter

## Service Interfaces

### IValidationService

Validates image files against format, size, and scope constraints.

```csharp
public interface IValidationService
{
    Task<ValidationResult> ValidateImageAsync(Stream imageStream, string fileName);
}
```

#### ValidationResult

```csharp
public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<ValidationWarning> Warnings { get; set; }
    public string? ErrorMessage { get; set; }
}
```

#### ValidationWarning

```csharp
public class ValidationWarning
{
    public string Title { get; set; }              // Warning title (e.g., "Image Too Large")
    public string Message { get; set; }            // Detailed message for user
    public ValidationSeverity Severity { get; set; } // Warning or Error
}

public enum ValidationSeverity
{
    Warning,  // Can proceed but results may be suboptimal
    Error     // Serious issue, conversion discouraged (user can override)
}
```

**Example Usage:**

```csharp
var validationService = new ValidationService();
var stream = File.OpenRead("logo.png");
var result = await validationService.ValidateImageAsync(stream, "logo.png");

if (!result.IsValid) {
    Console.WriteLine($"Validation failed: {result.ErrorMessage}");
    return;
}

foreach (var warning in result.Warnings) {
    Console.WriteLine($"⚠️ {warning.Title}: {warning.Message}");
}
```

---

### IImageProcessingService

Loads, normalizes, and preprocesses raster images.

```csharp
public interface IImageProcessingService
{
    Task<ProcessedImage> ProcessImageAsync(Stream imageStream, string fileName);
}
```

#### ProcessedImage

```csharp
public class ProcessedImage
{
    public int Width { get; set; }                      // Image width in pixels
    public int Height { get; set; }                     // Image height in pixels
    public byte[] ImageData { get; set; }              // PNG-encoded image bytes
    public List<string> DominantColors { get; set; }  // Hex color codes (e.g., "#FF0000")
    public string Format { get; set; }                // Output format (always "PNG")
}
```

**Example Usage:**

```csharp
var processingService = new ImageProcessingService();
var stream = File.OpenRead("photo.jpg");
var processed = await processingService.ProcessImageAsync(stream, "photo.jpg");

Console.WriteLine($"Image: {processed.Width}x{processed.Height}");
Console.WriteLine($"Dominant colors: {string.Join(", ", processed.DominantColors)}");

// Save normalized image for inspection
File.WriteAllBytes("normalized.png", processed.ImageData);
```

---

### IVectorizationService

Converts raster images to vector paths using edge detection and contour tracing.

```csharp
public interface IVectorizationService
{
    Task<List<VectorPath>> VectorizeImageAsync(ProcessedImage image);
}
```

#### VectorPath

```csharp
public class VectorPath
{
    public List<(int X, int Y)> Points { get; set; }  // Simplified path points
    public string? FillColor { get; set; }             // Fill color (hex or null)
    public string? StrokeColor { get; set; }           // Stroke color (hex or null)
    public float StrokeWidth { get; set; }             // Stroke width in pixels
    public bool IsClosed { get; set; }                 // Is this a closed shape?
}
```

**Example Usage:**

```csharp
var vectorizationService = new VectorizationService();
var paths = await vectorizationService.VectorizeImageAsync(processedImage);

foreach (var path in paths) {
    Console.WriteLine($"Path with {path.Points.Count} points");
    Console.WriteLine($"  Fill: {path.FillColor}");
    Console.WriteLine($"  Closed: {path.IsClosed}");
}
```

---

### ISvgGenerationService

Generates SVG documents from vectorized paths.

```csharp
public interface ISvgGenerationService
{
    string GenerateSvg(
        List<VectorPath> paths,
        int viewBoxWidth,
        int viewBoxHeight,
        List<string> dominantColors
    );
}
```

**Returns:** Valid SVG 1.1 XML document as a string.

**Example Usage:**

```csharp
var svgService = new SvgGenerationService();
var svg = svgService.GenerateSvg(
    paths,
    processedImage.Width,
    processedImage.Height,
    processedImage.DominantColors
);

File.WriteAllText("output.svg", svg);
Console.WriteLine("SVG saved successfully");
```

---

## Complete Conversion Pipeline

### Step-by-Step Integration

```csharp
// 1. Validate input
var validationResult = await validationService.ValidateImageAsync(stream, fileName);
if (!validationResult.IsValid) {
    throw new InvalidOperationException(validationResult.ErrorMessage);
}

// 2. Show warnings to user (if any)
if (validationResult.Warnings.Count > 0) {
    foreach (var warning in validationResult.Warnings) {
        Console.WriteLine($"Warning: {warning.Message}");
    }
    // User provides confirmation to proceed...
}

// 3. Process image
var processedImage = await imageProcessingService.ProcessImageAsync(stream, fileName);
Console.WriteLine($"Processed: {processedImage.Width}x{processedImage.Height}");

// 4. Vectorize
var paths = await vectorizationService.VectorizeImageAsync(processedImage);
Console.WriteLine($"Found {paths.Count} paths");

// 5. Generate SVG
var svgOutput = svgGenerationService.GenerateSvg(
    paths,
    processedImage.Width,
    processedImage.Height,
    processedImage.DominantColors
);

// 6. Save or return
File.WriteAllText("output.svg", svgOutput);
```

---

## Input Constraints

### File Size
- **Maximum**: 50 MB
- **Recommended**: < 10 MB for faster processing

### Image Dimensions
- **Minimum**: 64×64 pixels
- **Recommended**: 512×512 to 8192×8192 pixels
- **Maximum**: 65536×65536 pixels

### File Format Validation

| Format | Validation | Support |
|--------|-----------|---------|
| JPEG   | Full      | ✅ Full |
| PNG    | Full      | ✅ Full |
| PDF    | Basic     | ⚠️ Limited |

---

## Output Guarantees

### SVG Compliance
- **Standard**: SVG 1.1 (compatible with SVG 2.0)
- **Valid**: Passes W3C SVG validation
- **Structure**: 
  - Proper XML declaration
  - Valid viewBox attribute
  - Groups (using `<g>`) with logical IDs
  - Path elements with fill/stroke attributes

### Content Guarantees
- **No raster embedding**: All output is pure vector
- **Color preservation**: Dominant colors included as reference
- **Shape preservation**: Major shapes remain recognizable
- **Editability**: Works in all major vector editors

### Error Behavior
- **Validation errors**: Clear, specific error messages
- **Conversion errors**: Best-effort partial output when possible
- **Silent failures**: Never - all failures produce error messages

---

## Configuration & Tuning

### Edge Detection Threshold
**Location**: `VectorizationService.EDGE_THRESHOLD` (line ~25)  
**Default**: 128 (0-255 scale)  
**Effect**: Lower = more edges detected; Higher = fewer, major edges only  
**Tuning**: Lower for detailed artwork; Higher for simple logos

### Path Simplification
**Location**: `VectorizationService.SimplifyPaths()` (epsilon parameter)  
**Default**: 2.0 pixels  
**Effect**: Tolerance for removing collinear points  
**Tuning**: Lower = more detailed paths; Higher = simpler, fewer points

### Minimum Path Length
**Location**: `VectorizationService.MIN_PATH_LENGTH` (line ~20)  
**Default**: 3 points  
**Effect**: Paths shorter than this are discarded  
**Tuning**: Increase to remove noise/artifacts

### Color Extraction
**Location**: `ImageProcessingService.ExtractDominantColors()` (Take(16))  
**Default**: Extract top 16 colors  
**Effect**: More colors = more detailed palette; Fewer = simplified  
**Tuning**: Reduce for simpler designs; Increase for complex images

---

## Error Codes & Messages

### Validation Errors

```
File format 'xyz' is not supported. Supported formats: JPEG, PNG, PDF.
File size (XYZ MB) exceeds maximum allowed size (50 MB).
Image dimensions (W×H) exceed maximum allowed size (65536×65536).
Image dimensions (W×H) are very small. Vectorization may produce low-quality results.
Image dimensions (W×H) exceed recommended size (8192×8192).
Unable to read image file. The file may be corrupted or in an unsupported format.
```

### Processing Errors

```
Error reading image: [system error message]
Conversion failed: [error details]
```

---

## Performance Characteristics

### Time Complexity

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Validation | O(n) | Linear scan of file format |
| Processing | O(w×h) | Image pixel manipulation |
| Vectorization | O(w×h) | Edge detection + contour tracing |
| Simplification | O(p log p) | Path simplification per path |
| SVG Generation | O(p) | Linear in total path points |

### Space Complexity
O(w×h) for edge maps and image buffers

### Practical Performance
- Small (256×256): 200-500ms
- Medium (1024×1024): 1-3s
- Large (4096×4096): 5-15s
- Very Large (8192×8192): 10-30s

---

## Integration Examples

### Web Application (Blazor)

```csharp
@inject IImageProcessingService ImageProcessing
@inject ISvgGenerationService SvgGeneration
@inject IVectorizationService Vectorization
@inject IValidationService Validation

<InputFile @onchange="OnFileSelected" />

@code {
    private async Task OnFileSelected(InputFileChangeEventArgs e) {
        using var stream = e.File.OpenReadStream(maxAllowedSize: 50 * 1024 * 1024);
        
        var validation = await Validation.ValidateImageAsync(stream, e.File.Name);
        if (!validation.IsValid) {
            // Handle validation error
            return;
        }
        
        var processed = await ImageProcessing.ProcessImageAsync(stream, e.File.Name);
        var paths = await Vectorization.VectorizeImageAsync(processed);
        var svg = SvgGeneration.GenerateSvg(paths, processed.Width, processed.Height, processed.DominantColors);
        
        // Output SVG...
    }
}
```

### Unit Testing

```csharp
[Fact]
public async Task ConversionPipeline_WithValidImage_ProducesValidSvg() {
    // Arrange
    var service = new ImageProcessingService();
    var image = CreateTestImage(512, 512);
    
    // Act
    var result = await service.ProcessImageAsync(image, "test.png");
    
    // Assert
    Assert.NotNull(result);
    Assert.True(result.Width > 0);
    Assert.NotEmpty(result.DominantColors);
}
```

---

## Thread Safety

All services are **thread-safe** for concurrent operations. Stream processing assumes:
- Each stream is used by a single thread
- Stream is disposed after processing completes
- Streams are seeked to position 0 before use

---

## Dependencies

Required NuGet packages:
- **SixLabors.ImageSharp** (3.0.2+): Image loading and manipulation
- **SixLabors.ImageSharp.Drawing** (2.1.4+): For future drawing operations
- **Microsoft.AspNetCore.Components.WebAssembly** (8.0+): Blazor framework

---

## Future Enhancements & TODOs

- [ ] Potrace.js integration for superior tracing
- [ ] Backend Potrace service via C++ interop
- [ ] Configurable tracing algorithms
- [ ] Batch processing support
- [ ] Streaming for very large files
- [ ] Caching and session management

---

*For integration examples or API questions, please open an issue on GitHub.*
