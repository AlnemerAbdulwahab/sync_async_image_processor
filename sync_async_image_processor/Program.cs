using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sync_async_image_processor
{
    // =====================================================================
    // MAIN FORM - Initial window that opens when the application starts
    // Shows the "Open Image" button to begin
    // =====================================================================
    public class MainForm : Form
    {
        // UI Elements
        private Button openButton;
        private Label titleLabel;

        public MainForm()
        {
            InitializeUI();
        }

        // Initialize the main window UI components
        private void InitializeUI()
        {
            // Window settings
            this.Text = "Image Processor";
            this.Size = new Size(500, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorTranslator.FromHtml("#0f172a"); // Dark blue background
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false; // Disable maximize button

            // Title Label
            titleLabel = new Label
            {
                Text = "Sync vs Async Image Processor",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#f1f5f9"), // Light gray text
                AutoSize = false,
                Size = new Size(460, 50),
                Location = new Point(20, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Subtitle Label
            Label subtitleLabel = new Label
            {
                Text = "Demonstrate synchronous and asynchronous execution",
                Font = new Font("Segoe UI", 10),
                ForeColor = ColorTranslator.FromHtml("#94a3b8"), // Medium gray text
                AutoSize = false,
                Size = new Size(460, 30),
                Location = new Point(20, 90),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Open Image Button - Main action button
            openButton = new Button
            {
                Text = "Open Image",
                Size = new Size(180, 50),
                Location = new Point((this.ClientSize.Width - 180) / 2, 150), // Center horizontally
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#3b82f6"), // Blue background
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            // Remove button border and set hover colors
            openButton.FlatAppearance.BorderSize = 0;
            openButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2563eb");
            openButton.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#1d4ed8");
            openButton.Click += OpenButton_Click;

            // Add all controls to the form
            this.Controls.Add(titleLabel);
            this.Controls.Add(subtitleLabel);
            this.Controls.Add(openButton);
        }

        // Handle Open Image button click - Opens file dialog and creates processing window
        private void OpenButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // Set file filter to only show image files
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Select an Image";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Load the selected image
                        Bitmap originalImage = new Bitmap(ofd.FileName);
                        // Create and show the image processor window
                        ImageProcessorForm processorForm = new ImageProcessorForm(originalImage);
                        processorForm.Show();
                        // Hide the main form (but don't close it)
                        this.Hide();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Application entry point
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    // =====================================================================
    // IMAGE PROCESSOR FORM - Main processing window
    // Shows side-by-side comparison of synchronous vs asynchronous processing
    // =====================================================================
    public class ImageProcessorForm : Form
    {
        // UI Elements - Panels
        private Panel leftPanel;   // Container for sync side
        private Panel rightPanel;  // Container for async side

        // UI Elements - Picture boxes (display the images)
        private PictureBox leftPictureBox;   // Displays sync processed image
        private PictureBox rightPictureBox;  // Displays async processed image

        // UI Elements - Buttons
        private Button stepButton;        // Process sync image once
        private Button startStopButton;   // Start/Stop async processing
        private Button uploadButton;      // Upload new image
        private Button leftResetButton;   // Reset sync image to original
        private Button rightResetButton;  // Reset async image to original

        // UI Elements - Labels
        private Label leftLabel;          // "SYNCHRONOUS" header
        private Label rightLabel;         // "ASYNCHRONOUS" header
        private Label leftDescLabel;      // Description for sync side
        private Label rightDescLabel;     // Description for async side
        private Label leftCounterLabel;   // Shows sync processing count
        private Label rightCounterLabel;  // Shows async processing count
        private Label speedLabel;         // Shows current async speed

        // UI Elements - Speed control
        private TrackBar speedSlider;     // Slider to control async speed

        // UI Elements - Context menus (right-click menus)
        private ContextMenuStrip leftImageMenu;   // Right-click menu for left image
        private ContextMenuStrip rightImageMenu;  // Right-click menu for right image

        // Image Data
        private Bitmap originalImage;  // Original unmodified image (kept for reset)
        private Bitmap leftImage;      // Current sync processed image
        private Bitmap rightImage;     // Current async processed image

        // Processing State
        private bool isProcessing = false;              // Is async processing currently running?
        private CancellationTokenSource cts;            // Used to cancel async processing
        private int leftCounter = 0;                    // Count of sync processing operations
        private int rightCounter = 0;                   // Count of async processing operations
        private int processingDelay = 100;              // Delay between async iterations (milliseconds)

        // Constructor - receives the image to process
        public ImageProcessorForm(Bitmap image)
        {
            // Store original and create working copies
            originalImage = new Bitmap(image);
            leftImage = new Bitmap(image);
            rightImage = new Bitmap(image);
            InitializeUI();
        }

        // Initialize all UI components for the processor window
        private void InitializeUI()
        {
            // Window settings
            this.Text = "Image Processor - Sync vs Async";
            this.Size = new Size(1100, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorTranslator.FromHtml("#0f172a"); // Dark blue background
            this.FormClosing += ImageProcessorForm_FormClosing;

            // ===== UPLOAD BUTTON (Top Center) =====
            uploadButton = new Button
            {
                Text = "Upload New Image",
                Size = new Size(160, 40),
                Location = new Point(470, 15), // Centered at top
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#3b82f6"), // Blue
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            uploadButton.FlatAppearance.BorderSize = 0;
            uploadButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2563eb");
            uploadButton.Click += UploadButton_Click;

            // ===== LEFT PANEL (Synchronous Side) =====
            leftPanel = new Panel
            {
                Location = new Point(30, 70),
                Size = new Size(500, 740),
                BackColor = ColorTranslator.FromHtml("#1e293b"), // Dark gray
                BorderStyle = BorderStyle.None
            };
            // Draw custom border with red accent on top
            leftPanel.Paint += (s, e) => DrawPanelBorder(e.Graphics, leftPanel, "#ef4444");

            // ===== RIGHT PANEL (Asynchronous Side) =====
            rightPanel = new Panel
            {
                Location = new Point(560, 70),
                Size = new Size(500, 740),
                BackColor = ColorTranslator.FromHtml("#1e293b"), // Dark gray
                BorderStyle = BorderStyle.None
            };
            // Draw custom border with green accent on top
            rightPanel.Paint += (s, e) => DrawPanelBorder(e.Graphics, rightPanel, "#10b981");

            // ===== LEFT SIDE LABELS =====
            // Header label
            leftLabel = new Label
            {
                Text = "SYNCHRONOUS",
                Location = new Point(20, 20),
                Size = new Size(460, 35),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#fca5a5"), // Light red
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Description label
            leftDescLabel = new Label
            {
                Text = "Click Step to process once",
                Location = new Point(20, 55),
                Size = new Size(460, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = ColorTranslator.FromHtml("#94a3b8"), // Gray
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // ===== RIGHT SIDE LABELS =====
            // Header label
            rightLabel = new Label
            {
                Text = "ASYNCHRONOUS",
                Location = new Point(20, 20),
                Size = new Size(460, 35),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#6ee7b7"), // Light green
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Description label
            rightDescLabel = new Label
            {
                Text = "Click Start to process continuously",
                Location = new Point(20, 55),
                Size = new Size(460, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = ColorTranslator.FromHtml("#94a3b8"), // Gray
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // ===== LEFT PICTURE BOX (Sync Image Display) =====
            leftPictureBox = new PictureBox
            {
                Location = new Point(20, 90),
                Size = new Size(460, 450),
                SizeMode = PictureBoxSizeMode.Zoom, // Auto-scale image to fit
                BorderStyle = BorderStyle.None,
                Image = leftImage,
                BackColor = ColorTranslator.FromHtml("#0f172a")
            };
            // Add right-click context menu with "Save Image" option
            leftImageMenu = new ContextMenuStrip();
            leftImageMenu.Items.Add("Save Image", null, (s, e) => SaveImage(leftImage));
            leftPictureBox.ContextMenuStrip = leftImageMenu;

            // ===== RIGHT PICTURE BOX (Async Image Display) =====
            rightPictureBox = new PictureBox
            {
                Location = new Point(20, 90),
                Size = new Size(460, 450),
                SizeMode = PictureBoxSizeMode.Zoom, // Auto-scale image to fit
                BorderStyle = BorderStyle.None,
                Image = rightImage,
                BackColor = ColorTranslator.FromHtml("#0f172a")
            };
            // Add right-click context menu with "Save Image" option
            rightImageMenu = new ContextMenuStrip();
            rightImageMenu.Items.Add("Save Image", null, (s, e) => SaveImage(rightImage));
            rightPictureBox.ContextMenuStrip = rightImageMenu;

            // ===== PROCESSING COUNTERS =====
            // Left counter - shows how many times sync has processed
            leftCounterLabel = new Label
            {
                Text = "Processed: 0 times",
                Location = new Point(20, 550),
                Size = new Size(460, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#fca5a5"), // Light red
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Right counter - shows how many times async has processed
            rightCounterLabel = new Label
            {
                Text = "Processed: 0 times",
                Location = new Point(20, 550),
                Size = new Size(460, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#6ee7b7"), // Light green
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // ===== SPEED CONTROL (Async Side Only) =====
            // Label showing current speed
            speedLabel = new Label
            {
                Text = "Speed: Fast (100ms)",
                Location = new Point(20, 635),
                Size = new Size(460, 20),
                Font = new Font("Segoe UI", 9),
                ForeColor = ColorTranslator.FromHtml("#94a3b8"), // Gray
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Slider to control async processing speed (1-5 scale)
            speedSlider = new TrackBar
            {
                Location = new Point(130, 655),
                Size = new Size(240, 45),
                Minimum = 1,           // Slowest
                Maximum = 5,           // Fastest
                Value = 3,             // Default: Fast
                TickFrequency = 1,
                BackColor = ColorTranslator.FromHtml("#1e293b")
            };
            speedSlider.ValueChanged += SpeedSlider_ValueChanged;

            // ===== RESET BUTTONS =====
            // Left reset button - resets sync image to original
            leftResetButton = new Button
            {
                Text = "Reset",
                Location = new Point(280, 590),
                Size = new Size(100, 35),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#64748b"), // Gray
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            leftResetButton.FlatAppearance.BorderSize = 0;
            leftResetButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#475569");
            leftResetButton.Click += (s, e) => ResetImage(true); // true = left side

            // Right reset button - resets async image to original
            rightResetButton = new Button
            {
                Text = "Reset",
                Location = new Point(280, 590),
                Size = new Size(100, 35),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#64748b"), // Gray
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            rightResetButton.FlatAppearance.BorderSize = 0;
            rightResetButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#475569");
            rightResetButton.Click += (s, e) => ResetImage(false); // false = right side

            // ===== PROCESSING BUTTONS =====
            // Step button - process sync image once (blocks UI)
            stepButton = new Button
            {
                Text = "Step",
                Location = new Point(120, 590),
                Size = new Size(140, 35),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#ef4444"), // Red
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            stepButton.FlatAppearance.BorderSize = 0;
            stepButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#dc2626");
            stepButton.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#b91c1c");
            stepButton.Click += StepButton_Click;

            // Start/Stop button - start/stop async processing (non-blocking)
            startStopButton = new Button
            {
                Text = "Start",
                Location = new Point(120, 590),
                Size = new Size(140, 35),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#10b981"), // Green
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            startStopButton.FlatAppearance.BorderSize = 0;
            startStopButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#059669");
            startStopButton.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#047857");
            startStopButton.Click += StartStopButton_Click;

            // ===== ADD ALL CONTROLS TO PANELS =====
            // Add controls to left panel (sync side)
            leftPanel.Controls.Add(leftLabel);
            leftPanel.Controls.Add(leftDescLabel);
            leftPanel.Controls.Add(leftPictureBox);
            leftPanel.Controls.Add(leftCounterLabel);
            leftPanel.Controls.Add(stepButton);
            leftPanel.Controls.Add(leftResetButton);

            // Add controls to right panel (async side)
            rightPanel.Controls.Add(rightLabel);
            rightPanel.Controls.Add(rightDescLabel);
            rightPanel.Controls.Add(rightPictureBox);
            rightPanel.Controls.Add(rightCounterLabel);
            rightPanel.Controls.Add(speedLabel);
            rightPanel.Controls.Add(speedSlider);
            rightPanel.Controls.Add(startStopButton);
            rightPanel.Controls.Add(rightResetButton);

            // Add panels and upload button to main form
            this.Controls.Add(uploadButton);
            this.Controls.Add(leftPanel);
            this.Controls.Add(rightPanel);
        }

        // Draw custom panel border with colored accent bar on top
        private void DrawPanelBorder(Graphics g, Panel panel, string accentColor)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias; // Smooth edges

            // Draw colored accent bar on top (4 pixels high)
            using (SolidBrush brush = new SolidBrush(ColorTranslator.FromHtml(accentColor)))
            {
                g.FillRectangle(brush, 0, 0, panel.Width, 4);
            }

            // Draw subtle border around entire panel
            using (Pen pen = new Pen(ColorTranslator.FromHtml("#334155"), 1))
            {
                g.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }

        // Save image to file (called from right-click context menu)
        private void SaveImage(Bitmap image)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                // Set file type options
                sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp";
                sfd.Title = "Save Processed Image";
                sfd.FileName = "processed_image";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Determine format based on user selection
                        ImageFormat format = ImageFormat.Png;
                        if (sfd.FilterIndex == 2) format = ImageFormat.Jpeg;
                        else if (sfd.FilterIndex == 3) format = ImageFormat.Bmp;

                        // Save the image
                        image.Save(sfd.FileName, format);
                        MessageBox.Show("Image saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Reset image to original state
        // isLeft: true = reset left (sync), false = reset right (async)
        private void ResetImage(bool isLeft)
        {
            if (isLeft)
            {
                // Reset left (sync) side
                leftImage?.Dispose();                      // Clean up old image
                leftImage = new Bitmap(originalImage);     // Create fresh copy from original
                leftPictureBox.Image = leftImage;          // Update display
                leftPictureBox.Refresh();                  // Force redraw
                leftCounter = 0;                           // Reset counter
                leftCounterLabel.Text = "Processed: 0 times";
            }
            else
            {
                // Reset right (async) side
                // First, stop async processing if it's running
                if (isProcessing)
                {
                    isProcessing = false;
                    startStopButton.Text = "Start";
                    startStopButton.BackColor = ColorTranslator.FromHtml("#10b981");
                    cts?.Cancel(); // Cancel the async task
                }

                rightImage?.Dispose();                     // Clean up old image
                rightImage = new Bitmap(originalImage);    // Create fresh copy from original
                rightPictureBox.Image = rightImage;        // Update display
                rightPictureBox.Refresh();                 // Force redraw
                rightCounter = 0;                          // Reset counter
                rightCounterLabel.Text = "Processed: 0 times";
            }
        }

        // Upload new image button click handler
        private void UploadButton_Click(object sender, EventArgs e)
        {
            // Stop async processing if running
            if (isProcessing)
            {
                isProcessing = false;
                startStopButton.Text = "Start";
                startStopButton.BackColor = ColorTranslator.FromHtml("#10b981");
                cts?.Cancel();
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Select an Image";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Dispose old images to free memory
                        originalImage?.Dispose();
                        leftImage?.Dispose();
                        rightImage?.Dispose();

                        // Load new image and create working copies
                        originalImage = new Bitmap(ofd.FileName);
                        leftImage = new Bitmap(originalImage);
                        rightImage = new Bitmap(originalImage);

                        // Reset counters
                        leftCounter = 0;
                        rightCounter = 0;
                        leftCounterLabel.Text = "Processed: 0 times";
                        rightCounterLabel.Text = "Processed: 0 times";

                        // Update display
                        leftPictureBox.Image = leftImage;
                        rightPictureBox.Image = rightImage;
                        leftPictureBox.Refresh();
                        rightPictureBox.Refresh();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Speed slider value changed - update async processing delay
        private void SpeedSlider_ValueChanged(object sender, EventArgs e)
        {
            // Map slider position (1-5) to delay in milliseconds
            switch (speedSlider.Value)
            {
                case 1:
                    processingDelay = 500; // Very slow
                    speedLabel.Text = "Speed: Very Slow (500ms)";
                    break;
                case 2:
                    processingDelay = 300; // Slow
                    speedLabel.Text = "Speed: Slow (300ms)";
                    break;
                case 3:
                    processingDelay = 100; // Fast (default)
                    speedLabel.Text = "Speed: Fast (100ms)";
                    break;
                case 4:
                    processingDelay = 50; // Very fast
                    speedLabel.Text = "Speed: Very Fast (50ms)";
                    break;
                case 5:
                    processingDelay = 10; // Ultra fast
                    speedLabel.Text = "Speed: Ultra Fast (10ms)";
                    break;
            }
        }

        // Step button click - SYNCHRONOUS processing (blocks UI)
        private void StepButton_Click(object sender, EventArgs e)
        {
            // Process image synchronously (this will freeze the UI temporarily)
            ProcessImageSync(leftImage);

            // Update display
            leftPictureBox.Image = leftImage;
            leftPictureBox.Refresh();

            // Increment and update counter
            leftCounter++;
            leftCounterLabel.Text = $"Processed: {leftCounter} times";
        }

        // Start/Stop button click - ASYNCHRONOUS processing (non-blocking)
        private async void StartStopButton_Click(object sender, EventArgs e)
        {
            if (!isProcessing)
            {
                // START async processing
                isProcessing = true;
                startStopButton.Text = "Stop";
                startStopButton.BackColor = ColorTranslator.FromHtml("#f59e0b"); // Change to orange
                startStopButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#d97706");
                cts = new CancellationTokenSource(); // Create cancellation token

                try
                {
                    // Start async processing loop (UI stays responsive)
                    await ProcessImageContinuouslyAsync(cts.Token);
                }
                catch (OperationCanceledException)
                {
                    // Normal cancellation - user clicked Stop
                }
            }
            else
            {
                // STOP async processing
                isProcessing = false;
                startStopButton.Text = "Start";
                startStopButton.BackColor = ColorTranslator.FromHtml("#10b981"); // Change back to green
                startStopButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#059669");
                cts?.Cancel(); // Send cancellation signal
            }
        }

        // Core image processing function - applies color shift effect
        // This is the same for both sync and async, but called differently
        private void ProcessImageSync(Bitmap image)
        {
            // Lock bitmap data for direct pixel manipulation (faster than GetPixel/SetPixel)
            Rectangle rect = new Rectangle(0, 0, image.Width, image.Height);
            BitmapData bmpData = image.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);

            unsafe // Use unsafe code for pointer access (much faster)
            {
                byte* ptr = (byte*)bmpData.Scan0; // Get pointer to first pixel
                int bytes = Math.Abs(bmpData.Stride) * image.Height; // Total bytes in image

                // Process each pixel (3 bytes per pixel: Blue, Green, Red)
                for (int i = 0; i < bytes; i += 3)
                {
                    if (i + 2 < bytes)
                    {
                        // Read current pixel values
                        byte blue = ptr[i];
                        byte green = ptr[i + 1];
                        byte red = ptr[i + 2];

                        // Apply color shift effect (rotate RGB channels with offsets)
                        // This creates a continuous color cycling effect
                        ptr[i] = (byte)((red + 50) % 256);      // New Blue = Old Red + 50
                        ptr[i + 1] = (byte)((blue + 100) % 256);  // New Green = Old Blue + 100
                        ptr[i + 2] = (byte)((green + 150) % 256); // New Red = Old Green + 150
                    }
                }
            }

            // Unlock bitmap data (must always unlock after locking)
            image.UnlockBits(bmpData);
        }

        // Asynchronous processing loop - runs continuously until cancelled
        private async Task ProcessImageContinuouslyAsync(CancellationToken ct)
        {
            // Loop until cancellation is requested
            while (!ct.IsCancellationRequested)
            {
                // Run processing on background thread (keeps UI responsive)
                await Task.Run(() => ProcessImageSync(rightImage), ct);

                // Check again if cancellation was requested
                if (!ct.IsCancellationRequested)
                {
                    // Update display
                    rightPictureBox.Image = rightImage;
                    rightPictureBox.Refresh();

                    // Increment and update counter
                    rightCounter++;
                    rightCounterLabel.Text = $"Processed: {rightCounter} times";

                    // Wait before next iteration (delay controlled by speed slider)
                    await Task.Delay(processingDelay, ct);
                }
            }
        }

        // Clean up when form is closing
        private void ImageProcessorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Stop async processing
            isProcessing = false;
            cts?.Cancel();

            // Dispose all images to free memory
            originalImage?.Dispose();
            leftImage?.Dispose();
            rightImage?.Dispose();

            // Exit entire application
            Application.Exit();
        }
    }
}
