namespace RasterToSvgConverter.Services;

/// <summary>
/// Represents a validation warning for input images that may produce suboptimal results.
/// </summary>
public class ValidationWarning
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ValidationSeverity Severity { get; set; }
}

/// <summary>
/// Severity levels for validation warnings.
/// </summary>
public enum ValidationSeverity
{
    /// <summary>May produce suboptimal results but conversion can proceed.</summary>
    Warning,
    
    /// <summary>Serious problem - conversion strongly discouraged but user can override.</summary>
    Error
}

/// <summary>
/// Validation result including any warnings or errors.
/// </summary>
public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<ValidationWarning> Warnings { get; set; } = [];
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Service for validating input images against scope and constraints.
/// </summary>
public interface IValidationService
{
    /// <summary>
    /// Validates an image file for format, dimensions, and content suitability.
    /// </summary>
    Task<ValidationResult> ValidateImageAsync(Stream imageStream, string fileName);
}

/// <summary>
/// Implementation of image validation service.
/// </summary>
public class ValidationService : IValidationService
{
    private const long MAX_FILE_SIZE = 50 * 1024 * 1024; // 50 MB
    private const int MAX_DIMENSION = 65536;
    private const int MIN_DIMENSION = 64;
    private const int RECOMMENDED_MAX_DIMENSION = 8192;

    private static readonly string[] SupportedFormats = [".jpg", ".jpeg", ".png", ".pdf"];

    public async Task<ValidationResult> ValidateImageAsync(Stream imageStream, string fileName)
    {
        var result = new ValidationResult { IsValid = true };

        // Validate file format
        var extension = Path.GetExtension(fileName).ToLower();
        if (!SupportedFormats.Contains(extension))
        {
            result.IsValid = false;
            result.ErrorMessage = $"File format '{extension}' is not supported. Supported formats: JPEG, PNG, PDF.";
            return result;
        }

        // Validate file size
        if (imageStream.Length > MAX_FILE_SIZE)
        {
            result.IsValid = false;
            result.ErrorMessage = $"File size ({imageStream.Length / 1024 / 1024} MB) exceeds maximum allowed size (50 MB).";
            return result;
        }

        // For PNG and JPEG, perform additional validation
        if (extension == ".pdf")
        {
            result.Warnings.Add(new ValidationWarning
            {
                Title = "PDF Input",
                Message = "PDF support is limited - internal structure is not validated. Ensure the PDF contains raster-based artwork.",
                Severity = ValidationSeverity.Warning
            });
            return result;
        }

        // Validate image dimensions
        try
        {
            imageStream.Seek(0, SeekOrigin.Begin);
            var image = await SixLabors.ImageSharp.Image.IdentifyAsync(imageStream);
            
            if (image == null)
            {
                result.IsValid = false;
                result.ErrorMessage = "Unable to read image file. The file may be corrupted or in an unsupported format.";
                return result;
            }

            var width = image.Width;
            var height = image.Height;

            if (width < MIN_DIMENSION || height < MIN_DIMENSION)
            {
                result.Warnings.Add(new ValidationWarning
                {
                    Title = "Image Too Small",
                    Message = $"Image dimensions ({width}x{height}) are very small. Vectorization may produce low-quality results.",
                    Severity = ValidationSeverity.Warning
                });
            }

            if (width > RECOMMENDED_MAX_DIMENSION || height > RECOMMENDED_MAX_DIMENSION)
            {
                result.Warnings.Add(new ValidationWarning
                {
                    Title = "Image Too Large",
                    Message = $"Image dimensions ({width}x{height}) exceed recommended size ({RECOMMENDED_MAX_DIMENSION}x{RECOMMENDED_MAX_DIMENSION}). Conversion may be slow and produce overly detailed results.",
                    Severity = ValidationSeverity.Warning
                });
            }

            if (width > MAX_DIMENSION || height > MAX_DIMENSION)
            {
                result.IsValid = false;
                result.ErrorMessage = $"Image dimensions ({width}x{height}) exceed maximum allowed size ({MAX_DIMENSION}x{MAX_DIMENSION}).";
                return result;
            }
        }
        catch (Exception ex)
        {
            result.IsValid = false;
            result.ErrorMessage = $"Error reading image: {ex.Message}";
            return result;
        }

        return result;
    }
}
