namespace QLNet.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LichSuDatHang")]
    public partial class LichSuDatHang
    {
        [Key]
        public int MaDatHang { get; set; }

        public int MaVatPham { get; set; }

        public int SoLuong { get; set; }

        public decimal ThanhTien { get; set; }

        public int MaNguoiDung { get; set; }

        [StringLength(10)]
        public string MaMayTinh { get; set; }

        public DateTime? ThoiGian { get; set; }

        public virtual MayTinh MayTinh { get; set; }

        public virtual NguoiDung NguoiDung { get; set; }

        public virtual VatPham VatPham { get; set; }
    }
}
