using FirstTests.Core;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Lab 1 - Phần B: kịch bản Selenium đầu tiên, chuyển sang kế thừa BaseTest ở Lab 5.
/// Mở trang chủ Selenium (SeleniumHomeUrl trong appsettings.json) -> đọc tiêu đề -> Assert.
/// </summary>
[TestFixture]
public class FirstSeleniumTest : BaseTest
{
    [Test, Category("Smoke")]
    public void OpenSeleniumHomePage_TitleShouldContainSelenium()
    {
        SeleniumHomePage trang = new SeleniumHomePage(driver).Mo();

        string title = trang.LayTieuDe();
        Console.WriteLine($"Tiêu đề trang: {title}");

        Assert.That(title, Does.Contain(DuLieu.TrangGioiThieu.TieuDeSelenium));
        Assert.That(trang.LayUrl(), Does.StartWith(trang.Url.TrimEnd('/')));
    }
}
