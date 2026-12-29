using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LaserMarker
{
    public partial class MainForm : Form
    {
        // Win32 API
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out Point lpPoint);
        private const int HOTKEY_ID = 1;
        private const int VK_LBUTTON = 0x01;
        private const int VK_RBUTTON = 0x02;
        private const int VK_CONTROL = 0x11;

        private Settings settings = null!;
        private LaserStroke? currentLeftStroke;
        private LaserStroke? currentRightStroke;
        private StrokeOverlayWindow? currentLeftWindow;
        private StrokeOverlayWindow? currentRightWindow;
        private List<StrokeOverlayWindow> strokeWindows = new List<StrokeOverlayWindow>();
        private CursorOverlayWindow? cursorOverlay;
        private System.Windows.Forms.Timer ctrlCheckTimer = null!;
        private System.Windows.Forms.Timer mouseTrackTimer = null!;
        private bool isEnabled = false;
        private bool isCtrlPressed = false;
        private bool isLeftMouseButtonPressed = false;
        private bool isRightMouseButtonPressed = false;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            settings = Settings.Load();

            ShowInTaskbar = false;
            Visible = false;

            // Ctrl押下チェックタイマー
            ctrlCheckTimer = new System.Windows.Forms.Timer { Interval = settings.CtrlCheckInterval };
            ctrlCheckTimer.Tick += CheckCtrlState;

            // マウス位置追跡タイマー（グローバルマウス位置を取得）
            mouseTrackTimer = new System.Windows.Forms.Timer { Interval = settings.MouseTrackInterval };
            mouseTrackTimer.Tick += TrackMousePosition;

            // カーソル円オーバーレイウィンドウを作成
            cursorOverlay = new CursorOverlayWindow(settings);
            cursorOverlay.Show();
            cursorOverlay.Visible = false;

            // ホットキー登録
            RegisterHotkeyFromSettings();
        }

        private void RegisterHotkeyFromSettings()
        {
            if (!RegisterHotKey(Handle, HOTKEY_ID, settings.HotkeyModifiers, settings.HotkeyKey))
            {
                MessageBox.Show($"ホットキー {settings.GetHotkeyDisplayString()} の登録に失敗しました。\n他のアプリケーションが使用している可能性があります。",
                    "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void openSettingsFrom_Click(object sender, EventArgs e)
        {
            using (var settingsForm = new SettingsForm(settings))
            {
                if (settingsForm.ShowDialog() == DialogResult.OK)
                {
                    UnregisterHotKey(Handle, HOTKEY_ID);
                    settings = settingsForm.GetSettings();
                    settings.Save();
                    RegisterHotkeyFromSettings();
                    cursorOverlay?.UpdateSettings(settings);
                    ctrlCheckTimer.Interval = settings.CtrlCheckInterval;
                    mouseTrackTimer.Interval = settings.MouseTrackInterval;
                }
            }
        }

        private void exitApplication_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_HOTKEY = 0x0312;
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                ToggleMarker();
            }
            base.WndProc(ref m);
        }

        private void ToggleMarker()
        {
            if (isEnabled)
                DisableMarker();
            else
                EnableMarker();
        }

        private void EnableMarker()
        {
            isEnabled = true;
            ctrlCheckTimer.Start();
            mouseTrackTimer.Start();
            if (cursorOverlay != null)
            {
                cursorOverlay.UpdateSettings(settings);
                cursorOverlay.Visible = true;
            }
            toggleMarkerStatus.Checked = true;
        }

        private void DisableMarker()
        {
            isEnabled = false;
            ctrlCheckTimer.Stop();
            mouseTrackTimer.Stop();
            CloseCurrentWindows();
            CloseAllStrokeWindows();
            currentLeftStroke = null;
            currentRightStroke = null;
            if (cursorOverlay != null)
                cursorOverlay.Visible = false;
            toggleMarkerStatus.Checked = false;
        }

        private void CheckCtrlState(object? sender, EventArgs e)
        {
            if (!isEnabled) return;

            bool ctrlNowPressed = (GetAsyncKeyState(VK_CONTROL) & 0x8000) != 0;

            if (ctrlNowPressed != isCtrlPressed)
            {
                isCtrlPressed = ctrlNowPressed;

                if (isCtrlPressed)
                {
                    FinishCurrentLeft();
                    FinishCurrentRight();
                    if (cursorOverlay != null)
                        cursorOverlay.Visible = false;
                }
                else
                {
                    if (cursorOverlay != null)
                        cursorOverlay.Visible = true;
                }
            }
        }

        private void TrackMousePosition(object? sender, EventArgs e)
        {
            if (!isEnabled) return;

            if (GetCursorPos(out Point globalPos))
            {
                if (!isCtrlPressed)
                    cursorOverlay?.MoveTo(globalPos);

                bool leftButtonPressed = (GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0;
                bool rightButtonPressed = (GetAsyncKeyState(VK_RBUTTON) & 0x8000) != 0;

                // Ctrlキー
                if (isCtrlPressed)
                {
                    FinishCurrentLeft();
                    FinishCurrentRight();
                    isLeftMouseButtonPressed = false;
                    isRightMouseButtonPressed = false;
                    return;
                }

                // 左クリック
                if (leftButtonPressed && !isLeftMouseButtonPressed)
                {
                    ResetAllFadeTimers();
                    Color markerColor = settings.GetLeftMarkerColor();
                    currentLeftStroke = new LaserStroke(markerColor, settings.MarkerAlpha, settings.MarkerSize, settings.FadeDelayMs, settings.FadeDurationMs);
                    currentLeftStroke.AddPoint(globalPos);
                    currentLeftWindow = new StrokeOverlayWindow(currentLeftStroke, Point.Empty, ControlPaint.Light(markerColor, 0.5f));
                    currentLeftWindow.Show();
                    isLeftMouseButtonPressed = true;
                }
                else if (leftButtonPressed && isLeftMouseButtonPressed && currentLeftStroke != null)
                {
                    ResetAllFadeTimers();
                    currentLeftStroke.AddPoint(globalPos);
                    currentLeftStroke.ResetFadeTimer();
                    currentLeftWindow?.UpdateBoundsAndRedraw();
                }
                else if (!leftButtonPressed && isLeftMouseButtonPressed)
                {
                    if (currentLeftStroke != null)
                    {
                        currentLeftStroke.ResetFadeTimer();
                        FinishCurrentLeft();
                    }
                    isLeftMouseButtonPressed = false;
                }

                // 右クリック
                if (rightButtonPressed && !isRightMouseButtonPressed)
                {
                    ResetAllFadeTimers();
                    Color markerColor = settings.GetRightMarkerColor();
                    currentRightStroke = new LaserStroke(markerColor, settings.MarkerAlpha, settings.MarkerSize, settings.FadeDelayMs, settings.FadeDurationMs);
                    currentRightStroke.AddPoint(globalPos);
                    currentRightWindow = new StrokeOverlayWindow(currentRightStroke, Point.Empty, ControlPaint.Light(markerColor, 0.5f));
                    currentRightWindow.Show();
                    isRightMouseButtonPressed = true;
                }
                else if (rightButtonPressed && isRightMouseButtonPressed && currentRightStroke != null)
                {
                    ResetAllFadeTimers();
                    currentRightStroke.AddPoint(globalPos);
                    currentRightStroke.ResetFadeTimer();
                    currentRightWindow?.UpdateBoundsAndRedraw();
                }
                else if (!rightButtonPressed && isRightMouseButtonPressed)
                {
                    if (currentRightStroke != null)
                    {
                        currentRightStroke.ResetFadeTimer();
                        FinishCurrentRight();
                    }
                    isRightMouseButtonPressed = false;
                }
            }
        }

        private void FinishCurrentLeft()
        {
            if (currentLeftWindow != null)
            {
                strokeWindows.Add(currentLeftWindow);
                currentLeftWindow = null;
            }
            currentLeftStroke = null;
        }

        private void FinishCurrentRight()
        {
            if (currentRightWindow != null)
            {
                strokeWindows.Add(currentRightWindow);
                currentRightWindow = null;
            }
            currentRightStroke = null;
        }

        private void CloseCurrentWindows()
        {
            if (currentLeftWindow != null && !currentLeftWindow.IsDisposed)
            {
                currentLeftWindow.Close();
                currentLeftWindow.Dispose();
            }
            currentLeftWindow = null;
            if (currentRightWindow != null && !currentRightWindow.IsDisposed)
            {
                currentRightWindow.Close();
                currentRightWindow.Dispose();
            }
            currentRightWindow = null;
        }

        private void ResetAllFadeTimers()
        {
            if (settings.FadePerStroke) return;
            for (int i = strokeWindows.Count - 1; i >= 0; i--)
            {
                if (strokeWindows[i].IsDisposed)
                    strokeWindows.RemoveAt(i);
                else
                    strokeWindows[i].Stroke.ResetFadeTimer();
            }
        }

        private void CloseAllStrokeWindows()
        {
            foreach (var w in strokeWindows)
            {
                if (!w.IsDisposed) { w.Close(); w.Dispose(); }
            }
            strokeWindows.Clear();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            CloseCurrentWindows();
            CloseAllStrokeWindows();
            cursorOverlay?.Close();
            UnregisterHotKey(Handle, HOTKEY_ID);
            notifyIcon?.Dispose();
            base.OnFormClosing(e);
        }

        private void toggleMarkerStatus_Click(object sender, EventArgs e)
        {
            if (toggleMarkerStatus.Checked)
            {
                EnableMarker();
            }
            else
            {
                DisableMarker();
            }
        }
    }
}
