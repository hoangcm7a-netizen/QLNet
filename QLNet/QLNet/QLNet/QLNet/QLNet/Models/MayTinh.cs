namespace QLNet.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MayTinh")]
    public partial class MayTinh
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MayTinh()
        {
            LichSuDatHangs = new HashSet<LichSuDatHang>();
        }

        [Key]
        [StringLength(10)]
        public string MaMayTinh { get; set; }

        [StringLength(50)]
        public string LoaiMay { get; set; }

        [StringLength(50)]
        public string TrangThai { get; set; }

        public int? MaNguoiDung { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<LichSuDatHang> LichSuDatHangs { get; set; }

        public virtual NguoiDung NguoiDung { get; set; }
    }
}
