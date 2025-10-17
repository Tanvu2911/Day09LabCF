using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VvtDay09LabCF.Models
{
    [Table("VvtLoai_San_Pham")]
    public class VvtLoai_San_Pham
    {
        [Key]
        public long vvtId {  get; set; }
        [StringLength(50)]
        public string vvtMaLoai {  get; set; }
        [StringLength(50)]
        public string vvtTenLoai {  get; set; }
        public bool vvtTrangThai {  get; set; }
        public ICollection<VvtSan_Pham> VvtSan_Phams { get; set; } = new HashSet<VvtSan_Pham>();


    }
}
