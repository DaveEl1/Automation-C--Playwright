using System.Globalization;
using System.Runtime.CompilerServices;
using QaPracticeHub.Framework.Base;
using QaPracticeHub.Framework.Pages.Forms;
using Xunit;

namespace QaPracticeHub.Tests;

public class FormsTests(BrowserFixture fixture) : PlaywrightTestBase(fixture)
{
    private const string FarFutureExpiry = "12/99";

    [Fact]
    public async Task SignInForm_UpdatesWithEnteredCredentials()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunSignInWorkflowAsync(
            "alice@example.com", "password123",
            "bob@example.com", "hunter2secret"));

        Assert.True(result.Passed, $"Expected the sign-in form to update with entered credentials. {result.Message}");
    }

    [Theory]
    [InlineData("", "", "Email is required.")]
    [InlineData("not-an-email", "password123", "Enter a valid email address.")]
    [InlineData("carol@example.com", "", "Password must be at least 8 characters.")]
    [InlineData("carol@example.com", "short", "Password must be at least 8 characters.")]
    public async Task SignInForm_ErrorsWithIncorrectCredentials(string email, string password, string expectedError)
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunInvalidSignInWorkflowAsync(email, password, expectedError));

        Assert.True(result.Passed, $"Expected the sign-in form to show an error for invalid credentials. {result.Message}");
    }

    [Fact]
    public async Task CreateAccountForm_SucceedsWithValidDetails()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunCreateAccountWorkflowAsync(
            new RegistrationDetails("Alice Doe", "alice@example.com", "password123", "password123")));

        Assert.True(result.Passed, $"Expected the create-account form to confirm a new account. {result.Message}");
    }

    [Theory]
    [InlineData("", "", "", "", "Full name is required.")]
    [InlineData("Bob Ray", "bob@example.com", "x", "x", "Password must be at least 8 characters.")]
    [InlineData("Bob Ray", "bob@example.com", "password123", "different456", "Passwords do not match.")]
    public async Task CreateAccountForm_ErrorsWithInvalidDetails(
        string name, string email, string password, string confirmPassword, string expectedError)
    {
        RegistrationDetails registration = new(name, email, password, confirmPassword);
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunInvalidCreateAccountWorkflowAsync(registration, expectedError));

        Assert.True(result.Passed, $"Expected the create-account form to show an error for invalid details. {result.Message}");
    }

    [Fact]
    public async Task ContactForm_DefaultsToGeneralSubject()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunDefaultSubjectContactWorkflowAsync(
            "Dana Lee", "dana@example.com", "I have a question about my order.", ContactSubject.General));

        Assert.True(result.Passed, $"Expected the message to go to the general team by default. {result.Message}");
    }

    [Theory]
    [InlineData(ContactSubject.Billing)]
    [InlineData(ContactSubject.Support)]
    [InlineData(ContactSubject.Feedback)]
    public async Task ContactForm_SendsToSelectedSubject(ContactSubject subject)
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunContactWorkflowAsync(
            "Dana Lee", "dana@example.com", "I have a question about my order.", subject));

        Assert.True(result.Passed, $"Expected the message to go to the selected team. {result.Message}");
    }

    [Theory]
    [InlineData("", "", "", "Name is required.")]
    [InlineData("Dana Lee", "", "A long enough message", "Enter a valid email address.")]
    [InlineData("Dana Lee", "not-an-email", "A long enough message", "Enter a valid email address.")]
    [InlineData("Dana Lee", "dana@example.com", "", "Message must be at least 10 characters.")]
    [InlineData("Dana Lee", "dana@example.com", "Too short", "Message must be at least 10 characters.")]
    public async Task ContactForm_ErrorsWithInvalidDetails(string name, string email, string message, string expectedError)
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunInvalidContactWorkflowAsync(name, email, message, expectedError));

        Assert.True(result.Passed, $"Expected the contact form to show an error for invalid details. {result.Message}");
    }

    [Fact]
    public async Task SubscriptionForm_DefaultsToProMonthly()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunDefaultSubscriptionWorkflowAsync(
            "erin@example.com", SubscriptionPlan.Pro, BillingCycle.Monthly, "29.00"));

        Assert.True(result.Passed, $"Expected the default subscription to be Pro, billed monthly. {result.Message}");
    }

    [Theory]
    [InlineData(SubscriptionPlan.Basic, BillingCycle.Monthly, "9.00")]
    [InlineData(SubscriptionPlan.Pro, BillingCycle.Yearly, "23.20")]
    [InlineData(SubscriptionPlan.Enterprise, BillingCycle.Yearly, "79.20")]
    public async Task SubscriptionForm_ConfirmsSelectedPlan(SubscriptionPlan plan, BillingCycle cycle, string expectedMonthlyPrice)
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunSubscriptionWorkflowAsync(
            "erin@example.com", plan, cycle, expectedMonthlyPrice));

        Assert.True(result.Passed, $"Expected the confirmation to show the selected plan and price. {result.Message}");
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public async Task SubscriptionForm_ErrorsWithInvalidEmail(string email)
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunInvalidSubscriptionWorkflowAsync(email, "Enter a valid email address."));

        Assert.True(result.Passed, $"Expected the subscription form to reject the email. {result.Message}");
    }

    [Theory]
    [InlineData("4242 4242 4242 4242", "123")]
    [InlineData("4242-4242-4242-4242", "123")]
    [InlineData("4242424242424242", "1234")]
    public async Task PaymentForm_AcceptsValidCard(string cardNumber, string cvc)
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunPaymentWorkflowAsync(
            new CardDetails("Frank Moss", cardNumber, FarFutureExpiry, cvc), expectedLastFourDigits: "4242"));

        Assert.True(result.Passed, $"Expected the payment to be authorized. {result.Message}");
    }

    [Theory]
    [InlineData("", "", "", "", "Cardholder name is required.")]
    [InlineData("Frank Moss", "4242 4242 4242 424", FarFutureExpiry, "123", "Card number must be 16 digits.")]
    [InlineData("Frank Moss", "4242 4242 4242 424x", FarFutureExpiry, "123", "Card number must be 16 digits.")]
    [InlineData("Frank Moss", "4242 4242 4242 4242", "13/29", "123", "Expiry must be in MM/YY format.")]
    [InlineData("Frank Moss", "4242 4242 4242 4242", "01/20", "123", "Card has expired.")]
    [InlineData("Frank Moss", "4242 4242 4242 4242", FarFutureExpiry, "12", "CVC must be 3 or 4 digits.")]
    public async Task PaymentForm_ErrorsWithInvalidCard(string cardholder, string cardNumber, string expiry, string cvc, string expectedError)
    {
        CardDetails card = new(cardholder, cardNumber, expiry, cvc);
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunInvalidPaymentWorkflowAsync(card, expectedError));

        Assert.True(result.Passed, $"Expected the payment form to show an error for an invalid card. {result.Message}");
    }

    [Fact]
    public async Task PaymentForm_AcceptsCardInItsExpiryMonth()
    {
        CardDetails card = new("Frank Moss", "4242 4242 4242 4242", ExpiryMonthsFromNow(0), "123");
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunPaymentWorkflowAsync(card, expectedLastFourDigits: "4242"));

        Assert.True(result.Passed, $"Expected a card to be accepted until its expiry month ends. {result.Message}");
    }

    [Fact]
    public async Task PaymentForm_RejectsCardThatExpiredLastMonth()
    {
        CardDetails card = new("Frank Moss", "4242 4242 4242 4242", ExpiryMonthsFromNow(-1), "123");
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunInvalidPaymentWorkflowAsync(card, "Card has expired."));

        Assert.True(result.Passed, $"Expected a card to be rejected once its expiry month has ended. {result.Message}");
    }

    [Theory]
    [InlineData(5, true, "")]
    [InlineData(1, false, "Checkout was confusing.")]
    public async Task SurveyForm_SubmitsWithAndWithoutComments(int rating, bool recommend, string comments)
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunSurveyWorkflowAsync(rating, recommend, comments));

        Assert.True(result.Passed, $"Expected the survey confirmation to reflect the answers. {result.Message}");
    }

    [Theory]
    [InlineData(null, null, "Please select a rating.")]
    [InlineData(null, true, "Please select a rating.")]
    [InlineData(4, null, "Please answer the recommendation question.")]
    public async Task SurveyForm_ErrorsWhenAnswerMissing(int? rating, bool? recommend, string expectedError)
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunIncompleteSurveyWorkflowAsync(rating, recommend, expectedError));

        Assert.True(result.Passed, $"Expected the survey to require both answers. {result.Message}");
    }

    [Fact]
    public async Task SettingsForm_SavesDefaults()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunDefaultSettingsWorkflowAsync("gina", SettingsTheme.Light, "email, push"));

        Assert.True(result.Passed, $"Expected the confirmation to show the default settings. {result.Message}");
    }

    [Theory]
    [InlineData(SettingsTheme.SystemDefault, false, true, false, "SMS")]
    [InlineData(SettingsTheme.Light, true, true, true, "email, SMS, push")]
    [InlineData(SettingsTheme.Dark, false, false, false, "none")]
    public async Task SettingsForm_SavesSelectedPreferences(SettingsTheme theme, bool email, bool sms, bool push, string expectedChannels)
    {
        AccountSettings settings = new("gina", theme, email, sms, push);
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunSettingsWorkflowAsync(settings, expectedChannels));

        Assert.True(result.Passed, $"Expected the confirmation to show the selected preferences. {result.Message}");
    }

    [Fact]
    public async Task SettingsForm_ErrorsWithoutUsername()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunInvalidSettingsWorkflowAsync(string.Empty, "Username is required."));

        Assert.True(result.Passed, $"Expected the settings form to require a username. {result.Message}");
    }

    [Fact]
    public async Task SearchFilterForm_ShowsAllProductsByDefault()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunDefaultFiltersWorkflowAsync("Showing all products."));

        Assert.True(result.Passed, $"Expected no filters to be applied by default. {result.Message}");
    }

    [Theory]
    [InlineData("keyboard", SearchCategory.Electronics, "10", "100", true,
        "Showing products matching \"keyboard\", in Electronics, from $10, up to $100, in stock only.")]
    [InlineData("", SearchCategory.Home, "", "", false, "Showing products in Home.")]
    [InlineData("", SearchCategory.All, "50", "50", false, "Showing products from $50, up to $50.")]
    public async Task SearchFilterForm_AppliesFilters(
        string query, SearchCategory category, string minPrice, string maxPrice, bool inStockOnly, string expectedMessage)
    {
        SearchFilters filters = new(query, category, minPrice, maxPrice, inStockOnly);
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunFiltersWorkflowAsync(filters, expectedMessage));

        Assert.True(result.Passed, $"Expected the feedback to list the applied filters. {result.Message}");
    }

    [Fact]
    public async Task SearchFilterForm_ErrorsWhenMinPriceExceedsMax()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator => coordinator.RunInvalidFiltersWorkflowAsync(
            new SearchFilters("", SearchCategory.All, MinPrice: "100", MaxPrice: "20", InStockOnly: false),
            "Minimum price cannot be greater than maximum price."));

        Assert.True(result.Passed, $"Expected the search form to reject the price range. {result.Message}");
    }

    [Theory]
    [InlineData("")]
    [InlineData("Tester and tea drinker.")]
    public async Task ProfileForm_UpdatesWithAndWithoutBio(string bio)
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunProfileWorkflowAsync("Hana", "Ito", bio));

        Assert.True(result.Passed, $"Expected the profile to be updated. {result.Message}");
    }

    [Theory]
    [InlineData("", "", "First name is required.")]
    [InlineData("Hana", "", "Last name is required.")]
    public async Task ProfileForm_ErrorsWithMissingName(string firstName, string lastName, string expectedError)
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunInvalidProfileWorkflowAsync(firstName, lastName, expectedError));

        Assert.True(result.Passed, $"Expected the profile form to require both names. {result.Message}");
    }

    [Fact]
    public async Task ShippingForm_PlacesOrderWithValidAddress()
    {
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunShippingWorkflowAsync(new ShippingDetails("Ivan Roe", "123 Main Street", "Springfield", "12345")));

        Assert.True(result.Passed, $"Expected the order to be placed. {result.Message}");
    }

    [Theory]
    [InlineData("", "", "", "", "Full name is required.")]
    [InlineData("Ivan Roe", "", "Springfield", "12345", "Street address is required.")]
    [InlineData("Ivan Roe", "123 Main Street", "", "12345", "City is required.")]
    [InlineData("Ivan Roe", "123 Main Street", "Springfield", "", "Enter a valid postal code.")]
    [InlineData("Ivan Roe", "123 Main Street", "Springfield", "12", "Enter a valid postal code.")]
    public async Task ShippingForm_ErrorsWithInvalidAddress(string fullName, string address, string city, string postalCode, string expectedError)
    {
        ShippingDetails shipping = new(fullName, address, city, postalCode);
        ValidationResult result = await WithFormsCoordinatorAsync(coordinator =>
            coordinator.RunInvalidShippingWorkflowAsync(shipping, expectedError));

        Assert.True(result.Passed, $"Expected the shipping form to show an error for an invalid address. {result.Message}");
    }

    private static string ExpiryMonthsFromNow(int months) =>
        DateTime.Today.AddMonths(months).ToString("MM/yy", CultureInfo.InvariantCulture);

    private Task<ValidationResult> WithFormsCoordinatorAsync(
        Func<FormsCoordinator, Task<ValidationResult>> workflow, [CallerMemberName] string testName = "") =>
        RunOnNewPageAsync(page => workflow(new FormsCoordinator(new FormsPage(page))), testName);
}
