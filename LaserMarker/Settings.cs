using System;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace LaserMarker
{

    public class Settings
    {
        public uint HotkeyModifiers { get; set; } = 0x0002 | 0x0004; // Ctrl+Shift
        public uint HotkeyKey { get; set; } = 0x4C; // L
        public string LeftMarkerColorHex { get; set; } = "#FF0000"; // 左マーカーの色
        public string RightMarkerColorHex { get; set; } = "#FFFF00"; // 右マーカーの色
        public int MarkerSize { get; set; } = 30; // マーカーのサイズ
        public int MarkerAlpha { get; set; } = 255; // マーカーの不透明度 (0-255)
        public bool FadePerStroke { get; set; } = false; // true: ストロークごとにフェード, false: 全ストローク一律フェード
        public bool PassThroughMouseScroll { get; set; } = true; // true: マウススクロールを常に背後のウィンドウに透過
        public int FadeDelayMs { get; set; } = 1000; // フェードアウト開始までの時間（ミリ秒）
        public int FadeDurationMs { get; set; } = 500; // フェードアウト期間（ミリ秒）
        public int MouseTrackInterval { get; set; } = 10; // マウス位置追跡インターバル（ミリ秒）
        public int CtrlCheckInterval { get; set; } = 50; // Ctrlキー確認インターバル（ミリ秒）

        private static string SettingsFilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "LaserMarker",
            "settings.json"
        );

        public Color GetLeftMarkerColor()
        {
            try
            {
                return ColorTranslator.FromHtml(LeftMarkerColorHex);
            }
            catch
            {
                return Color.Red;
            }
        }

        public void SetLeftMarkerColor(Color color)
        {
            LeftMarkerColorHex = ColorTranslator.ToHtml(color);
        }

        public Color GetRightMarkerColor()
        {
            try
            {
                return ColorTranslator.FromHtml(RightMarkerColorHex);
            }
            catch
            {
                return Color.Yellow;
            }
        }

        public void SetRightMarkerColor(Color color)
        {
            RightMarkerColorHex = ColorTranslator.ToHtml(color);
        }

        public Settings Clone() => (Settings)MemberwiseClone();

        public static Settings Load()
        {
            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    string json = File.ReadAllText(SettingsFilePath);
                    return JsonSerializer.Deserialize<Settings>(json) ?? new Settings();
                }
            }
            catch
            {
                // 読み込み失敗時はデフォルト設定を返す
            }
            return new Settings();
        }

        public void Save()
        {
            try
            {
                string directory = Path.GetDirectoryName(SettingsFilePath)!;
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsFilePath, json);
            }
            catch
            {
                // 保存失敗時は何もしない
            }
        }

        public string GetHotkeyDisplayString()
        {
            Keys key = (Keys)HotkeyKey;

            // モディファイアキー自体の場合は単独で表示
            if (key == Keys.ControlKey || key == Keys.LControlKey || key == Keys.RControlKey)
            {
                return "Ctrl";
            }
            if (key == Keys.ShiftKey || key == Keys.LShiftKey || key == Keys.RShiftKey)
            {
                return "Shift";
            }
            if (key == Keys.Menu || key == Keys.LMenu || key == Keys.RMenu)
            {
                return "Alt";
            }
            if (key == Keys.LWin || key == Keys.RWin)
            {
                return "Win";
            }

            // 通常のキーの場合はモディファイアと組み合わせて表示
            string modifiers = "";
            if ((HotkeyModifiers & 0x0002) != 0) modifiers += "Ctrl+";
            if ((HotkeyModifiers & 0x0004) != 0) modifiers += "Shift+";
            if ((HotkeyModifiers & 0x0001) != 0) modifiers += "Alt+";

            string keyName = key.ToString();
            return modifiers + keyName;
        }
    }
}
