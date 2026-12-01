using FirstTests.Core;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Lab 1 - Phần B (mở rộng): kịch bản thứ hai trên example.com, chuyển sang kế thừa BaseTest ở Lab 5.
/// </summary>
[TestFixture]
public class SecondSeleniumTest : BaseTest
{
    [Test]
    public void OpenExampleDomain_TitleAndContentShouldMatch()
    {
        ExamplePage trang = new ExamplePage(driver).Mo();

        string title = trang.LayTieuDe();
        string firstParagraph = trang.LayDoanVanDauTien();
        Console.WriteLine($"Tiêu đề trang: {title}");
        Console.WriteLine($"Đoạn văn đầu tiên: {firstParagraph}");

        Assert.Multiple(() =>
        {
            Assert.That(title, Is.EqualTo(DuLieu.TrangGioiThieu.TieuDeExample));
            Assert.That(firstParagraph, Does.Contain(DuLieu.TrangGioiThieu.DoanDauExample),
                "Đoạn văn đầu tiên phải giới thiệu domain dùng cho ví dụ trong tài liệu");
        });
    }
}
