using System;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotovnistScreensaver
{
    public sealed class ScreenSaverForm : Form
    {
        private readonly Label dateTimeLabel;
        private readonly Label statusLabel;
        private readonly Label weatherLabel;
        private readonly Timer clockTimer;
        private readonly Timer moveTimer;
        private readonly Timer weatherTimer;
        private readonly Random random = new Random();
        private readonly WeatherService weatherService = new WeatherService();

        private Point initialMousePosition;
        private bool initialMousePositionCaptured;
        private bool weatherUpdateInProgress;

        public ScreenSaverForm()
        {
            BackColor = Color.Black;
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            ShowInTaskbar = false;
            KeyPreview = true;
            Cursor.Hide();

            dateTimeLabel = CreateLabel(34f, FontStyle.Regular);
            statusLabel = CreateLabel(44f, FontStyle.Bold);
            weatherLabel = CreateLabel(26f, FontStyle.Regular);

            statusLabel.Text = "ГОТОВНІСТЬ # 1";
            weatherLabel.Text = "Боровики: завантаження погоди…";

            Controls.Add(dateTimeLabel);
            Controls.Add(statusLabel);
            Controls.Add(weatherLabel);

            clockTimer = new Timer { Interval = 1000 };
            clockTimer.Tick += (_, __) => UpdateClock();

            moveTimer = new Timer { Interval = 30000 };
            moveTimer.Tick += (_, __) => PositionText(true);

            weatherTimer = new Timer { Interval = 20 * 60 * 1000 };
            weatherTimer.Tick += async (_, __) => await UpdateWeatherAsync();

            Load += async (_, __) =>
            {
                UpdateClock();
                PositionText(false);
                clockTimer.Start();
                moveTimer.Start();
                weatherTimer.Start();
                await UpdateWeatherAsync();
            };

            Resize += (_, __) => PositionText(false);
            KeyDown += (_, __) => CloseSaver();
            MouseDown += (_, __) => CloseSaver();
            MouseMove += OnMouseMove;
        }

        private static Label CreateLabel(float size, FontStyle style)
        {
            return new Label
            {
                AutoSize = true,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", size, style, GraphicsUnit.Point),
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private void UpdateClock()
        {
            dateTimeLabel.Text = DateTime.Now.ToString(
                "dd.MM.yyyy  HH:mm:ss",
                CultureInfo.GetCultureInfo("uk-UA"));
            PositionText(false);
        }

        private async Task UpdateWeatherAsync()
        {
            if (weatherUpdateInProgress)
                return;

            weatherUpdateInProgress = true;
            try
            {
                weatherLabel.Text = await weatherService.GetWeatherAsync();
            }
            catch
            {
                weatherLabel.Text = "Боровики: немає зв’язку з погодним сервісом";
            }
            finally
            {
                weatherUpdateInProgress = false;
                PositionText(false);
            }
        }

        private void PositionText(bool randomize)
        {
            const int gap1 = 22;
            const int gap2 = 30;

            int totalHeight =
                dateTimeLabel.Height + gap1 +
                statusLabel.Height + gap2 +
                weatherLabel.Height;

            int centerX = ClientSize.Width / 2;
            int top = Math.Max(20, (ClientSize.Height - totalHeight) / 2);

            if (randomize && ClientSize.Width > 700 && ClientSize.Height > 400)
            {
                centerX += random.Next(-120, 121);
                top += random.Next(-80, 81);
            }

            dateTimeLabel.Left = centerX - dateTimeLabel.Width / 2;
            dateTimeLabel.Top = top;

            statusLabel.Left = centerX - statusLabel.Width / 2;
            statusLabel.Top = dateTimeLabel.Bottom + gap1;

            weatherLabel.Left = centerX - weatherLabel.Width / 2;
            weatherLabel.Top = statusLabel.Bottom + gap2;
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (!initialMousePositionCaptured)
            {
                initialMousePosition = e.Location;
                initialMousePositionCaptured = true;
                return;
            }

            if (Math.Abs(e.X - initialMousePosition.X) > 8 ||
                Math.Abs(e.Y - initialMousePosition.Y) > 8)
                CloseSaver();
        }

        private void CloseSaver()
        {
            Cursor.Show();
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            clockTimer.Stop();
            moveTimer.Stop();
            weatherTimer.Stop();
            Cursor.Show();
            base.OnFormClosed(e);
        }
    }
}