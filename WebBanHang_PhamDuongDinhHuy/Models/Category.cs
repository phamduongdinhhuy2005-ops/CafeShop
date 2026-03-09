using System.ComponentModel.DataAnnotations;

namespace WebBanHang_PhamDuongDinhHuy.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(50)]
        [Display(Name = "Tên danh mục")]
        public required string Name { get; set; }  // ← thêm required

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        public List<Product>? Products { get; set; }
    }
}