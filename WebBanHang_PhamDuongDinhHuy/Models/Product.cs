using System.ComponentModel.DataAnnotations;

namespace WebBanHang_PhamDuongDinhHuy.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(100)]
        [Display(Name = "Tên sản phẩm")]
        public required string Name { get; set; }  // ← thêm required

        [Required(ErrorMessage = "Giá không được để trống")]
        [Range(0.01, 10000000)]
        [Display(Name = "Giá")]
        public decimal Price { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Hình ảnh")]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}