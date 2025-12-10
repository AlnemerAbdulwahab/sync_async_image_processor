# Sync vs Async Image Processor

A Windows Forms C# application that demonstrates the difference between synchronous and asynchronous execution through real-time image pixel manipulation. Features a modern dark theme UI with side-by-side comparison.

![Sample](sample.png)

## Features

- **Modern Dark Theme**: Professional dark interface with color-coded sections
- **Side-by-Side Comparison**: Visual demonstration of sync (left) vs async (right) execution
- **Real-Time Processing**: Watch pixel transformations happen in real-time
- **Responsive UI**: Experience the difference - synchronous blocks the UI while asynchronous keeps it responsive
- **Color Cycling Effect**: Continuous RGB color shifting creates dynamic visual changes

## How It Works

### Synchronous (Left Side)
- Click **Step** button to process image once
- Blocks the UI thread during processing
- User must wait for each operation to complete

### Asynchronous (Right Side)
- Click **Start** to begin continuous processing
- Button changes to **Stop** during operation
- UI remains responsive - you can click Stop anytime
- Uses `async`/`await` and `Task.Run()` for non-blocking execution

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

## Technical Implementation

### Synchronous Processing
```csharp
private void StepButton_Click(object sender, EventArgs e)
{
    ProcessImageSync(leftImage);  // Blocks UI thread
    leftPictureBox.Image = leftImage;
    leftPictureBox.Refresh();
}
```

### Asynchronous Processing
```csharp
private async void StartStopButton_Click(object sender, EventArgs e)
{
    await ProcessImageContinuouslyAsync(cts.Token);  // Non-blocking
}
```

### Pixel Manipulation
The application uses unsafe code with pointer arithmetic to directly manipulate bitmap pixels:
- Locks bitmap bits for direct memory access
- Applies RGB color shifting algorithm
- Creates continuous color cycling effect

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

## Color Scheme

- **Background**: Dark Gray (#1e1e1e)
- **Panels**: Slightly Lighter Gray (#252526)
- **Sync Accent**: Teal/Cyan (#4ec9b0)
- **Async Accent**: Orange/Coral (#ce9178)
- **Stop Button**: Red (#d16969)
- **Text**: White/Light Gray

## About

This project was created as part of the Tuwaiq Academy Software Development Bootcamp to demonstrate and understand the practical differences between synchronous and asynchronous execution in C#.

The code was AI-generated as a learning tool. The primary objective was to study and understand the code structure, analyze the program flow, comprehend the differences between sync and async programming, and gain the ability to modify and enhance the functionality independently through hands-on practice.
