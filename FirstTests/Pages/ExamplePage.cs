using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>Trang example.com (ExampleUrl trong appsettings.json).</summary>
public class ExamplePage : BasePage
{
    // example.com hiện không còn thẻ h1, nội dung nằm trong thẻ p đầu tiên
    private readonly By doanVan = By.TagName("p");

    public ExamplePage(IWebDriver driver) : base(driver) { }

    /// <summary>Người dùng mở example.com.</summary>
    public ExamplePage Mo()
    {
        driver.Navigate().GoToUrl(cfg.ExampleUrl);
        return this;
    }

    /// <summary>Người dùng đọc tiêu đề tab.</summary>
    public string LayTieuDe() => driver.Title;

    /// <summary>Người dùng đọc đoạn văn đầu tiên.</summary>
    public string LayDoanVanDauTien() => Tim(doanVan).Text;
}
