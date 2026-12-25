using System.ComponentModel.DataAnnotations;

namespace BaiKiemTra.Models;

public class KetQuaThi
{
    public int Id { get; set; }

    [Display(Name = "Sinh viên")]
    [Required]
    public int SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }

    [Display(Name = "Kỳ thi")]
    [Required]
    public int KyThiId { get; set; }
    public KyThiChuanDauRa? KyThi { get; set; }

    [Display(Name = "Điểm lý thuyết")]
    [Range(0, 10, ErrorMessage = "Điểm phải từ 0 đến 10")]
    public double DiemLyThuyet { get; set; }

    [Display(Name = "Điểm thực hành")]
    [Range(0, 10, ErrorMessage = "Điểm phải từ 0 đến 10")]
    public double DiemThucHanh { get; set; }

    [Display(Name = "Điểm tổng kết")]
    [Range(0, 10)]
    public double DiemTongKet { get; set; }

    [Display(Name = "Trạng thái")]
    [StringLength(20)]
    public string TrangThaiDat { get; set; } = "Chưa đạt";

    [Display(Name = "Số chứng chỉ")]
    [StringLength(50)]
    public string? SoChungChi { get; set; }

    [Display(Name = "Ghi chú")]
    [StringLength(500)]
    public string? GhiChu { get; set; }
}
