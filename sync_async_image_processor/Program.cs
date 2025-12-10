using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sync_async_image_processor
{
    public class MainForm : Form
    {
        private Button openButton;
        private Label titleLabel;

        public MainForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Image Processor";
            this.Size = new Size(500, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorTranslator.FromHtml("#1e1e1e");
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            titleLabel = new Label
            {
                Text = "Sync vs Async Image Processor",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#e0e0e0"),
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
                ForeColor = ColorTranslator.FromHtml("#a0a0a0"),
                AutoSize = false,
                Size = new Size(460, 30),
                Location = new Point(20, 90),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Open Button with modern styling
            openButton = new Button
            {
                Text = "Open Image",
                Size = new Size(180, 50),
                Location = new Point((this.ClientSize.Width - 180) / 2, 150),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#007acc"),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            openButton.FlatAppearance.BorderSize = 0;
            openButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#005a9e");
            openButton.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#004578");
            openButton.Click += OpenButton_Click;

            this.Controls.Add(titleLabel);
            this.Controls.Add(subtitleLabel);
            this.Controls.Add(openButton);
        }

        private void OpenButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Select an Image";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Bitmap originalImage = new Bitmap(ofd.FileName);
                        ImageProcessorForm processorForm = new ImageProcessorForm(originalImage);
                        processorForm.Show();
                        this.Hide();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public class ImageProcessorForm : Form
    {
        private Panel leftPanel;
        private Panel rightPanel;
        private PictureBox leftPictureBox;
        private PictureBox rightPictureBox;
        private Button stepButton;
        private Button startStopButton;
        private Label leftLabel;
        private Label rightLabel;
        private Label leftDescLabel;
        private Label rightDescLabel;

        private Bitmap leftImage;
        private Bitmap rightImage;
        private bool isProcessing = false;
        private CancellationTokenSource cts;

        public ImageProcessorForm(Bitmap originalImage)
        {
            leftImage = new Bitmap(originalImage);
            rightImage = new Bitmap(originalImage);
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Image Processor - Sync vs Async";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorTranslator.FromHtml("#1e1e1e");
            this.FormClosing += ImageProcessorForm_FormClosing;

            // Left Panel
            leftPanel = new Panel
            {
                Location = new Point(30, 20),
                Size = new Size(500, 680),
                BackColor = ColorTranslator.FromHtml("#252526"),
                BorderStyle = BorderStyle.None
            };
            leftPanel.Paint += (s, e) => DrawRoundedPanel(e.Graphics, leftPanel);

            // Right Panel
            rightPanel = new Panel
            {
                Location = new Point(560, 20),
                Size = new Size(500, 680),
                BackColor = ColorTranslator.FromHtml("#252526"),
                BorderStyle = BorderStyle.None
            };
            rightPanel.Paint += (s, e) => DrawRoundedPanel(e.Graphics, rightPanel);

            // Left label
            leftLabel = new Label
            {
                Text = "SYNCHRONOUS",
                Location = new Point(20, 20),
                Size = new Size(460, 35),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#4ec9b0"),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Left description
            leftDescLabel = new Label
            {
                Text = "Click Step to process once",
                Location = new Point(20, 55),
                Size = new Size(460, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = ColorTranslator.FromHtml("#a0a0a0"),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Right label
            rightLabel = new Label
            {
                Text = "ASYNCHRONOUS",
                Location = new Point(20, 20),
                Size = new Size(460, 35),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#ce9178"),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Right description
            rightDescLabel = new Label
            {
                Text = "Click Start to process continuously",
                Location = new Point(20, 55),
                Size = new Size(460, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = ColorTranslator.FromHtml("#a0a0a0"),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // Left PictureBox
            leftPictureBox = new PictureBox
            {
                Location = new Point(20, 90),
                Size = new Size(460, 500),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.None,
                Image = leftImage,
                BackColor = ColorTranslator.FromHtml("#1e1e1e")
            };

            // Right PictureBox
            rightPictureBox = new PictureBox
            {
                Location = new Point(20, 90),
                Size = new Size(460, 500),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.None,
                Image = rightImage,
                BackColor = ColorTranslator.FromHtml("#1e1e1e")
            };

            // Step Button
            stepButton = new Button
            {
                Text = "Step",
                Location = new Point(180, 610),
                Size = new Size(140, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#4ec9b0"),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            stepButton.FlatAppearance.BorderSize = 0;
            stepButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#3da88f");
            stepButton.Click += StepButton_Click;

            // Start/Stop Button
            startStopButton = new Button
            {
                Text = "Start",
                Location = new Point(180, 610),
                Size = new Size(140, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = ColorTranslator.FromHtml("#ce9178"),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            startStopButton.FlatAppearance.BorderSize = 0;
            startStopButton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#b57a60");
            startStopButton.Click += StartStopButton_Click;

            leftPanel.Controls.Add(leftLabel);
            leftPanel.Controls.Add(leftDescLabel);
            leftPanel.Controls.Add(leftPictureBox);
            leftPanel.Controls.Add(stepButton);

            rightPanel.Controls.Add(rightLabel);
            rightPanel.Controls.Add(rightDescLabel);
            rightPanel.Controls.Add(rightPictureBox);
            rightPanel.Controls.Add(startStopButton);

            this.Controls.Add(leftPanel);
            this.Controls.Add(rightPanel);
        }

        private void DrawRoundedPanel(Graphics g, Panel panel)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(ColorTranslator.FromHtml("#3e3e42"), 2))
            {
                g.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }

        private void StepButton_Click(object sender, EventArgs e)
        {
            // Synchronous processing - blocks UI
            ProcessImageSync(leftImage);
            leftPictureBox.Image = leftImage;
            leftPictureBox.Refresh();
        }

        private async void StartStopButton_Click(object sender, EventArgs e)
        {
            if (!isProcessing)
            {
                // Start processing
                isProcessing = true;
                startStopButton.Text = "Stop";
                startStopButton.BackColor = ColorTranslator.FromHtml("#d16969");
                cts = new CancellationTokenSource();

                try
                {
                    await ProcessImageContinuouslyAsync(cts.Token);
                }
                catch (OperationCanceledException)
                {
                    // Processing was cancelled
                }
            }
            else
            {
                // Stop processing
                isProcessing = false;
                startStopButton.Text = "Start";
                startStopButton.BackColor = ColorTranslator.FromHtml("#ce9178");
                cts?.Cancel();
            }
        }

        private void ProcessImageSync(Bitmap image)
        {
            // Lock the bitmap's bits for direct pixel manipulation
            Rectangle rect = new Rectangle(0, 0, image.Width, image.Height);
            BitmapData bmpData = image.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);

            unsafe
            {
                byte* ptr = (byte*)bmpData.Scan0;
                int bytes = Math.Abs(bmpData.Stride) * image.Height;

                // Apply multiple pixel effects for more visible changes
                for (int i = 0; i < bytes; i += 3)
                {
                    if (i + 2 < bytes)
                    {
                        byte blue = ptr[i];
                        byte green = ptr[i + 1];
                        byte red = ptr[i + 2];

                        // Apply color shift and intensity change
                        ptr[i] = (byte)((red + 50) % 256);      // Blue channel
                        ptr[i + 1] = (byte)((blue + 100) % 256);  // Green channel
                        ptr[i + 2] = (byte)((green + 150) % 256); // Red channel
                    }
                }
            }

            image.UnlockBits(bmpData);
        }

        private async Task ProcessImageContinuouslyAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                await Task.Run(() => ProcessImageSync(rightImage), ct);

                if (!ct.IsCancellationRequested)
                {
                    rightPictureBox.Image = rightImage;
                    rightPictureBox.Refresh();
                    await Task.Delay(100, ct); // Small delay to see the effect
                }
            }
        }

        private void ImageProcessorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            isProcessing = false;
            cts?.Cancel();
            leftImage?.Dispose();
            rightImage?.Dispose();
            Application.Exit();
        }
    }
}
