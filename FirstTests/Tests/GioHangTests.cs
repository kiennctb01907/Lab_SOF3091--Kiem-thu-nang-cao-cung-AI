using FirstTests.Core;
using FirstTests.Data;
using FirstTests.Pages;

namespace FirstTests.Tests;

/// <summary>
/// Lab 7: các ca kiểm thử giỏ hàng và thanh toán do AI đề xuất ở Phần A, ĐÃ THẨM ĐỊNH ở Phần B.
/// Giữ TC01, 02, 03, 04, 06, 08, 09, 13, 16. Gộp TC05, TC07, TC10 thành một ca tính tổng tiền (sửa lại),
/// bỏ TC11, TC12, TC14 (trùng CheckoutTests của Lab 6) và TC15 (saucedemo không chặn giỏ trống).
/// Không viết [SetUp]: trình duyệt do BaseTest mở, đăng nhập bằng hàm DangNhap().
/// </summary>
[TestFixture]
[Category("GioHang"), Category("TongKet")]
public class GioHangTests : BaseTest
{
    private static string BaLo => DuLieu.SanPham.BaLo.Ten;
    private static string DenXe => DuLieu.SanPham.DenXe.Ten;
    private static NguoiNhan NguoiNhan => DuLieu.NguoiNhan;

    private InventoryPage DangNhap() => new LoginPage(driver).DangNhap(DuLieu.TaiKhoanChuan);

    // TC01
    [Test, Category("Smoke")]
    public void ThemMotSanPham_HuyHieuLa1_NutDoiThanhRemove()
    {
        InventoryPage trangSanPham = DangNhap().ThemVaoGio(BaLo);

        Assert.Multiple(() =>
        {
            Assert.That(new CartPage(driver).LaySoTrenHuyHieu(), Is.EqualTo(1));
            Assert.That(trangSanPham.LayChuNutCuaSanPham(BaLo), Is.EqualTo("Remove"));
        });
    }

    // TC02
    [Test]
    public void XemGio_HaiSanPham_DungTenGiaVaSoLuong()
    {
        DangNhap().ThemVaoGio(BaLo).ThemVaoGio(DenXe);
        CartPage gio = new CartPage(driver).MoGioHang();

        Assert.Multiple(() =>
        {
            Assert.That(gio.LayDanhSachTenSanPham(), Is.EqualTo(new[] { BaLo, DenXe }));
            Assert.That(gio.LayGia(BaLo), Is.EqualTo(DuLieu.SanPham.BaLo.Gia));
            Assert.That(gio.LayGia(DenXe), Is.EqualTo(DuLieu.SanPham.DenXe.Gia));
            Assert.That(gio.LaySoLuong(BaLo), Is.EqualTo(1));
            Assert.That(gio.LaySoLuong(DenXe), Is.EqualTo(1));
        });
    }

    // TC03
    [Test]
    public void XoaMotSanPhamTrongGio_ConLaiSanPhamKia()
    {
        DangNhap().ThemVaoGio(BaLo).ThemVaoGio(DenXe);
        CartPage gio = new CartPage(driver).MoGioHang().XoaSanPham(DenXe);

        Assert.Multiple(() =>
        {
            Assert.That(gio.LayDanhSachTenSanPham(), Is.EqualTo(new[] { BaLo }));
            Assert.That(gio.LaySoTrenHuyHieu(), Is.EqualTo(1));
        });
    }

    // TC04
    [Test, Category("Smoke")]
    public void TronLuong_MotSanPham_DatHangThanhCong()
    {
        DangNhap().ThemVaoGio(BaLo);
        CheckoutOverviewPage tongKet = new CartPage(driver).MoGioHang()
            .BamThanhToan()
            .DienVaTiepTuc(NguoiNhan.FirstName, NguoiNhan.LastName, NguoiNhan.MaBuuChinh);

        Assert.Multiple(() =>
        {
            Assert.That(tongKet.LayTienHang(), Is.EqualTo(DuLieu.DonMotBaLo.TienHang));
            Assert.That(tongKet.LayTienThue(), Is.EqualTo(DuLieu.DonMotBaLo.Thue));
            Assert.That(tongKet.LayTongTien(), Is.EqualTo(DuLieu.DonMotBaLo.Tong));
        });

        tongKet.BamFinish();

        Assert.Multiple(() =>
        {
            Assert.That(tongKet.LayTieuDeHoanTat(), Is.EqualTo(DuLieu.ThongBao.DatHangThanhCong));
            Assert.That(new CartPage(driver).LaySoTrenHuyHieu(), Is.EqualTo(0), "Đặt xong thì giỏ phải trống");
        });
    }

    // TC05 + TC07 + TC10 (đã sửa): không chép số tiền AI tự tính, mà cộng giá đọc được trong giỏ rồi so với trang Overview
    public static IEnumerable<TestCaseData> DuLieuTinhTien() =>
        TestData.Get().TinhTongTien.Select(ca => new TestCaseData(ca).SetName(ca.TenCa));

