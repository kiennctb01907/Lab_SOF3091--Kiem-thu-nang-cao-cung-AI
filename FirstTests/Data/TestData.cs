using System.Text.Json;

namespace FirstTests.Data;

/// <summary>
/// Dữ liệu dùng chung cho các ca test, ánh xạ với Data/testdata.json (dữ liệu đăng nhập theo bộ vẫn nằm ở users.json).
/// Các thuộc tính đều là required: thiếu khóa nào trong JSON thì báo lỗi ngay lúc đọc, không âm thầm nhận giá trị rỗng.
/// </summary>
public class TestData
{
    private static readonly Lazy<TestData> duLieu = new(DocTuFile);

    public required TaiKhoan TaiKhoanChuan { get; init; }
    public required TaiKhoan TaiKhoanBiKhoa { get; init; }
    public required DanhMucSanPham SanPham { get; init; }
    public required int SoSanPhamDangBan { get; init; }
    public required decimal ThueSuat { get; init; }
    public required KieuSapXep SapXepGiaTangDan { get; init; }
    public required NguoiNhan NguoiNhan { get; init; }
    public required BoMaBuuChinh MaBuuChinh { get; init; }
    public required SoTienDon DonMotBaLo { get; init; }
    public required List<CaTinhTien> TinhTongTien { get; init; }
    public required ThongBaoTrang ThongBao { get; init; }
    public required DuLieuTheInternet TheInternet { get; init; }
    public required DuLieuTrangGioiThieu TrangGioiThieu { get; init; }

    /// <summary>Đọc file một lần rồi dùng lại cho mọi test (Lazy an toàn khi nhiều luồng cùng gọi).</summary>
    public static TestData Get() => duLieu.Value;

    private static TestData DocTuFile()
    {
        string duongDan = Path.Combine(AppContext.BaseDirectory, "Data", "testdata.json");
        if (!File.Exists(duongDan))
        {
            throw new FileNotFoundException(
                "Không thấy testdata.json trong thư mục build. Kiểm tra CopyToOutputDirectory trong FirstTests.csproj.", duongDan);
        }

        return JsonSerializer.Deserialize<TestData>(File.ReadAllText(duongDan))
            ?? throw new InvalidOperationException("testdata.json rỗng.");
    }
}

public class TaiKhoan
{
    public required string Username { get; init; }
    public required string Password { get; init; }
}

public class SanPham
{
    public required string Ten { get; init; }
    public required decimal Gia { get; init; }
}

public class DanhMucSanPham
{
    public required SanPham BaLo { get; init; }
    public required SanPham DenXe { get; init; }
    public required SanPham AoTreEm { get; init; }
}

public class KieuSapXep
{
    /// <summary>Thuộc tính value của option trong ô sắp xếp.</summary>
    public required string GiaTri { get; init; }
    public required string ChuHienThi { get; init; }
}

public class NguoiNhan
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string MaBuuChinh { get; init; }
}

public class BoMaBuuChinh
{
    public required string MotKyTu { get; init; }
    public required string Dai100KyTu { get; init; }
    public required string CoChuVaKhoangTrang { get; init; }
    public required string KhoangTrangDauCuoi { get; init; }
}

public class SoTienDon
{
    public required decimal TienHang { get; init; }
    public required decimal Thue { get; init; }
    public required decimal Tong { get; init; }
}

/// <summary>Một bộ dữ liệu cho ca tính tổng tiền, mỗi bộ sinh ra một ca test mang tên TenCa.</summary>
public class CaTinhTien
{
    public required string TenCa { get; init; }
    public required List<string> SanPham { get; init; }

    /// <summary>true thì thêm mọi sản phẩm đang bán, bỏ qua danh sách SanPham.</summary>
    public bool MuaTatCa { get; init; }
}

public class ThongBaoTrang
{
    public required string TaiKhoanBiKhoa { get; init; }
    public required string ThieuFirstName { get; init; }
    public required string ThieuLastName { get; init; }
    public required string ThieuPostalCode { get; init; }
    public required string DatHangThanhCong { get; init; }
}

public class DuLieuTheInternet
{
    public required string LoiChao { get; init; }
    public required string NoiDungAlert { get; init; }
    public required string KetQuaAlert { get; init; }
    public required string NoiDungConfirm { get; init; }
    public required string KetQuaConfirmHuy { get; init; }
    public required string NoiDungPrompt { get; init; }
    public required string ChuNhapPrompt { get; init; }
    public required string ChuGoTrongIframe { get; init; }
    public required string TieuDeTrangIframe { get; init; }
}

public class DuLieuTrangGioiThieu
{
    public required string TieuDeSelenium { get; init; }
    public required string TieuDeExample { get; init; }
    public required string DoanDauExample { get; init; }
}
