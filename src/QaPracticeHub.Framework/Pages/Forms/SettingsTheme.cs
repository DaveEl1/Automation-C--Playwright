namespace QaPracticeHub.Framework.Pages.Forms;

// The themes offered by the Account settings form.
public enum SettingsTheme
{
    Light,
    Dark,
    SystemDefault,
}

public static class SettingsThemeExtensions
{
    // The option's text in the app, which is also its value and how the confirmation names it.
    public static string Label(this SettingsTheme theme) =>
        theme == SettingsTheme.SystemDefault ? "System default" : theme.ToString();
}
