using Microsoft.Playwright;

namespace PlaywrightDemo;

public class LoginPage
{
    private readonly IPage _page;
    private readonly ILocator _usernameInput;
    private readonly ILocator _passwordInput;   
    private readonly ILocator _loginButton;
    private readonly ILocator _errorMessage;

    public LoginPage (IPage page)
    {
        _page = page;
        _usernameInput = _page.GetByPlaceholder("Username");
        _passwordInput = _page.GetByPlaceholder("Password");
        _loginButton   = _page.GetByRole(AriaRole.Button, new() { Name = "Log In" });
        _errorMessage  = _page.Locator("#error-message-box");
    }

    public async Task LoginAsync(string username, string password)
    {
        await _usernameInput.FillAsync(username);
        await _passwordInput.FillAsync(password);
        await _loginButton.ClickAsync();
    }

    public async Task<string?> GetErrorMessageAsync()
    {
        return await _errorMessage.TextContentAsync();
    }
}