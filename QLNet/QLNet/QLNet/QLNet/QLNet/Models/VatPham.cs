namespace QLNet.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VatPham")]
    public partial class VatPham
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public VatPham()
        {
            LichSuDatHangs = new HashSet<LichSuDatHang>();
        }

        [Key]
        public int MaVatPham { get; set; }

        [Required]
        [StringLength(100)]
        public string TenVatPham { get; set; }

        [StringLength(50)]
        public string LoaiVatPham { get; set; }

        [StringLength(255)]
        public string MoTa { get; set; }

        public decimal DonGia { get; set; }

        public DateTime? NgayTao { get; set; }

        public int? SoLuong { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<LichSuDatHang> LichSuDatHangs { get; set; }
    }
}