    [TestCaseSource(nameof(DuLieuTinhTien))]
    public void TongTien_BangTongGiaTrongGio_CongThue(CaTinhTien ca)
    {
        InventoryPage trangSanPham = DangNhap();
        if (ca.MuaTatCa) trangSanPham.ThemTatCaVaoGio();
        else foreach (string ten in ca.SanPham) trangSanPham.ThemVaoGio(ten);

        CartPage gio = new CartPage(driver).MoGioHang();
        decimal tongGiaTrongGio = gio.LayDanhSachTenSanPham().Sum(gio.LayGia);
        int soSanPham = gio.LayDanhSachTenSanPham().Count;

        CheckoutOverviewPage tongKet = gio.BamThanhToan().DienVaTiepTuc(NguoiNhan.FirstName, NguoiNhan.LastName, NguoiNhan.MaBuuChinh);
        decimal tienHang = tongKet.LayTienHang();
        decimal thue = tongKet.LayTienThue();

        Assert.Multiple(() =>
        {
            Assert.That(tongKet.DemSoSanPham(), Is.EqualTo(soSanPham));
            Assert.That(tienHang, Is.EqualTo(tongGiaTrongGio), "Item total phải bằng tổng giá trong giỏ");
            Assert.That(thue, Is.EqualTo(Math.Round(tienHang * DuLieu.ThueSuat, 2)), "Thuế phải bằng tiền hàng nhân thuế suất");
            Assert.That(tongKet.LayTongTien(), Is.EqualTo(tienHang + thue), "Total = Item total + Tax");
        });
    }

    // TC06
    [Test]
    public void ContinueShopping_QuayVeTrangSanPham_GioGiuNguyen()
    {
        DangNhap().ThemVaoGio(BaLo);
        InventoryPage trangSanPham = new CartPage(driver).MoGioHang().TiepTucMuaSam();

        Assert.Multiple(() =>
        {
            Assert.That(trangSanPham.DaHienThi(), Is.True, "Continue Shopping phải về trang sản phẩm");
            Assert.That(trangSanPham.LayChuNutCuaSanPham(BaLo), Is.EqualTo("Remove"), "Sản phẩm đã thêm vẫn còn trong giỏ");
        });

        trangSanPham.ThemVaoGio(DenXe);
        CartPage gio = new CartPage(driver).MoGioHang();

        Assert.That(gio.LayDanhSachTenSanPham(), Is.EqualTo(new[] { BaLo, DenXe }));
    }

    // TC08
    [Test]
    public void XoaSanPhamCuoiCung_GioTrong_HuyHieuMat()
    {
        DangNhap().ThemVaoGio(BaLo);
        CartPage gio = new CartPage(driver).MoGioHang().XoaSanPham(BaLo);

        Assert.Multiple(() =>
        {
            Assert.That(gio.LayDanhSachTenSanPham(), Is.Empty);
            Assert.That(gio.LaySoTrenHuyHieu(), Is.EqualTo(0));
        });
    }

    // TC09
    [Test]
    public void ThemRoiBoNgayTrenTrangSanPham_HuyHieuMat()
    {
        InventoryPage trangSanPham = DangNhap().ThemVaoGio(BaLo).BoKhoiGio(BaLo);

        Assert.Multiple(() =>
        {
            Assert.That(new CartPage(driver).LaySoTrenHuyHieu(), Is.EqualTo(0));
            Assert.That(trangSanPham.LayChuNutCuaSanPham(BaLo), Is.EqualTo("Add to cart"));
        });
    }

    // TC13
    [Test]
    public void Checkout_BoTrongLastName_BaoLoi()
    {
        DangNhap().ThemVaoGio(BaLo);
        CheckoutPage thongTin = new CartPage(driver).MoGioHang()
            .BamThanhToan()
            .DienThongTin(NguoiNhan.FirstName, "", NguoiNhan.MaBuuChinh)
            .BamTiepTuc();

        Assert.Multiple(() =>
        {
            Assert.That(thongTin.DaSangBuocHai(), Is.False);
            Assert.That(thongTin.LayThongBaoLoi(), Is.EqualTo(DuLieu.ThongBao.ThieuLastName));
        });
    }

    // TC16
    [Test]
    public void CancelOTrangOverview_VeTrangSanPham_GioVanCon()
    {
        DangNhap().ThemVaoGio(BaLo);
        InventoryPage trangSanPham = new CartPage(driver).MoGioHang()
            .BamThanhToan()
            .DienVaTiepTuc(NguoiNhan.FirstName, NguoiNhan.LastName, NguoiNhan.MaBuuChinh)
            .BamCancel();

        Assert.Multiple(() =>
        {
            Assert.That(trangSanPham.DaHienThi(), Is.True);
            Assert.That(new CartPage(driver).LaySoTrenHuyHieu(), Is.EqualTo(1));
        });
    }
}
