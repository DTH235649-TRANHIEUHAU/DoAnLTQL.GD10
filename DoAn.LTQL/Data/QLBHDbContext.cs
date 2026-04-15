using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration; 

namespace DoAn.LTQL.Data
{
    internal class QLBHDbContext : DbContext
    {
        public DbSet<HangSanXuat> HangSanXuat { get; set; } 
        public DbSet<SanPham> SanPham { get; set; } 
        public DbSet<NhanVien> NhanVien { get; set; } 
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; } 
        public DbSet<HoaDon_ChiTiet> HoaDon_ChiTiet { get; set; } 
        public DbSet<LoaiSanPham> LoaiSanPham { get; set; }
		public virtual DbSet<HopDong> HopDong { get; set; }
		public virtual DbSet<ChiTietHopDong> ChiTietHopDong { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if (!optionsBuilder.IsConfigured)
			{
				// Ní dán trực tiếp chuỗi kết nối vào đây cho chắc cú 100%
				optionsBuilder.UseSqlServer(@"Server=DESKTOP-33RD74C\SQLEXPRESS; Database=QLBH_TraGop; Integrated Security=True; TrustServerCertificate=True");
			}
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// Ép kiểu: "Nè máy, bảng HopDong trong code là bảng HopDong trong SQL đó!"
			modelBuilder.Entity<HopDong>().ToTable("HopDong");

			// Tương tự cho bảng Chi Tiết
			modelBuilder.Entity<ChiTietHopDong>().ToTable("ChiTietHopDong");

			modelBuilder.Entity<HopDong>()
				.Property(h => h.LaiSuat)
				.HasColumnType("float"); // Bảo EF: "Cột này trong SQL là float đó, đừng cast bậy!"
		}
	}
}
