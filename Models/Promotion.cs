using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreManagement.Models
{
    [Table("promotions")]
    public partial class Promotion : IValidatableObject
    {
        [Key]
        [Column("promo_id")]
        public int PromoId { get; set; }

        // Mã khuyến mãi: BẮT BUỘC, duy nhất, độ dài 1-50
        [Required(ErrorMessage = "Mã khuyến mãi không được để trống.")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Mã khuyến mãi phải từ 1 đến 50 ký tự.")]
        [Column("promo_code")]
        public string PromoCode { get; set; } = string.Empty;

        // Mô tả: Không bắt buộc
        [StringLength(255, ErrorMessage = "Mô tả không được vượt quá 255 ký tự.")]
        [Column("description")]
        public string? Description { get; set; }

        // Loại giảm giá: BẮT BUỘC, chỉ nhận "percent" hoặc "fixed"
        [Required(ErrorMessage = "Vui lòng chọn loại giảm giá.")]
        [RegularExpression(@"^(percent|fixed)$", ErrorMessage = "Loại giảm giá chỉ có thể là 'phần trăm (%)' hoặc 'Số tiền'.")]
        [Column("discount_type")]
        public string DiscountType { get; set; } = string.Empty;

        // Giá trị giảm: BẮT BUỘC, >= 0
        [Required(ErrorMessage = "Giá trị giảm không được để trống.")]
        [Range(10_000, double.MaxValue, ErrorMessage = "Giá trị giảm phải từ 10000.")]
        [Column("discount_value", TypeName = "decimal(10,2)")]
        public decimal? DiscountValue { get; set; }

        // Giá trị đơn hàng tối thiểu: Không bắt buộc, nhưng nếu có thì >= 0
        [Range(0, double.MaxValue, ErrorMessage = "Giá trị tối thiểu đơn hàng phải ≥ 0.")]
        [Column("min_order_amount", TypeName = "decimal(10,2)")]
        public decimal MinOrderAmount { get; set; } = 0;

        // Ngày bắt đầu: BẮT BUỘC
        [Required(ErrorMessage = "Ngày bắt đầu không được để trống.")]
        [DataType(DataType.Date)]
        [Column("start_date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        // Ngày kết thúc: BẮT BUỘC
        [Required(ErrorMessage = "Ngày kết thúc không được để trống.")]
        [DataType(DataType.Date)]
        [Column("end_date")]
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(7);

        // Trạng thái: BẮT BUỘC, chỉ nhận "active" hoặc "inactive"
        [Required(ErrorMessage = "Vui lòng chọn trạng thái.")]
        [RegularExpression(@"^(active|inactive)$", ErrorMessage = "Trạng thái không hợp lệ.")]
        public string Status { get; set; } = "active";

        // Giới hạn sử dụng: Không bắt buộc, nếu có thì >= 0 (0 = không giới hạn)
        [Range(0, int.MaxValue, ErrorMessage = "Số lần sử dụng phải ≥ 0 (0 = không giới hạn).")]
        [Column("usage_limit")]
        public int? UsageLimit { get; set; } = 0;

        // Số lần đã dùng: Tự động tăng, không cần nhập
        [Column("used_count")]
        public int? UsedCount { get; set; } = 0;


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DiscountValue.HasValue && DiscountValue.Value > 10_000_000)
            {
                yield return new ValidationResult(
                    "Giá trị giảm không được vượt quá 10.000.000.",
                    new[] { nameof(DiscountValue) });
            }

            if (MinOrderAmount > 99_999_999)
            {
                yield return new ValidationResult(
                    "Giá trị tối thiểu đơn hàng không được vượt quá 99.999.999.",
                    new[] { nameof(MinOrderAmount) });
            }

            if (UsageLimit.HasValue && UsageLimit.Value > 1_000_000)
            {
                yield return new ValidationResult(
                  "Số lần sử dụng không được vượt quá 1.000.000 lần.",
                  new[] { nameof(UsageLimit) });
            }

            if (StartDate < DateTime.Today)
            {
                yield return new ValidationResult(
                   "Ngày bắt đầu phải lớn hơn hoặc bằng ngày hiện tại.",
                   new[] { nameof(StartDate) });
            }

            if (StartDate >= EndDate)
            {
                yield return new ValidationResult(
                    "Ngày kết thúc phải lớn hơn ngày bắt đầu.",
                    new[] { nameof(EndDate) });
            }

            if (DiscountType == "percent" && DiscountValue.HasValue && DiscountValue.Value > 100)
            {
                yield return new ValidationResult(
                    "Giảm phần trăm không được vượt quá 100.",
                    new[] { nameof(DiscountValue) });
            }
        }
    }
}