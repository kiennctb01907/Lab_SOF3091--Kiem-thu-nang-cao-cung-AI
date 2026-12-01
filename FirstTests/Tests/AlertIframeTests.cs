using FirstTests.Core;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Lab 3 - Phần C, viết lại bằng Page Object Model: xử lý 3 loại JavaScript alert và gõ chữ vào trình soạn thảo trong iframe.
/// </summary>
[TestFixture]
[Category("TheInternet")]
public class AlertIframeTests : BaseTest
{
    [Test]
    public void JsAlert_Accept_ShouldShowSuccessResult()
    {
        JsAlertsPage trang = new JsAlertsPage(driver).Mo().BamJsAlert();

        Assert.That(trang.LayNoiDungHopThoai(), Is.EqualTo(DuLieu.TheInternet.NoiDungAlert)); // Assert nội dung TRƯỚC khi bấm OK
        trang.ChapNhanHopThoai();

        Console.WriteLine($"#result: {trang.LayKetQua()}");
        Assert.That(trang.LayKetQua(), Is.EqualTo(DuLieu.TheInternet.KetQuaAlert));
    }

    [Test]
    public void JsConfirm_Dismiss_ShouldShowCancelResult()
    {
        JsAlertsPage trang = new JsAlertsPage(driver).Mo().BamJsConfirm();

        Assert.That(trang.LayNoiDungHopThoai(), Is.EqualTo(DuLieu.TheInternet.NoiDungConfirm));
        trang.HuyHopThoai();

        Console.WriteLine($"#result: {trang.LayKetQua()}");
        Assert.That(trang.LayKetQua(), Is.EqualTo(DuLieu.TheInternet.KetQuaConfirmHuy));
    }

    [Test]
    public void JsPrompt_SendKeysAndAccept_ShouldShowEnteredText()
    {
        string input = DuLieu.TheInternet.ChuNhapPrompt;
        JsAlertsPage trang = new JsAlertsPage(driver).Mo().BamJsPrompt();

        Assert.That(trang.LayNoiDungHopThoai(), Is.EqualTo(DuLieu.TheInternet.NoiDungPrompt));
        trang.NhapVaoHopThoai(input).ChapNhanHopThoai();

        Console.WriteLine($"#result: {trang.LayKetQua()}");
        Assert.That(trang.LayKetQua(), Is.EqualTo($"You entered: {input}"));
    }

    [Test, Category("Slow")]
    public void Iframe_TypeIntoEditor_ThenBackToDefaultContent()
    {
        string text = DuLieu.TheInternet.ChuGoTrongIframe;
        IframePage trang = new IframePage(driver).Mo().GoChuVaoTrinhSoan(text);

        string typed = trang.LayNoiDungTrinhSoan();
        Console.WriteLine($"Nội dung trong iframe: {typed}");

        Assert.Multiple(() =>
        {
            Assert.That(typed, Is.EqualTo(text), "Chữ gõ vào trình soạn thảo phải hiện đúng");
            Assert.That(trang.LayTieuDeTrang(), Does.Contain(DuLieu.TheInternet.TieuDeTrangIframe), "Sau khi thoát iframe phải đọc được tiêu đề của trang chính");
        });
    }
}
