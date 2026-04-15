using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn.LTQL.Data
{
    public class HoaDon
    {
		public int ID { get; set; }
		public DateTime? NgayLap { get; set; }
		public int? NhanVienID { get; set; }
		public int? KhachHangID { get; set; }
		public int? HopDongID { get; set; }
		public decimal? TongTien { get; set; }

		// SỬA DÒNG NÀY: Bỏ chữ "HoaDon" đi, chỉ để là GhiChu thôi cho khớp SQL
		public string GhiChu { get; set; }
	}
}
