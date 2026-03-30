# Contributing to Raster to SVG Converter

Thank you for your interest in contributing! This guide will help you get started.

## Code of Conduct

- Be respectful and professional
- Focus on the code, not the person
- Help others learn and grow

## Getting Started

### Development Environment Setup

1. **Install Prerequisites**
   - [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
   - [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
   - Git

2. **Clone the Repository**
   ```bash
   git clone https://github.com/yourusername/converter.git
   cd converter
   ```

3. **Install Dependencies**
   ```bash
   dotnet restore
   ```

4. **Run in Development Mode**
   ```bash
   dotnet watch run
   ```
   Navigate to `https://localhost:5001`

5. **Run Tests**
   ```bash
   dotnet test
   ```

## Development Workflow

### Creating a Feature Branch

```bash
# Create and switch to a new branch
git checkout -b feature/description-of-feature

# Or for bug fixes:
git checkout -b fix/description-of-bug
```

### Making Changes

1. **Edit Code**
   - Follow C# naming conventions (PascalCase for public members)
   - Write XML documentation for public APIs
   - Keep methods small and focused

2. **Write Tests**
   Each feature should have corresponding unit tests:
   ```csharp
   [Fact]
   public async Task MyNewFeature_WithValidInput_ReturnsExpected()
   {
       // Arrange
       var input = CreateTestData();
       
       // Act
       var result = await service.DoSomethingAsync(input);
       
       // Assert
       Assert.NotNull(result);
       Assert.True(result.IsValid);
   }
   ```

3. **Run Tests**
   ```bash
   dotnet test
   ```

4. **Check Code Style**
   ```bash
   # Placeholder for future linting
   # dotnet format
   ```

### Committing Changes

Use clear, descriptive commit messages:

```bash
# Good ✅
git commit -m "feat: Improve edge detection threshold tuning"
git commit -m "fix: Handle corrupted PNG files gracefully"
git commit -m "test: Add edge detection algorithm tests"
git commit -m "docs: Update API documentation"

# Poor ❌
git commit -m "fixed stuff"
git commit -m "updates"
```

**Commit Message Format:**
```
<type>(<scope>): <subject>

<body>

<footer>
```

**Type:**
- `feat`: New feature
- `fix`: Bug fix
- `test`: Test additions/changes
- `docs`: Documentation only
- `refactor`: Code refactoring
- `perf`: Performance improvements
- `style`: Formatting changes

**Scope:**
- Component or service affected (e.g., `vectorization`, `validation`)

**Subject:**
- Imperative mood ("add" not "added")
- First letter lowercase
- No period at end

**Body:**
- Wrap at 72 characters
- Explain *what* and *why*, not *how*
- Reference issues: "Fixes #123"

### Push and Create Pull Request

```bash
# Push your branch
git push origin feature/description-of-feature

# Create PR on GitHub
# - Provide clear description
# - Link related issues
# - Describe testing done
```

---

## Areas for Contribution

### High Priority 🔴
- [ ] Potrace algorithm integration
- [ ] Support for more file formats (BMP, TIFF, GIF)
- [ ] Batch processing capability
- [ ] Performance optimization for large images

### Medium Priority 🟡
- [ ] Advanced vectorization settings UI
- [ ] History/undo for session
- [ ] Progressive Web App (PWA) support
- [ ] Image preview before conversion
- [ ] Color adjustment controls

### Low Priority 🟢
- [ ] Dark mode UI theme
- [ ] Internationalization (i18n)
- [ ] Mobile app wrapper
- [ ] Browser extension version

---

## Code Standards

### C# Style Guide

```csharp
// ✅ Good
public class ImageProcessingService : IImageProcessingService
{
    private const int MAX_DIMENSION = 8192;
    
    /// <summary>
    /// Processes an image asynchronously.
    /// </summary>
    public async Task<ProcessedImage> ProcessImageAsync(
        Stream imageStream, 
        string fileName)
    {
        // Implementation
    }
}

// ❌ Avoid
public class ImageProcessing
{
    const MAX_DIMENSION = 8192;
    
    public ProcessedImage processImage(Stream s, string f)
    {
        // Missing async, documentation, descriptive names
    }
}
```

### Documentation Standards

```csharp
/// <summary>
/// Brief one-line description of what the method does.
/// </summary>
/// <param name="stream">Description of the stream parameter</param>
/// <param name="fileName">Description of the fileName parameter</param>
/// <returns>Description of what is returned</returns>
/// <exception cref="ArgumentNullException">Thrown when stream is null</exception>
public async Task<ProcessedImage> ProcessImageAsync(
    Stream stream, 
    string fileName)
{
    // Implementation
}
```

### Testing Standards

```csharp
[Fact]
public async Task MethodName_Condition_ExpectedResult()
{
    // Arrange: Set up test data
    var input = CreateTestImage(512, 512);
    var service = new ImageProcessingService();
    
    // Act: Execute the method
    var result = await service.ProcessImageAsync(input, "test.png");
    
    // Assert: Verify the result
    Assert.NotNull(result);
    Assert.Equal(512, result.Width);
}
```

---

## Testing Requirements

### Unit Test Coverage
- Aim for >80% code coverage on new code
- Test happy path and error cases
- Use xUnit framework

### Running Tests
```bash
# Run all tests
dotnet test

# Run specific test class
dotnet test --filter "ValidationServiceTests"

# With verbosity
dotnet test -v detailed

# Generate coverage report (requires coverage tool)
# dotnet test /p:CollectCoverage=true
```

---

## Documentation Standards

### README Updates
When adding features:
1. Update [README.md](README.md) Features section
2. Add usage examples
3. Update Architecture diagrams if needed

### Inline Comments
Use comments sparingly; code should be self-documenting:

```csharp
// ❌ Obvious comment (avoid)
i = 0; // Set i to 0

// ✅ Explains *why*, not *what*
// Skip header row in CSV format
int startIndex = 1;

// ✅ Document complex logic
// Douglas-Peucker algorithm: recursively simplify path points
// by removing those within 'epsilon' distance from line
var simplified = SimplifyPath(points, epsilon);
```

---

## Review Process

### What to Expect
1. **Automated Tests**: Must pass all CI checks
2. **Code Review**: At least one maintainer review required
3. **Feedback**: May request changes or clarifications
4. **Approval**: Maintainer merges and deploys

### Speeding Up Reviews
- Keep PRs focused and small (< 300 lines when possible)
- Provide clear description and screenshots
- Reference issues
- Run tests locally before submitting

---

## Performance Guide

### Optimization Priorities
1. Correctness > Performance
2. Readability > Cleverness
3. Simplicity > Optimization (until profiling shows bottleneck)

### Profiling
```bash
# Use Visual Studio Diagnostic Tools
# Or benchmark with BenchmarkDotNet (future)
```

### Key Performance Areas
- **Edge Detection**: Most CPU-intensive
- **Path Simplification**: DOM-intensive (paths with many points)
- **Color Extraction**: Could use sampling optimization

---

## Security Guidelines

### when Handling User Input
```csharp
// ✅ Validate and sanitize
if (imageStream.Length > MAX_FILE_SIZE)
    throw new InvalidOperationException("File too large");

// ✅ Use parameterized operations
var image = await Image.LoadAsync(imageStream);

// ❌ Never execute user-provided code
// ❌ Never save user files with unvalidated names
```

### SVG Generation Security
- No user content in SVG (except processed image data)
- SVG is output-only, not user-input
- No script tags in generated SVG

---

## Deployment

### Release Process
1. **Increment Version** in `RasterToSvgConverter.csproj`
   ```xml
   <PropertyGroup>
       <Version>1.0.1</Version>
   </PropertyGroup>
   ```

2. **Update CHANGELOG**
   ```markdown
   ## [1.0.1] - 2026-03-30
   ### Added
   - Feature description
   ### Fixed
   - Bug description
   ```

3. **Create Tag**
   ```bash
   git tag -a v1.0.1 -m "Release v1.0.1"
   git push origin v1.0.1
   ```

4. **Build Release**
   ```bash
   dotnet publish -c Release --self-contained -r win-x64
   ```

---

## Troubleshooting

### Build Issues
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build

# Update dependencies
dotnet upgrade
```

### Test Failures
```bash
# Run with detailed output
dotnet test -v detailed

# Run specific test
dotnet test --filter "TestClassName"
```

### Development Server Issues
```bash
# Kill existing process
lsof -ti:5000,5001 | xargs kill -9

# Restart
dotnet watch run
```

---

## Getting Help

- **Questions?** Open a GitHub Discussion
- **Found a bug?** Open a GitHub Issue with:
  - Steps to reproduce
  - Expected behavior
  - Actual behavior
  - Screenshots/logs
- **Want a feature?** Open a Feature Request issue

---

## Recognition

Contributors are recognized in:
- Pull request comments
- Release notes
- [CONTRIBUTORS.md](CONTRIBUTORS.md)

Thank you for contributing! 🙏

---

*Last Updated: March 30, 2026*
