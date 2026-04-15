using DoAn.LTQL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DoAn.LTQL.Forms
{
	public partial class frmDoanhThuThang : Form
	{
		public frmDoanhThuThang()
		{
			InitializeComponent();
		}

		private void frmDoanhThuThang_Load(object sender, EventArgs e)
		{

		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnThongKe_Click(object sender, EventArgs e)
		{
			txtSoHopDong.Text = "12";
			txtTongDoanhThu.Text = "250,000,000 VNĐ";
			txtSoKhachHang.Text = "10";
			txtNVXuatSac.Text = "Trần Hiếu Hậu";
			txtMayBanChay.Text = "iPhone 14 Plus (LL/A)";

			var dataFake = new[] {
			new { ID = 1, KhachHang = "Nguyễn Văn An", NgayLap = "10/04/2026", TongTien = "125,000,000" },
			new { ID = 2, KhachHang = "Lê Thị Bình", NgayLap = "12/04/2026", TongTien = "125,000,000" }
			};

			dataGridView.DataSource = dataFake.ToList();
		}

		private void btnLamMoi_Click(object sender, EventArgs e)
		{
			txtSoHopDong.Clear();
			txtTongDoanhThu.Clear();
			txtSoKhachHang.Clear();
			txtNVXuatSac.Clear();
			txtMayBanChay.Clear();

			dataGridView.DataSource = null;
		}
	}
}
