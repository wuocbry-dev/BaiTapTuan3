using System.ComponentModel.DataAnnotations;

namespace BaiTapTuan3.Models
{
    public class StudentRegistration
    {
        [Required(ErrorMessage = "Vui lòng nhập MSSV")]
        [Display(Name = "MSSV")]
        public string MSSV { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập điểm trung bình")]
        [Range(0, 10, ErrorMessage = "Điểm trung bình phải từ 0 đến 10")]
        [Display(Name = "Điểm TB")]
        public double DiemTB { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chuyên ngành")]
        [Display(Name = "Chuyên ngành")]
        public string ChuyenNganh { get; set; } = string.Empty;
    }
}
