using FirstTests.Core;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Lab 3 - Phần D: test CỐ Ý rớt để kiểm tra cơ chế chụp ảnh khi Failed của BaseTest (Core/BaseTest.cs + Utilities/ScreenshotHelper.cs).
/// Gắn [Explicit] để Run All vẫn xanh; chạy riêng test này sẽ sinh ảnh FailureScreenshots/{tên test}.png.
/// </summary>
[TestFixture]
public class FailureScreenshotTests : BaseTest
{
    [Test, Explicit("Phần D: cố ý rớt để sinh ảnh chụp khi Failed")]
    public void InventoryFirstPrice_DeliberatelyWrongExpectation_Fails()
    {
        InventoryPage trangSanPham = new LoginPage(driver).DangNhap(DuLieu.TaiKhoanChuan);

        decimal giaDauTien = trangSanPham.LayDanhSachGia().First();

        // Cố ý sai: sản phẩm đầu tiên của trang mặc định là Backpack, không phải Onesie
        Assert.That(giaDauTien, Is.EqualTo(DuLieu.SanPham.AoTreEm.Gia), "Cố ý sai để test rớt và sinh ảnh chụp màn hình");
    }
}
