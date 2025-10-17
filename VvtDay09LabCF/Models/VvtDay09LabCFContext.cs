using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace VvtDay09LabCF.Models
{
    public class VvtDay09LabCFContext :DbContext
    {
        public VvtDay09LabCFContext(DbContextOptions<VvtDay09LabCFContext> options):base(options)
        {

        }
        public DbSet<VvtSan_Pham> vvtSan_Phams { get; set; }
        public DbSet<VvtLoai_San_Pham> vvtLoai_San_Phams { get; set; }
    }
}
