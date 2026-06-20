using Microsoft.Playwright.Xunit;

namespace PlaywrightDemo;

public class SimpleWebTest : PageTest
{
    private readonly string pageUrl = "https://hebe.pl";

    [Fact]
    public async Task Test_ShouldLoadWebpage()
    {
        await Page.GotoAsync(pageUrl);

        string title = await Page.TitleAsync();
        Console.WriteLine("Title: " + title);
        // Assert.Equal("Title: ", title);
    }
}
