using Microsoft.Playwright;

namespace QaPracticeHub.Framework.Base.Actions;

public static class UploadFilesAction
{
    public static Task UploadAsync(ILocator fileInput, IEnumerable<string> filePaths) => fileInput.SetInputFilesAsync(filePaths);
}
