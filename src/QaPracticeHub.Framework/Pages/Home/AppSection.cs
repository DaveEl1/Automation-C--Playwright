namespace QaPracticeHub.Framework.Pages.Home;

// The sections reachable from the main navigation bar.
public enum AppSection
{
    Home,
    Products,
    Forms,
    UiElements,
}

public static class AppSectionExtensions
{
    // The text of the section's nav button.
    public static string Label(this AppSection section) =>
        section == AppSection.UiElements ? "UI Elements" : section.ToString();
}
