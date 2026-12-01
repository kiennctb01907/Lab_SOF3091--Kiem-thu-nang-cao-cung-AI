using FirstTests.Core;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Lab 3 - Phần B, viết lại bằng Page Object Model (Lab 4 - Phần D):
/// chọn sắp xếp "Price (low to high)" và Assert danh sách giá THỰC SỰ tăng dần.
/// </summary>
[TestFixture]
public class SortDropdownTests : BaseTest
{
    [Test, Category("Smoke"), Category("TongKet")]
    public void SortPriceLowToHigh_PricesShouldBeAscending()
    {
        var trangDangNhap = new LoginPage(driver);

        // Nối chuỗi lời gọi: đăng nhập -> sắp xếp giá thấp đến cao
        InventoryPage trangSanPham = trangDangNhap.DangNhap(DuLieu.TaiKhoanChuan).SapXep(DuLieu.SapXepGiaTangDan.GiaTri);
        List<decimal> prices = trangSanPham.LayDanhSachGia();
        Console.WriteLine("Giá sau khi sắp xếp: " + string.Join(", ", prices));

        Assert.Multiple(() =>
        {
            Assert.That(trangSanPham.LayKieuSapXepDangChon(), Is.EqualTo(DuLieu.SapXepGiaTangDan.ChuHienThi), "Dropdown phải đang chọn kiểu giá tăng dần");
            Assert.That(prices, Has.Count.EqualTo(DuLieu.SoSanPhamDangBan), "Mỗi sản phẩm phải có một giá");
            Assert.That(prices, Is.EqualTo(prices.Order().ToList()), "Danh sách giá phải tăng dần");
            Assert.That(prices, Is.Ordered.Ascending, "Danh sách giá phải tăng dần");
            Assert.That(prices.First(), Is.EqualTo(prices.Min()), "Giá đầu tiên phải là giá nhỏ nhất");
            Assert.That(prices.Last(), Is.EqualTo(prices.Max()), "Giá cuối cùng phải là giá lớn nhất");
        });
    }
}
