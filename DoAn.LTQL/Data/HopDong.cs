using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema; // Phải có dòng này để dùng [Table]

namespace DoAn.LTQL.Data
{
	[Table("HopDong")]
	internal class HopDong
	{
		public int ID { get; set; }
		public DateTime NgayLap { get; set; }
		public int KhachHangID { get; set; }
		public int SanPhamID { get; set; }
		public int NhanVienID { get; set; }

		// --- ĐỔI HẾT decimal THÀNH double ---
		public decimal TongTien { get; set; }
		public decimal TraTruoc { get; set; }
		public decimal ConLai { get; set; }
		public double LaiSuat { get; set; } // Đổi luôn ông này về decimal
		public int KyHan { get; set; }
		public string TrangThai { get; set; }

		// Giữ nguyên mấy cái ForeignKey bên dưới...
		[ForeignKey("KhachHangID")]
		public virtual KhachHang KhachHang { get; set; }
		// ...
	}
}