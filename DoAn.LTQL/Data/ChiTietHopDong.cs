using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn.LTQL.Data
{
	[Table("ChiTietHopDong")]
	internal class ChiTietHopDong
	{
		public int ID { get; set; }
		public int HopDongID { get; set; }
		public int DotThanhToan { get; set; }
		public DateTime NgayHenTra { get; set; }

		// ĐỔI decimal THÀNH double ĐỂ KHỚP VỚI SQL FLOAT
		public decimal SoTienPhaiTra { get; set; }

		public DateTime? NgayThanhToanThucTe { get; set; }
		public string TrangThai { get; set; }
	}
}
