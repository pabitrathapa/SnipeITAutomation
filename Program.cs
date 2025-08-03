// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using Microsoft.Playwright;

class Program
{
    static async Task Main()
    {
        using var playwright = await Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync(new() { Headless = false });
        var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();

        // 1. Login
        await page.GotoAsync("https://demo.snipeitapp.com/login");
        await page.FillAsync("#username", "admin");
        await page.FillAsync("#password", "password");
        await page.ClickAsync("button[type='submit']");
        await page.WaitForURLAsync("**/dashboard");

        // 2. Click "Create New" > "Asset"
        await page.ClickAsync("a.dropdown-toggle:has-text('Create New')");
        await page.ClickAsync("ul.dropdown-menu >> text=Asset");

       

        await browser.CloseAsync();
    }
}

