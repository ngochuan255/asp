namespace De1_TranVanAnh_980.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SanPham")]
    public partial class SanPham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Required(ErrorMessage = "Vui lòng nhập mã sản phẩm")]
        [Range(1, int.MaxValue, ErrorMessage = "Mã sản phẩm phải là số nguyên dương")]
        [Display(Name = "Mã sản phẩm")]
        public int MaSP { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(100, ErrorMessage = "Tên sản phẩm không được vượt quá 100 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string TenSP { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Số lượng")]
        public int? SoLuong { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập đơn giá")]
        [Range(0.01, 99999999.99, ErrorMessage = "Đơn giá phải lớn hơn 0 và nhỏ hơn 100,000,000")]
        [Display(Name = "Đơn giá")]
        public decimal? DonGia { get; set; }

        [StringLength(50, ErrorMessage = "Tên file ảnh không được vượt quá 50 ký tự")]
        [Display(Name = "Hình ảnh")]
        public string HinhAnh { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn hãng sản xuất")]
        [Display(Name = "Hãng sản xuất")]
        public int? MaHang { get; set; }

        public virtual HangSanXuat HangSanXuat { get; set; }
    }
}
