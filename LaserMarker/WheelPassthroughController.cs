using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LaserMarker
{
    internal class WheelPassthroughController
    {
        private readonly IntPtr _hwnd;
        private readonly System.Windows.Forms.Timer _restoreTimer;

        public int HoldMs { get; set; } = 60;
        public Func<bool> IsEnabled { get; set; } = () => true;

        private bool _transparentActive = false;
        private int _savedExStyle = 0;

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WM_MOUSEWHEEL = 0x020A;
        private const int WM_MOUSEHWHEEL = 0x020E;

        private const uint SWP_NOSIZE       = 0x0001;
        private const uint SWP_NOMOVE       = 0x0002;
        private const uint SWP_NOZORDER     = 0x0004;
        private const uint SWP_NOACTIVATE   = 0x0010;
        private const uint SWP_FRAMECHANGED = 0x0020;

        public WheelPassthroughController(IntPtr hwnd)
        {
            _hwnd = hwnd;
            _restoreTimer = new System.Windows.Forms.Timer();
            _restoreTimer.Tick += (_, __) => Restore();
        }

        public void Dispose()
        {
            Restore();
            _restoreTimer.Dispose();
        }

        /// <summary>
        /// WndProc から呼ぶ。処理したら true（= Form側は return）を返す。
        /// </summary>
        public bool TryHandleMessage(int msg)
        {
            if (!IsEnabled()) return false;

            // ホイールだけ透過したい
            if (msg == WM_MOUSEWHEEL || msg == WM_MOUSEHWHEEL)
            {
                ActivateTransparentTemporarily();
                return true; // 今回のホイールは捨てる（次から背後へ）
            }

            return false;
        }

        private void ActivateTransparentTemporarily()
        {
            if (!_transparentActive)
            {
                _savedExStyle = GetWindowLong(_hwnd, GWL_EXSTYLE);
                SetWindowLong(_hwnd, GWL_EXSTYLE, _savedExStyle | WS_EX_TRANSPARENT);
                SetWindowPos(_hwnd, IntPtr.Zero, 0, 0, 0, 0,
                    SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED);

                _transparentActive = true;
            }

            // 連続ホイールで延長
            _restoreTimer.Stop();
            _restoreTimer.Interval = Math.Max(10, HoldMs);
            _restoreTimer.Start();
        }

        private void Restore()
        {
            _restoreTimer.Stop();

            if (_transparentActive)
            {
                SetWindowLong(_hwnd, GWL_EXSTYLE, _savedExStyle);
                SetWindowPos(_hwnd, IntPtr.Zero, 0, 0, 0, 0,
                    SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED);

                _transparentActive = false;
            }
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(
            IntPtr hWnd, IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy, uint uFlags);
    }

}
