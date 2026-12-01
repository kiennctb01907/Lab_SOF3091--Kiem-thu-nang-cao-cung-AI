using OpenQA.Selenium;

namespace FirstTests.Pages;

/// <summary>Trang chủ Selenium (SeleniumHomeUrl trong appsettings.json).</summary>
public class SeleniumHomePage : BasePage
{
    public SeleniumHomePage(IWebDriver driver) : base(driver) { }

    /// <summary>Địa chỉ trang, lấy từ config.</summary>
    public string Url => cfg.SeleniumHomeUrl;

    /// <summary>Người dùng mở trang chủ Selenium.</summary>
    public SeleniumHomePage Mo()
    {
        driver.Navigate().GoToUrl(Url);
        return this;
    }

    /// <summary>Người dùng đọc tiêu đề tab.</summary>
    public string LayTieuDe() => driver.Title;

    /// <summary>Địa chỉ trang người dùng đang đứng.</summary>
    public string LayUrl() => driver.Url;
}
