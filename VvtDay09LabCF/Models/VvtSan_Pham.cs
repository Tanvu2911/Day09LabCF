using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VvtDay09LabCF.Models
{
    [Table("VvtSan_Pham")]
    public class VvtSan_Pham
    {
        [Key]
        public long vvtId {  get; set; }
        public string vvtMaSanPham {  get; set; }
        public string vvtTenSanPham { get; set; }
        public string vvtHinhAnh {  get; set; }
        public int vvtSoLuong {  get; set; }
        public decimal vvtDonGia {  get; set; }
        public long vvtLoaiSanPham { get; set; }
        public VvtLoai_San_Pham VvtLoai_San_Pham { get; set; }
    }
}
