# Quick Start Guide

Get the Raster to SVG Converter running in 5 minutes! ⚡

## Prerequisites

- ✅ [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed
- ✅ A code editor (Visual Studio, VS Code, JetBrains Rider)
- ✅ A web browser (Edge, Chrome, Firefox, Safari)

## Step 1: Setup (2 minutes)

### Clone or Download the Project
```bash
cd path/to/your/projects
git clone https://github.com/yourusername/converter.git
cd converter
```

### Restore Dependencies
```bash
dotnet restore
```

## Step 2: Run Locally (1 minute)

### Start Development Server
```bash
dotnet watch run
```

**Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
      Now listening on: http://localhost:5000
Press Ctrl+C to quit
```

### Open in Browser
Navigate to: **https://localhost:5001**

## Step 3: Test It Out (2 minutes)

1. **Prepare a test image**
   - Use a simple logo or icon (PNG, JPEG, or PDF)
   - Ideally 256×512px (small for quick testing)

2. **Upload the image**
   - Drag and drop or click "Choose File"
   - Review any warnings

3. **Convert**
   - Click "Convert to SVG"
   - Wait for conversion to complete (~1-3 seconds for small images)

4. **Download & Verify**
   - Click "Download SVG"
   - Open in browser or vector editor (Adobe Illustrator, Inkscape)
   - Verify shapes are recognizable ✓

---

## What You Can Do Next

### Run Tests
```bash
dotnet test
```
Expected: All tests pass ✅

### Edit Code
- **UI Changes**: Edit `Pages/Index.razor`
- **Vectorization**: Edit `Services/VectorizationService.cs`
- **Validation**: Edit `Services/ValidationService.cs`
- Hot reload enabled! (Changes auto-refresh in browser)

### Build for Production
```bash
dotnet publish -c Release
```
Output: `bin/Release/net8.0/publish/wwwroot/`

### Deploy to Cloud
See [README.md](README.md#deployment) for options:
- Azure App Service
- Docker Container
- GitHub Pages
- Traditional web server

---

## Project Structure at a Glance

```
converter/
├── Services/              ← Core logic (image processing, vectorization)
├── Pages/                 ← UI components
├── wwwroot/               ← Static assets (CSS, JS, images)
├── RasterToSvgConverter.Tests/ ← Unit tests
├── Program.cs             ← App setup
├── README.md              ← Full documentation
├── ARCHITECTURE.md        ← Technical deep-dive
└── CONTRIBUTING.md        ← Developer guide
```

---

## Common Tasks

### Change Vectorization Algorithm
**File**: `Services/VectorizationService.cs`

```csharp
// Line ~25: Edge detection threshold
private const int EDGE_THRESHOLD = 128; // Lower = more edges

// Line ~120: Path simplification epsilon
const float epsilon = 2.0f; // Lower = more detail, higher = simpler
```

### Add Support for New Image Format
**File**: `Services/ValidationService.cs`

```csharp
// Line ~30: Supported formats
private static readonly string[] SupportedFormats = 
    [".jpg", ".jpeg", ".png", ".pdf", ".bmp"]; // Add here
```

### Customize UI Styling
**File**: `wwwroot/css/app.css`
```css
/* Edit colors, fonts, spacing */
.btn-primary {
    background: YOUR_COLOR;
}
```

---

## Troubleshooting

### Port Already in Use
```bash
# Kill process on port 5000/5001
# Windows:
netstat -ano | findstr :5000
taskkill /PID <PID> /F

# Mac/Linux:
lsof -ti:5000 | xargs kill -9
```

### Build Errors
```bash
# Clean and rebuild
dotnet clean
dotnet build
```

### Tests Failing
```bash
# Run with details
dotnet test -v detailed
```

### Hot Reload Not Working
- Restart: `Ctrl+C` then `dotnet watch run`
- Check file permissions
- Ensure .NET 8.0+ is installed

---

## Next Steps

📚 Read the full documentation:
- [README.md](README.md) - Features and usage
- [API.md](API.md) - Service API reference
- [ARCHITECTURE.md](ARCHITECTURE.md) - System design
- [CONTRIBUTING.md](CONTRIBUTING.md) - Contributing guide

💡 Ideas for learning:
- [ ] Modify colors in the UI
- [ ] Adjust vectorization settings
- [ ] Write a test for the VectorizationService
- [ ] Deploy to a cloud platform
- [ ] Add support for a new image format

🤝 Want to contribute?
- See [CONTRIBUTING.md](CONTRIBUTING.md)
- Pick an issue from GitHub Issues
- Create a feature branch and submit a PR

---

## Getting Help

**Something not working?**
- Check this Quick Start guide
- Read [README.md Troubleshooting](README.md#troubleshooting)
- Open a GitHub issue with:
  - What you tried
  - What happened
  - Any error messages
  - Steps to reproduce

**Questions about the code?**
- Check comments in the source files
- Read [ARCHITECTURE.md](ARCHITECTURE.md)
- Review [API.md](API.md) for service documentation

---

## Performance Tips

For fast iteration:
```bash
# Development (auto-reload, debugging enabled)
dotnet watch run

# Production-like testing
dotnet run -c Release

# Profiling (requires setup)
# See CONTRIBUTING.md for details
```

---

## What's Included

✅ **Working Implementation:**
- Blazor WASM frontend with drag-drop UI
- Multi-stage vectorization pipeline
- Edge detection (Sobel operator)
- Contour tracing algorithm
- Path simplification (Douglas-Peucker)
- SVG generation with proper formatting

✅ **Quality Assurance:**
- Input validation with user warnings
- Error handling and user feedback
- Unit tests for core services
- Comprehensive documentation

✅ **Production Ready:**
- Responsive, modern UI
- Accessible design (ARIA labels)
- Performance optimized
- Security hardened

---

**That's it! You're ready to go.** 🎉

Start converting images to SVG vectors now!

---

*Questions? Open an issue on [GitHub](https://github.com/yourusername/converter)*

*Last Updated: March 30, 2026*
