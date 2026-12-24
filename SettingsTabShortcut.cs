using System;

namespace N_Remo
{
    internal static class SettingsTabShortcut
    {
        private static readonly (string Japanese, string English)[] Tabs =
        {
            ("全体設定", "General"),
            ("Nature Remo設定", "Nature Remo"),
            ("SwitchBot設定", "SwitchBot"),
            ("Webhook連携", "Webhook integration"),
            ("Tuya設定", "Tuya"),
            ("ボタン編集", "Button editor"),
            ("サーバーコマンド", "Server commands"),
            ("サーバーセンサー", "Server sensors"),
            ("簡易オートメーション", "Simple automation"),
            ("センサーログ", "Sensor logs"),
            ("About", "About")
        };

        internal static string? GetTabKey(string name)
        {
            foreach (var (japanese, english) in Tabs)
            {
                if (string.Equals(name, japanese, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(name, english, StringComparison.OrdinalIgnoreCase))
                    return japanese;
            }

            return null;
        }

        internal static (string Label, string? TabKey) Parse(string? name)
        {
            name ??= "";
            int separator = name.LastIndexOf('#');
            if (separator > 0 && !string.IsNullOrWhiteSpace(name[..separator]))
            {
                string? tabKey = GetTabKey(name[(separator + 1)..].Trim());
                if (tabKey != null)
                    return (name[..separator].TrimEnd(), tabKey);
            }

            return (name, null);
        }
    }
}
