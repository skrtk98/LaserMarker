using System.Runtime.InteropServices;

namespace LaserMarker
{
    public class StrokeOverlayWindow : Form
    {
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        private static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const int WS_EX_LAYERED = 0x80000;
        private const int WS_EX_TRANSPARENT = 0x20;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const uint LWA_COLORKEY = 0x00000001;
        private const uint LWA_ALPHA = 0x00000002;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOZORDER = 0x0004;

        private readonly LaserStroke stroke;
        private readonly Point screenOffset;
        private Rectangle strokeBounds;
        private byte currentAlpha = 255;
        private System.Windows.Forms.Timer? fadeTimer;

        public LaserStroke Stroke => stroke;

        public StrokeOverlayWindow(LaserStroke stroke, Point screenOffset, Color TransparentKey)
        {
            this.stroke = stroke;
            this.screenOffset = screenOffset;
            this.strokeBounds = stroke.GetBounds();

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = TransparentKey;
            DoubleBuffered = true;
            var screenBounds = new Rectangle(
                strokeBounds.X + screenOffset.X,
                strokeBounds.Y + screenOffset.Y,
                strokeBounds.Width, strokeBounds.Height);
            Bounds = screenBounds;

            fadeTimer = new System.Windows.Forms.Timer { Interval = 10 };
            fadeTimer.Tick += FadeTimer_Tick;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyAlpha(stroke.GetEffectiveAlpha());
            SetWindowPos(Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOSIZE | SWP_NOACTIVATE | SWP_NOMOVE);
            fadeTimer?.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var offset = new Point(-strokeBounds.X, -strokeBounds.Y);
            stroke.DrawWithOffset(e.Graphics, offset);
        }

        public void UpdateBoundsAndRedraw()
        {
            var newBounds = stroke.GetBounds();
            if (newBounds != strokeBounds)
            {
                strokeBounds = newBounds;
                SetWindowPos(Handle, IntPtr.Zero,
                    strokeBounds.X + screenOffset.X,
                    strokeBounds.Y + screenOffset.Y,
                    strokeBounds.Width, strokeBounds.Height,
                    SWP_NOACTIVATE | SWP_NOZORDER);
            }
            Invalidate();
        }

        public void SetAlpha(byte alpha)
        {
            if (alpha == currentAlpha) return;
            currentAlpha = alpha;
            ApplyAlpha(alpha);
        }

        private void ApplyAlpha(byte alpha)
        {
            uint colorKey = ((uint)BackColor.R) | (((uint)BackColor.G) << 8) | (((uint)BackColor.B) << 16);
            SetLayeredWindowAttributes(Handle, colorKey, alpha, LWA_COLORKEY | LWA_ALPHA);
        }

        private void FadeTimer_Tick(object? sender, EventArgs e)
        {
            if (IsDisposed) return;
            byte alpha = stroke.GetEffectiveAlpha();
            if (alpha == 0 || stroke.IsExpired)
            {
                fadeTimer?.Stop();
                fadeTimer?.Dispose();
                fadeTimer = null;
                Close();
                Dispose();
                return;
            }
            SetAlpha(alpha);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            fadeTimer?.Stop();
            fadeTimer?.Dispose();
            fadeTimer = null;
            base.OnFormClosing(e);
        }

        protected override bool ShowWithoutActivation => true;
    }
}
