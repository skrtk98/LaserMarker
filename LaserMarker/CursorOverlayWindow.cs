using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LaserMarker
{
    public class CursorOverlayWindow : Form
    {
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll")]
        private static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);
        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(Point point);
        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out Point lpPoint);


        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const int GWL_EXSTYLE       = -20;
        private const int WS_EX_LAYERED     = 0x80000;
        private const int WS_EX_TRANSPARENT = 0x20;
        private const int WS_EX_TOOLWINDOW  = 0x00000080;
        private const int WS_EX_NOACTIVATE  = 0x08000000;
        private const uint LWA_COLORKEY     = 0x00000001;
        private const uint SWP_NOSIZE       = 0x0001;
        private const uint SWP_NOMOVE       = 0x0002;
        private const uint SWP_NOZORDER     = 0x0004;
        private const uint SWP_NOACTIVATE   = 0x0010;

        private Color markerColor = Color.Red;
        private int markerAlpha = 255;
        private int diameter = 3;
        private int windowSize;
        private Settings settings;
        private WheelPassthroughController? _wheelPass;

        public CursorOverlayWindow(Settings settings)
        {
            this.settings = settings;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            DoubleBuffered = true;

            UpdateSettings(settings);
        }

        public void UpdateSettings(Settings settings)
        {
            this.settings = settings;
            markerColor = settings.GetLeftMarkerColor();
            BackColor = ControlPaint.Light(markerColor, 0.5f);
            markerAlpha = settings.MarkerAlpha;
            diameter = settings.MarkerSize;
            windowSize = Math.Max(diameter + 4, 8);
            Size = new Size(windowSize, windowSize);
            SetClickThrough(false);
            ApplyColorKey();
            Invalidate();
        }

        /// <summary>
        /// 背景色を透過色に設定する。背景色はマーカー色に連動するため、色の変更時にも呼ぶ。
        /// </summary>
        private void ApplyColorKey()
        {
            if (!IsHandleCreated) return;
            uint colorKey = ((uint)BackColor.R) | (((uint)BackColor.G) << 8) | (((uint)BackColor.B) << 16);
            SetLayeredWindowAttributes(Handle, colorKey, 0, LWA_COLORKEY);
        }

        public void SetClickThrough(bool enable)
        {
            if (!IsHandleCreated) return;
            int style = GetWindowLong(Handle, GWL_EXSTYLE);
            if (enable)
                SetWindowLong(Handle, GWL_EXSTYLE, style | WS_EX_TRANSPARENT);
            else
                SetWindowLong(Handle, GWL_EXSTYLE, style & ~WS_EX_TRANSPARENT);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= WS_EX_LAYERED | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                return cp;
            }
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            _wheelPass = new WheelPassthroughController(this.Handle)
            {
                IsEnabled = () => settings.PassThroughMouseScroll,
                HoldMs = 60
            };
        }
        protected override void OnHandleDestroyed(EventArgs e)
        {
            _wheelPass?.Dispose();
            base.OnHandleDestroyed(e);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyColorKey();
            SetWindowPos(Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOSIZE | SWP_NOACTIVATE | SWP_NOMOVE);
        }

        public void MoveTo(Point screenPos)
        {
            SetWindowPos(Handle, IntPtr.Zero,
                screenPos.X - windowSize / 2,
                screenPos.Y - windowSize / 2,
                0, 0,
                SWP_NOSIZE | SWP_NOACTIVATE | SWP_NOZORDER);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(Color.FromArgb(markerAlpha, markerColor)))
            {
                int offset = (windowSize - diameter) / 2;
                e.Graphics.FillEllipse(brush, offset, offset, diameter, diameter);
            }
        }
        protected override void WndProc(ref Message m)
        {
            if (_wheelPass != null && _wheelPass.TryHandleMessage(m.Msg))
                return;

            base.WndProc(ref m);
        }

        protected override bool ShowWithoutActivation => true;
    }
}
