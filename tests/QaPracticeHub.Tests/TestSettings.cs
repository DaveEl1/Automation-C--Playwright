namespace QaPracticeHub.Tests;

// Options for a test run, switched on by setting the environment variable to "true".
public static class TestSettings
{
    public static bool Headless => IsOn("HEADLESS");

    // Off by default: recording a trace of every test about doubles the time of a full run.
    public static bool RecordTraces => IsOn("TRACE");

    private static bool IsOn(string variable) =>
        string.Equals(Environment.GetEnvironmentVariable(variable), "true", StringComparison.OrdinalIgnoreCase);
}
