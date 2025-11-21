namespace QLNet.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LichSuNapTien")]
    public partial class LichSuNapTien
    {
        [Key]
        public int MaGiaoDich { get; set; }

        public int MaNguoiDung { get; set; }

        public DateTime? ThoiGian { get; set; }

        public decimal SoTienNap { get; set; }

        public decimal SoDuMoi { get; set; }

        public virtual NguoiDung NguoiDung { get; set; }
    }
}
