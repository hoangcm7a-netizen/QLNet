using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace QLNet.Models
{
    public partial class DbModel : DbContext
    {
        public DbModel()
            : base("name=DbModel1")
        {
        }

        public virtual DbSet<LichSuDatHang> LichSuDatHangs { get; set; }
        public virtual DbSet<LichSuNapTien> LichSuNapTiens { get; set; }
        public virtual DbSet<MayTinh> MayTinhs { get; set; }
        public virtual DbSet<NguoiDung> NguoiDungs { get; set; }
        public virtual DbSet<QuanLy> QuanLies { get; set; }
        public virtual DbSet<VatPham> VatPhams { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LichSuDatHang>()
                .Property(e => e.ThanhTien)
                .HasPrecision(18, 0);

            modelBuilder.Entity<LichSuDatHang>()
                .Property(e => e.MaMayTinh)
                .IsUnicode(false);

            modelBuilder.Entity<LichSuNapTien>()
                .Property(e => e.SoTienNap)
                .HasPrecision(18, 0);

            modelBuilder.Entity<LichSuNapTien>()
                .Property(e => e.SoDuMoi)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MayTinh>()
                .Property(e => e.MaMayTinh)
                .IsUnicode(false);

            modelBuilder.Entity<NguoiDung>()
                .Property(e => e.TenNguoiDung)
                .IsUnicode(false);

            modelBuilder.Entity<NguoiDung>()
                .Property(e => e.MatKhau)
                .IsUnicode(false);

            modelBuilder.Entity<NguoiDung>()
                .Property(e => e.SoDienThoai)
                .IsUnicode(false);

            modelBuilder.Entity<NguoiDung>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<NguoiDung>()
                .Property(e => e.Tien)
                .HasPrecision(18, 0);

            modelBuilder.Entity<NguoiDung>()
                .HasMany(e => e.LichSuDatHangs)
                .WithRequired(e => e.NguoiDung)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<NguoiDung>()
                .HasMany(e => e.LichSuNapTiens)
                .WithRequired(e => e.NguoiDung)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<QuanLy>()
                .Property(e => e.TenDangNhap)
                .IsUnicode(false);

            modelBuilder.Entity<QuanLy>()
                .Property(e => e.MatKhau)
                .IsUnicode(false);

            modelBuilder.Entity<QuanLy>()
                .Property(e => e.Email)
                .IsUnicode(false);

            modelBuilder.Entity<VatPham>()
                .Property(e => e.DonGia)
                .HasPrecision(18, 0);

            modelBuilder.Entity<VatPham>()
                .HasMany(e => e.LichSuDatHangs)
                .WithRequired(e => e.VatPham)
                .WillCascadeOnDelete(false);
        }
    }
}
