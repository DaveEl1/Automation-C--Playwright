namespace QaPracticeHub.Framework.Pages.Forms;

// The choices made in the Account settings form.
public sealed record AccountSettings(
    string Username, SettingsTheme Theme, bool EmailNotifications, bool SmsNotifications, bool PushNotifications);
