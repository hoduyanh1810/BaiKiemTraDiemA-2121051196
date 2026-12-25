using System.ComponentModel.DataAnnotations;

namespace BaiKiemTra.Models;

public class SinhVien
{
    public int Id { get; set; }

    [Display(Name = "Mã sinh viên")]
    [Required(ErrorMessage = "Mã sinh viên là bắt buộc")]
    [StringLength(20)]
    public string MaSV { get; set; } = string.Empty;

    [Display(Name = "Họ tên")]
    [Required(ErrorMessage = "Họ tên là bắt buộc")]
    [StringLength(100)]
    public string HoTen { get; set; } = string.Empty;

    [Display(Name = "Lớp")]
    [Required(ErrorMessage = "Lớp là bắt buộc")]
    [StringLength(50)]
    public string Lop { get; set; } = string.Empty;

    [Display(Name = "Khoa")]
    [Required(ErrorMessage = "Khoa là bắt buộc")]
    [StringLength(100)]
    public string Khoa { get; set; } = string.Empty;

    [Display(Name = "Ngày sinh")]
    [DataType(DataType.Date)]
    [Required(ErrorMessage = "Ngày sinh là bắt buộc")]
    public DateTime NgaySinh { get; set; }

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Email là bắt buộc")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    public ICollection<KetQuaThi> KetQuaThis { get; set; } = new List<KetQuaThi>();
}
