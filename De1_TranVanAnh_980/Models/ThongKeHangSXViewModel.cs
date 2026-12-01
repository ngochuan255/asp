using System.ComponentModel.DataAnnotations;

namespace De1_TranVanAnh_980.Models
{
    public class ThongKeHangSXViewModel
    {
        [Display(Name = "Mã hãng sản xuất")]
        public int MaHang { get; set; }

        [Display(Name = "Tên hãng sản xuất")]
        public string TenHang { get; set; }

        [Display(Name = "Số lượng sản phẩm")]
        public int SoLuongSanPham { get; set; }
    }
}
