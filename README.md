# Sync vs Async Image Processor

A Windows Forms C# application that demonstrates the difference between synchronous and asynchronous execution through real-time image pixel manipulation. Features a modern slate blue dark theme UI with side-by-side comparison.

![Example](example.png)

## Features

- **Modern Slate Blue Theme**: Professional dark interface with color-coded sections (red for sync, green for async)
- **Side-by-Side Comparison**: Visual demonstration of sync (left) vs async (right) execution
- **Real-Time Processing**: Watch pixel transformations happen in real-time
- **Processing Counters**: Track how many times each side has been processed
- **Speed Control**: Adjustable speed slider for async processing (5 levels)
- **Reset Functionality**: Reset either image back to original state independently
- **Save Processed Images**: Right-click on any image to save in PNG, JPEG, or BMP format
- **Upload New Images**: Load new images without restarting the application
- **Responsive UI**: Experience the difference - synchronous blocks the UI while asynchronous keeps it responsive
- **Color Cycling Effect**: Continuous RGB color shifting creates dynamic visual changes

## How It Works

### Synchronous (Left Side)
- Click **Step** button to process image once
- Blocks the UI thread during processing (notice the freeze)
- User must wait for each operation to complete
- Processing counter shows total iterations
- **Reset** button restores image to original

### Asynchronous (Right Side)
- Click **Start** to begin continuous processing
- Button changes to **Stop** during operation
- UI remains responsive - you can click Stop anytime
- Uses `async`/`await` and `Task.Run()` for non-blocking execution
- **Speed slider** controls processing delay (10ms - 500ms)
- Processing counter shows total iterations
- **Reset** button stops processing and restores image to original

## Requirements

- .NET 6.0 or higher
- Windows OS (Windows Forms only)
- Visual Studio or VS Code with C# Dev Kit

## Setup & Usage

1. Clone the repository:
```bash
git clone https://github.com/AlnemerAbdulwahab/sync_async_image_processor.git
cd sync_async_image_processor
```

2. Navigate to the project folder:
```bash
cd sync_async_image_processor
```

3. Run the application:
```bash
dotnet run
```

4. Use the application:
   - Click **Open Image** to select an image file (jpg, png, bmp, gif)
   - Test **Step** button on the left (synchronous - notice UI freeze)
   - Test **Start** button on the right (asynchronous - UI stays responsive)
   - Adjust **Speed slider** to change async processing speed
   - **Right-click** on any image to save the processed result
   - Click **Reset** to restore images to original state
   - Click **Upload New Image** to load a different image

## Technical Implementation

### Synchronous Processing
```csharp
private void StepButton_Click(object sender, EventArgs e)
{
    ProcessImageSync(leftImage);  // Blocks UI thread
    leftPictureBox.Image = leftImage;
    leftPictureBox.Refresh();
    leftCounter++;  // Increment counter
    leftCounterLabel.Text = $"Processed: {leftCounter} times";
}
```

### Asynchronous Processing
```csharp
private async void StartStopButton_Click(object sender, EventArgs e)
{
    await ProcessImageContinuouslyAsync(cts.Token);  // Non-blocking
}

private async Task ProcessImageContinuouslyAsync(CancellationToken ct)
{
    while (!ct.IsCancellationRequested)
    {
        await Task.Run(() => ProcessImageSync(rightImage), ct);
        rightCounter++;
        await Task.Delay(processingDelay, ct);  // Controlled by speed slider
    }
}
```

### Pixel Manipulation
The application uses unsafe code with pointer arithmetic to directly manipulate bitmap pixels:
- Locks bitmap bits for direct memory access
- Applies RGB color shifting algorithm
- Creates continuous color cycling effect
```csharp
// Color shift: rotates RGB channels with offsets
ptr[i] = (byte)((red + 50) % 256);      // Blue = Red + 50
ptr[i + 1] = (byte)((blue + 100) % 256);  // Green = Blue + 100
ptr[i + 2] = (byte)((green + 150) % 256); // Red = Green + 150
```

## Key Programming Concepts

### 1. Threading & Async/Await
- **Synchronous**: Operations run on the UI thread, blocking user interaction
- **Asynchronous**: Operations run on background threads using `Task.Run()`
- **CancellationToken**: Allows graceful stopping of async operations

### 2. Unsafe Code
- Direct memory manipulation for performance
- Pointer arithmetic to access pixel data
- `BitmapData` and `LockBits` for low-level image processing

### 3. Event-Driven Programming
- Button click events trigger processing
- Event handlers manage UI state and user interaction
- Form lifecycle events for cleanup
- Context menus for right-click actions

### 4. State Management
- Processing counters track iterations
- Speed slider controls async delay
- Image copies maintain original for reset functionality

## Color Scheme

- **Background**: Deep Slate Blue (#0f172a)
- **Panels**: Charcoal (#1e293b)
- **Sync Accent**: Red (#ef4444)
- **Async Accent**: Green (#10b981)
- **Stop Button**: Orange (#f59e0b)
- **Reset Buttons**: Gray (#64748b)
- **Text**: White/Light Gray

## User Interface Features

### Main Window
- Clean initial screen with "Open Image" button
- Modern slate blue background
- Centered layout

### Processor Window
- **Upload New Image**: Top-center button to load different images
- **Left Panel (Synchronous)**: Red accent, Step button, Reset button, counter
- **Right Panel (Asynchronous)**: Green accent, Start/Stop button, Reset button, Speed slider, counter
- **Right-Click Menus**: Save option on both images
- **Consistent Layout**: Both sides symmetrically aligned

## About

This project was created as part of the Tuwaiq Academy Software Development Bootcamp to demonstrate and understand the practical differences between synchronous and asynchronous execution in C#.

The code was AI-generated as a learning tool. The primary objective was to study and understand the code structure, analyze the program flow, comprehend the differences between sync and async programming, and gain the ability to modify and enhance the functionality independently through hands-on practice.
