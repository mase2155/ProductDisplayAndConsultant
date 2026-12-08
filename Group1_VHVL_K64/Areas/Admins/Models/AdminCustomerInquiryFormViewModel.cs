using Group1_VHVL_K64.Constants;
using System.ComponentModel.DataAnnotations;

namespace Group1_VHVL_K64.Areas.Admins.Models
{
    /// <summary>
    /// Form tạo/sửa thông tin liên hệ khách hàng trong khu vực Admin.
    /// </summary>
    public class AdminCustomerInquiryFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [Display(Name = "Họ và tên")]
        [StringLength(150, ErrorMessage = "Họ và tên tối đa 150 ký tự.")]
        [RegularExpression(InputValidationPatterns.FullName, ErrorMessage = InputValidationPatterns.FullNameErrorMessage)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [Display(Name = "Email")]
        [StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
        [RegularExpression(InputValidationPatterns.Email, ErrorMessage = InputValidationPatterns.EmailErrorMessage)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [Display(Name = "Số điện thoại")]
        [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
        [RegularExpression(InputValidationPatterns.PhoneRequired, ErrorMessage = InputValidationPatterns.PhoneRequiredErrorMessage)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nội dung.")]
        [Display(Name = "Nội dung liên hệ")]
        [StringLength(2000, ErrorMessage = "Nội dung tối đa 2000 ký tự.")]
        [RegularExpression(InputValidationPatterns.ContactMessage, ErrorMessage = InputValidationPatterns.ContactMessageErrorMessage)]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Thời gian gửi")]
        public DateTime? CreatedAt { get; set; }
    }
}
