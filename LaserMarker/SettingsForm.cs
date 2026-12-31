using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LaserMarker
{
    public partial class SettingsForm : Form
    {
        private Settings settings;

        private bool isCapturingHotkey = false;
        private uint capturedModifiers = 0;
        private uint capturedKey = 0;

        public SettingsForm(Settings settings)
        {
            // キャンセル時に変更を破棄できるよう、複製を編集する
            this.settings = settings.Clone();
            InitializeComponent();
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            updateSettingsFrom();
        }

        private void btnSetHotkey_Click(object sender, EventArgs e)
        {
            isCapturingHotkey = true;
            capturedModifiers = 0;
            capturedKey = 0;
            txtHotkey.Text = "(キーを押してください...)";
            btnSetHotkey.Enabled = false;
        }

        private void btnSetHotkey_KeyDown(object sender, KeyEventArgs e)
        {
            if (!isCapturingHotkey) return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            // Escキーでキャンセル
            if (e.KeyCode == Keys.Escape)
            {
                isCapturingHotkey = false;
                btnSetHotkey.Enabled = true;
                updateSettingsFrom();
                return;
            }

            // すべてのキーを許可（Ctrlキー単独なども設定可能）
            capturedKey = (uint)e.KeyCode;

            // モディファイアキー自体が押された場合は、モディファイアをクリア
            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.LControlKey || e.KeyCode == Keys.RControlKey ||
                e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.LShiftKey || e.KeyCode == Keys.RShiftKey ||
                e.KeyCode == Keys.Menu || e.KeyCode == Keys.LMenu || e.KeyCode == Keys.RMenu ||
                e.KeyCode == Keys.LWin || e.KeyCode == Keys.RWin)
            {
                // モディファイアキー単独なのでモディファイアフラグは0
                capturedModifiers = 0;
            }
            else
            {
                // 通常のキーの場合はモディファイアを収集
                capturedModifiers = 0;
                if (e.Control) capturedModifiers |= 0x0002;
                if (e.Shift) capturedModifiers |= 0x0004;
                if (e.Alt) capturedModifiers |= 0x0001;
            }

            if (capturedKey != 0)
            {
                settings.HotkeyModifiers = capturedModifiers;
                settings.HotkeyKey = capturedKey;
                txtHotkey.Text = settings.GetHotkeyDisplayString();
                isCapturingHotkey = false;
                btnSetHotkey.Enabled = true;
            }
        }

        private void btnLeftColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = settings.GetLeftMarkerColor();
                dialog.FullOpen = true;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    settings.SetLeftMarkerColor(dialog.Color);
                    pnlLeftPreview?.Invalidate();
                }
            }
        }

        private void btnRightColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = settings.GetRightMarkerColor();
                dialog.FullOpen = true;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    settings.SetRightMarkerColor(dialog.Color);
                    pnlRightPreview?.Invalidate();
                }
            }
        }
        public Settings GetSettings()
        {
            return settings;
        }

        private void updateSettingsFrom()
        {
            txtHotkey.Text = settings.GetHotkeyDisplayString();
            numSize.Value = settings.MarkerSize;
            trkSize.Value = settings.MarkerSize;
            numAlpha.Value = settings.MarkerAlpha;
            trkAlpha.Value = settings.MarkerAlpha;
            chkFadePerStroke.Checked = settings.FadePerStroke;
            chkPassThroughMouseScroll.Checked = settings.PassThroughMouseScroll;
            numFadeDelay.Value = settings.FadeDelayMs;
            numFadeDuration.Value = settings.FadeDurationMs;
        }

        private void pnlLeftPreview_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Color color = settings.GetLeftMarkerColor();
            int diameter = (int)numSize.Value;
            int alpha = (int)numAlpha.Value;
            int cx = pnlLeftPreview.Width / 2;
            int cy = pnlLeftPreview.Height / 2;
            using (var brush = new SolidBrush(Color.FromArgb(alpha, color)))
            {
                e.Graphics.FillEllipse(brush, cx - diameter / 2, cy - diameter / 2, diameter, diameter);
            }
        }

        private void pnlRightPreview_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Color color = settings.GetRightMarkerColor();
            int diameter = (int)numSize.Value;
            int alpha = (int)numAlpha.Value;
            int cx = pnlLeftPreview.Width / 2;
            int cy = pnlLeftPreview.Height / 2;
            using (var brush = new SolidBrush(Color.FromArgb(alpha, color)))
            {
                e.Graphics.FillEllipse(brush, cx - diameter / 2, cy - diameter / 2, diameter, diameter);
            }
        }

        private void trkSize_ValueChanged(object sender, EventArgs e)
        {
            numSize.Value = trkSize.Value;
            settings.MarkerSize = trkSize.Value;
            pnlLeftPreview?.Invalidate();
            pnlRightPreview?.Invalidate();
        }

        private void trackBar1_ValueChanged(object sender, EventArgs e)
        {
            numAlpha.Value = trkAlpha.Value;
            settings.MarkerAlpha = trkAlpha.Value;
            pnlLeftPreview?.Invalidate();
            pnlRightPreview?.Invalidate();
        }

        private void numSize_ValueChanged(object sender, EventArgs e)
        {
            trkSize.Value = (int)numSize.Value;
            settings.MarkerSize = (int)numSize.Value;
            pnlLeftPreview?.Invalidate();
            pnlRightPreview?.Invalidate();
        }

        private void numAlpha_ValueChanged(object sender, EventArgs e)
        {
            trkAlpha.Value = (int)numAlpha.Value;
            settings.MarkerAlpha = (int)numAlpha.Value;
            pnlLeftPreview?.Invalidate();
            pnlRightPreview?.Invalidate();
        }

        private void chkFadePerStroke_CheckedChanged(object sender, EventArgs e)
        {
            settings.FadePerStroke = chkFadePerStroke.Checked;
        }

        private void chkPassThroughMouseScroll_CheckedChanged(object sender, EventArgs e)
        {
            settings.PassThroughMouseScroll = chkPassThroughMouseScroll.Checked;
        }

        private void numFadeDelay_ValueChanged(object sender, EventArgs e)
        {
            settings.FadeDelayMs = (int)numFadeDelay.Value;
        }

        private void numFadeDuration_ValueChanged(object sender, EventArgs e)
        {
            settings.FadeDurationMs = (int)numFadeDuration.Value;
        }
    }
}
