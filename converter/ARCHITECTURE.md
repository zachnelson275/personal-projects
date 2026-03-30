# Architecture & Design Document

## System Overview

Raster to SVG Converter is a **single-page Blazor WebAssembly application** that transforms raster images into editable SVG vectors through a multi-stage vectorization pipeline.

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    User Browser (Blazor WASM)               │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌─────────────────────────────────────────────────────┐    │
│  │         Blazor Components (UI Layer)                │    │
│  │  ┌──────────────┐  ┌──────────────┐               │    │
│  │  │ Index.razor  │  │MainLayout    │               │    │
│  │  │ - File Input │  │- Navigation  │               │    │
│  │  │ - Progress   │  │- Footer      │               │    │
│  │  │ - Warnings   │  │              │               │    │
│  │  │ - Results    │  │              │               │    │
│  │  └──────────────┘  └──────────────┘               │    │
│  └─────────────────────────────────────────────────────┘    │
│                           │                                   │
│  ┌────────────────────────▼──────────────────────────────┐   │
│  │      Service Layer (C# Business Logic)               │   │
│  │                                                       │   │
│  ├─ IValidationService                                 │   │
│  │  └─ ValidationService                               │   │
│  │     • Format validation                              │   │
│  │     • Dimension checking                             │   │
│  │     • Warning generation                             │   │
│  │                                                       │   │
│  ├─ IImageProcessingService                             │   │
│  │  └─ ImageProcessingService                           │   │
│  │     • Image loading (ImageSharp)                     │   │
│  │     • Format normalization                           │   │
│  │     • Color palette extraction                       │   │
│  │                                                       │   │
│  ├─ IVectorizationService                               │   │
│  │  └─ VectorizationService                             │   │
│  │     • Edge detection (Sobel)                         │   │
│  │     • Contour tracing                                │   │
│  │     • Path simplification (Douglas-Peucker)          │   │
│  │                                                       │   │
│  ├─ ISvgGenerationService                               │   │
│  │  └─ SvgGenerationService                             │   │
│  │     • SVG XML generation                             │   │
│  │     • Path optimization                              │   │
│  │     • Color palette comments                         │   │
│  │                                                       │   │
│  └───────────────────────────────────────────────────────┘   │
│                           │                                   │
│  ┌────────────────────────▼──────────────────────────────┐   │
│  │      External Dependencies                           │   │
│  │                                                       │   │
│  ├─ SixLabors.ImageSharp (3.0.2+)                      │   │
│  │  Pure managed C# image processing library            │   │
│  │  - Image loading/saving                              │   │
│  │  - Pixel manipulation                                │   │
│  │  - Image processing (grayscale, etc.)                │   │
│  │                                                       │   │
│  └───────────────────────────────────────────────────────┘   │
│                                                               │
└─────────────────────────────────────────────────────────────┘
```

---

## Data Flow: Conversion Pipeline

### Phase 1: Validation

```
Input File (Stream)
       │
       ▼
┌──────────────────────────┐
│  ValidationService       │
│  - Check format (.jpg,   │
│    .png, .pdf)           │
│  - Verify file size      │
│  - Read image metadata   │
│  - Check dimensions      │
└──────────────────────────┘
       │
       ├─► Valid? NO  ──► Error Message ──┐
       │                                    │
       └─► Valid? YES                      │
           Warnings? ──► Display UI Alerts─┤
           │                                │
           ▼                                │
    (Continue to Processing)               │
       │                                    │
       └────────────────────────────────────┘
              (Result to User)
```

**Output**: `ValidationResult` with `IsValid` flag and `Warnings[]`

---

### Phase 2: Image Processing

```
Validated Stream
       │
       ▼
┌──────────────────────────┐
│  ImageProcessingService  │
│  - Load image (ImageSharp)
│  - Convert to standard   │
│    format (PNG)          │
│  - Extract dominant      │
│    colors (top 16)       │
└──────────────────────────┘
       │
       ▼
┌──────────────────────────┐
│  ProcessedImage          │
│  - Width, Height         │
│  - ImageData[] (PNG)     │
│  - DominantColors[]      │
│  - Format ("PNG")        │
└──────────────────────────┘
```

**Algorithms**:
- **Image Loading**: SixLabors.ImageSharp's auto-format detection
- **Color Extraction**: 
  1. Sample pixels at regular intervals
  2. Count color frequency
  3. Extract top 16 by frequency
  4. Convert to hex format (#RRGGBB)

---

### Phase 3: Vectorization

```
ProcessedImage (PNG bytes)
       │
       ▼
┌─────────────────────────────────────────┐
│  VectorizationService                   │
│                                          │
│  Stage 1: Grayscale Conversion          │
│  - Convert to L (lightness) channel     │
│                                          │
│  Stage 2: Edge Detection (Sobel)        │
│  - Apply Sobel filters (Gx, Gy)         │
│  - Calculate magnitude                  │
│  - Apply threshold (default: 128)       │
│  - Produce edge bitmap                  │
│                                          │
│  Stage 3: Contour Tracing               │
│  - 8-directional pixel following        │
│  - Extract path points                  │
│  - Mark visited pixels                  │
│                                          │
│  Stage 4: Path Simplification           │
│  - Apply Douglas-Peucker algorithm      │
│  - Epsilon: 2.0 pixels (default)        │
│  - Remove collinear points              │
│                                          │
└─────────────────────────────────────────┘
       │
       ▼
┌──────────────────────────┐
│  List<VectorPath>        │
│  - Points[]              │
│  - FillColor             │
│  - StrokeColor           │
│  - StrokeWidth           │
│  - IsClosed              │
└──────────────────────────┘
```

**Algorithms in Detail**:

#### Sobel Edge Detection
```
For each pixel (x, y):
  Gx = (-1·NW - 2·W - 1·SW) + (1·NE + 2·E + 1·SE)
  Gy = (-1·NW - 2·N - 1·NE) + (1·SW + 2·S + 1·SE)
  Magnitude = sqrt(Gx² + Gy²)
  If Magnitude > Threshold: Mark as edge
```

#### Contour Tracing (8-connected)
```
Starting from edge pixel:
  1. Mark as visited
  2. Look in 8 directions (clockwise)
  3. Find next unvisited edge
  4. Record point
  5. Repeat until loop closes
```

#### Douglas-Peucker Simplification
```
SimplifyPath(points, epsilon):
  1. Find point farthest from line (start → end)
  2. If max_distance > epsilon:
     - Split at farthest point
     - Recursively simplify sub-paths
  3. Else: Return [start, end]
```

---

### Phase 4: SVG Generation

```
VectorPaths + Metadata
       │
       ▼
┌─────────────────────────────────────────┐
│  SvgGenerationService                   │
│                                          │
│  1. XML Header                          │
│     <?xml version="1.0" ...>            │
│                                          │
│  2. SVG Element with ViewBox            │
│     <svg viewBox="0 0 W H" ...>         │
│                                          │
│  3. Color Palette (comments)            │
│     <!-- #FF0000, #00FF00, ... -->      │
│                                          │
│  4. Path Groups                         │
│     <g id="path-group-0">               │
│       <path d="M 0 0 L 10 10 ..." />    │
│     </g>...                             │
│                                          │
│  5. Closing Tags                        │
│     </svg>                              │
│                                          │
└─────────────────────────────────────────┘
       │
       ▼
┌──────────────────────────┐
│  SVG String              │
│  (Valid SVG 1.1 XML)     │
└──────────────────────────┘
```

**SVG Output Structure**:
```xml
<?xml version="1.0" encoding="UTF-8" standalone="no"?>
<svg xmlns="http://www.w3.org/2000/svg"
     viewBox="0 0 WIDTH HEIGHT"
     width="WIDTH" height="HEIGHT" version="1.1">
  <defs>
    <style>
      /* Color Palette (for reference): #FF0000, #00FF00, ... */
    </style>
  </defs>
  
  <g id="paths">
    <g id="path-group-0">
      <path d="M X Y L X Y ... Z" fill="#COLOR" stroke="none"/>
    </g>
    <!-- More paths... -->
  </g>
</svg>
```

---

## Technology Stack

| Layer | Technology | Purpose |
|-------|-----------|---------|
| **UI Framework** | Blazor WebAssembly 8.0 | Interactive SPA in browser |
| **Language** | C# 12 | Type-safe, high-performance |
| **Image Processing** | SixLabors.ImageSharp 3.0+ | Format-agnostic image loading |
| **Vectorization** | Custom algorithms (C#) | Edge detection + contour tracing |
| **Output Format** | SVG 1.1 XML | Standard vector graphics format |
| **Testing** | xUnit + Xplat.TestSdk | Unit test framework |
| **HTTP Client** | Built-in HttpClient | API communication (future) |

---

## Service Design Patterns

### 1. **Dependency Injection (DI)**

All services are registered in `Program.cs` and injected into components:

```csharp
builder.Services.AddScoped<IValidationService, ValidationService>();
builder.Services.AddScoped<IImageProcessingService, ImageProcessingService>();
// etc.
```

**Benefits**:
- Easy testing with mock implementations
- Loose coupling between components
- Container manages service lifecycle

### 2. **Interface-Based Design**

Each service exposes a public interface (`IServiceName`) with implementations:

```csharp
public interface IImageProcessingService { ... }
public class ImageProcessingService : IImageProcessingService { ... }
```

**Benefits**:
- Easy to swap implementations
- Testable (use mocks)
- Clear contracts

### 3. **Async/Await**

All I/O operations are async:

```csharp
public async Task<ValidationResult> ValidateImageAsync(Stream stream, string name)
{
    // Non-blocking operations
}
```

**Benefits**:
- Non-blocking UI
- Responsive user experience
- Scalable under load

---

## Error Handling Strategy

### Validation Errors (User Recoverable)
```csharp
if (!validationResult.IsValid) {
    DisplayError(validationResult.ErrorMessage);
    AllowUserToRetry();
}
```

### Processing Errors (Best-Effort)
```csharp
try {
    var result = await ProcessAsync(...);
} catch (Exception ex) {
    LogError(ex);
    GeneratePartialOutput();
    AlertUser(ex.Message);
}
```

### Warnings (User Acknowledgment)
```csharp
if (validationResult.Warnings.Count > 0) {
    DisplayWarnings(validationResult.Warnings);
    AwaitUserConfirmation();
}
```

---

## Performance Optimization

### 1. **Lazy Image Loading**
- Don't load full image until needed
- Process only relevant regions

### 2. **Pixel Sampling**
```csharp
// Instead of checking every pixel:
for (int y = 0; y < height; y += sampleRate) {
    // ...
}
```

### 3. **Path Simplification**
- Reduce point count significantly
- Douglas-Peucker algorithm effective

### 4. **Streaming/Chunking**
- For future: Process large images in chunks
- Not yet implemented; good for future enhancement

---

## Security Considerations

### 1. **File Upload Validation**
- ✅ File size check (50 MB limit)
- ✅ Format validation
- ✅ Magic bytes verification (ImageSharp does this)

### 2. **Resource Limits**
- ✅ Max image dimensions (65536×65536)
- ✅ Max file size (50 MB)
- Prevents DoS attacks

### 3. **No Code Execution**
- ✅ PNG/JPEG: Image data only
- ⚠️ PDF: Limited validation
- SVG output: No user-provided code

### 4. **Browser Sandboxing**
- ✅ Blazor WASM runs in browser sandbox
- ✅ No native code execution
- All processing happens in managed C#

---

## Scalability & Future Enhancements

### Current Limitations
- Single image per session
- In-browser processing (limited by browser memory)
- Simplified vectorization algorithm

### Scaling Options (Future)

#### 1. **Backend Integration**
```
┌──────────────┐          ┌─────────────────────┐
│ Blazor WASM  │ ────────►│ ASP.NET Core Backend│
│     UI       │ (upload) │   - Potrace         │
│              │◄─────────│   - Advanced Filters│
└──────────────┘          └─────────────────────┘
```

#### 2. **Batch Processing**
- Process multiple images
- Return as ZIP file
- Backend queuing system

#### 3. **Advanced Algorithms**
- Integrate Potrace.js (WASM)
- Multi-layer tracing
- AI-based shape recognition

#### 4. **Caching**
- Session-based history
- Similar image detection
- Reuse conversions

---

## Testing Strategy

### Unit Tests
- **ValidationServiceTests**: Format/dimension checks
- **SvgGenerationServiceTests**: SVG structure validation
- **VectorizationTests**: Algorithm correctness (future)

### Integration Tests (Future)
- End-to-end conversion pipeline
- Various image formats
- Edge cases (tiny, huge images)

### Manual Testing Checklist
- [ ] PNG upload and conversion
- [ ] JPEG upload and conversion
- [ ] PDF upload and warning
- [ ] Small image warning
- [ ] Large image warning
- [ ] SVG preview in browser
- [ ] SVG download and re-open in Illustrator
- [ ] SVG code copy to clipboard
- [ ] Error cases (corrupted file, huge file)

---

## Deployment Considerations

### Self-Hosted (ASP.NET Core)
```
dotnet publish -c Release
# Deploy to IIS, Linux, Docker, etc.
```

### Static Hosting (GitHub Pages, CDN)
```
dotnet publish -c Release -o dist
# Copy wwwroot/* to static host
```

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
FROM mcr.microsoft.com/dotnet/aspnet:8.0
# (Copy built artifacts)
```

### Considerations
- HTTPS only (Blazor WASM security)
- CORS if calling external APIs (future)
- Caching headers for assets
- Content Security Policy (CSP)

---

## Monitoring & Logging (Future)

### Metrics to Track
- Conversion success rate
- Average conversion time
- Top input formats
- Common error types
- User satisfaction (rating system)

### Logging Strategy
- Client-side: Browser console (dev)
- Server-side: Structured logging (Serilog)
- Errors: Captures to external service (Sentry, Application Insights)

---

## Code Quality Standards

### C# Code Style
- ✅ Nullable reference types enabled
- ✅ Implicit using statements
- ✅ XML documentation on public APIs
- ✅ Async/await for I/O

### File Organization
```
Services/
  ├─ *Service.cs (implementation)
  └─ Services.cs (interfaces)

Pages/
  ├─ Index.razor (main page)
  └─ *.razor (components)

Shared/
  └─ *Layout.razor (layouts)

wwwroot/
  ├─ css/ (styling)
  ├─ js/ (client scripts)
  └─ index.html (entry point)
```

---

## Dependencies & Version Constraints

```json
{
  "serilog": "^3.0",
  "ImageSharp": "3.0.2",
  "ImageSharp.Drawing": "2.1.4",
  "xunit": "2.6.2",
  "dotnet": "8.0"
}
```

**Note**: Pin to specific LTS versions for production stability.

---

*Last Updated: March 30, 2026*  
*Architecture Review Status: ✅ Complete*
