namespace QaPracticeHub.Framework.Pages.Forms;

// What is typed into the Create an account form.
public sealed record RegistrationDetails(string Name, string Email, string Password, string ConfirmPassword);
