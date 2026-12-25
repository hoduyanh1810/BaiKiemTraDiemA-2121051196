using System.ComponentModel.DataAnnotations;

namespace BaiKiemTra.Models;

public class KyThiChuanDauRa
{
    public int Id { get; set; }

    [Display(Name = "Mã kỳ thi")]
    [Required(ErrorMessage = "Mã kỳ thi là bắt buộc")]
    [StringLength(20)]
    public string MaKyThi { get; set; } = string.Empty;

    [Display(Name = "Tên kỳ thi")]
    [Required(ErrorMessage = "Tên kỳ thi là bắt buộc")]
    [StringLength(150)]
    public string TenKyThi { get; set; } = string.Empty;

    [Display(Name = "Ngày thi")]
    [DataType(DataType.Date)]
    public DateTime NgayThi { get; set; }

    [Display(Name = "Điểm đạt")]
    [Range(0, 10, ErrorMessage = "Điểm đạt phải từ 0 đến 10")]
    public double DiemDat { get; set; } = 5.0;

    [Display(Name = "Loại chứng chỉ")]
    [Required(ErrorMessage = "Loại chứng chỉ là bắt buộc")]
    [StringLength(100)]
    public string LoaiChungChi { get; set; } = string.Empty;

    public ICollection<KetQuaThi> KetQuaThis { get; set; } = new List<KetQuaThi>();
}
