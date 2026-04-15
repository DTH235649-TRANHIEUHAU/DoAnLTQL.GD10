using DoAn.LTQL.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn.LTQL.Forms
{
	public partial class frmDanhSachHopDong : Form
	{
		public frmDanhSachHopDong()
		{
			InitializeComponent();
		}

		private void LoadHopDong()
		{
			using (var db = new QLBHDbContext())
			{
				var ds = db.HopDong.Select(h => new
				{
					MaHD = h.ID,
					KhachHang = h.KhachHang.HoVaTen,
					NgayLap = h.NgayLap,
					TongTien = h.TongTien,
					ConNo = h.ConLai,
					TrangThai = h.TrangThai
				}).ToList();

				dgvHopDong.DataSource = ds;

				dgvHopDong.Columns["MaHD"].HeaderText = "Mã HĐ";
				dgvHopDong.Columns["KhachHang"].HeaderText = "Khách Hàng";
				dgvHopDong.Columns["NgayLap"].HeaderText = "Ngày Lập";
				dgvHopDong.Columns["TongTien"].HeaderText = "Tổng Tiền";
				dgvHopDong.Columns["ConNo"].HeaderText = "Còn Nợ";
				dgvHopDong.Columns["TrangThai"].HeaderText = "Trạng Thái";
				dgvHopDong.Columns["TongTien"].DefaultCellStyle.Format = "N0";
				dgvHopDong.Columns["ConNo"].DefaultCellStyle.Format = "N0";
			}
		}

		private void frmDanhSachHopDong_Load(object sender, EventArgs e)
		{
			LoadHopDong();
		}

		private void dgvHopDong_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				int maHD = int.Parse(dgvHopDong.Rows[e.RowIndex].Cells[0].Value.ToString());

				using (var db = new QLBHDbContext())
				{
					var lich = db.ChiTietHopDong
								 .Where(ct => ct.HopDongID == maHD)
								 .OrderBy(ct => ct.DotThanhToan)
								 .Select(ct => new
								 {
									 Kỳ = ct.DotThanhToan,
									 Ngày_Hẹn = ct.NgayHenTra,
									 Số_Tiền = ct.SoTienPhaiTra,
									 Trạng_Thái = ct.TrangThai
								 }).ToList();

					dgvChiTiet.DataSource = lich;

					dgvChiTiet.Columns["Số_Tiền"].DefaultCellStyle.Format = "N0";
				}
			}
			
		}


		private void btnTim_Click(object sender, EventArgs e)
		{
			string search = txtTim.Text.ToLower().Trim();
			if (string.IsNullOrEmpty(search))
			{
				LoadHopDong();
				return;
			}

			using (var db = new QLBHDbContext())
			{
				var ketQua = db.HopDong
					.Where(h => h.KhachHang.HoVaTen.ToLower().Contains(search) || h.ID.ToString() == search)
					.Select(h => new
					{
						MaHD = h.ID,
						KhachHang = h.KhachHang.HoVaTen,
						NgayLap = h.NgayLap,
						TongTien = h.TongTien,
						ConNo = h.ConLai,
						TrangThai = h.TrangThai
					}).ToList();

				dgvHopDong.DataSource = ketQua;
			}
		}

		private void btnXoa_Click_1(object sender, EventArgs e)
		{
			if (dgvHopDong.CurrentRow == null) return;

			string trangThai = dgvHopDong.CurrentRow.Cells["TrangThai"].Value.ToString();

			if (trangThai == "Đang thực hiện")
			{
				MessageBox.Show("Hợp đồng này khách đang trả góp, không được xóa ngang xương nha ní!", "Cảnh báo");
				return;
			}
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			var result = MessageBox.Show("Bạn có chắc muốn đóng danh sách hợp đồng không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result == DialogResult.Yes)
			{
				this.Close();
			}
		}

		private void btnLamMoi_Click(object sender, EventArgs e)
		{
			txtTim.Clear(); 
			LoadHopDong(); 
			dgvChiTiet.DataSource = null;
		}

	}
}
