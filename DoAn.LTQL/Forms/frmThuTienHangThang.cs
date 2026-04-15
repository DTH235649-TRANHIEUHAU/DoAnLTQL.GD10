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

namespace DoAn.LTQL.Forms
{
	public partial class frmThuTienHangThang : Form
	{
		public frmThuTienHangThang()
		{
			InitializeComponent();
		}

		private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (dataGridView.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
			{
				string trangThai = e.Value.ToString();

				if (trangThai == "Đã đóng")
				{
					e.CellStyle.ForeColor = Color.ForestGreen;
					e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
				}
				else if (trangThai == "Chưa đóng")
				{
					e.CellStyle.ForeColor = Color.Crimson;
				}
			}
		}

		private void btnTim_Click(object sender, EventArgs e)
		{
			string tuKhoa = txtTim.Text.Trim();
			if (string.IsNullOrEmpty(tuKhoa)) return;

			try
			{
				using (var db = new QLBHDbContext())
				{
					var hd = db.HopDong.AsNoTracking().Include(h => h.KhachHang)
							   .AsEnumerable()
							   .FirstOrDefault(h => h.ID.ToString() == tuKhoa ||
											  (h.KhachHang != null && h.KhachHang.HoVaTen.ToLower().Contains(tuKhoa.ToLower())));

					if (hd != null)
					{
						txtTenKhachHang.Text = hd.KhachHang?.HoVaTen ?? "";

						var dsKyTra = db.ChiTietHopDong.AsNoTracking()
										.Where(ct => ct.HopDongID == hd.ID)
										.OrderBy(ct => ct.DotThanhToan).ToList();

						dataGridView.Rows.Clear();
						foreach (var ky in dsKyTra)
						{
							dataGridView.Rows.Add(ky.DotThanhToan, ky.NgayHenTra.ToString("dd/MM/yyyy"),
								ky.NgayThanhToanThucTe?.ToString("dd/MM/yyyy") ?? "",
								ky.SoTienPhaiTra.ToString("N0"), ky.TrangThai);
						}

						var kyCanThu = dsKyTra.FirstOrDefault(k => k.TrangThai == "Chưa đóng");
						if (kyCanThu != null)
						{
							cboKyHenTra.Text = kyCanThu.DotThanhToan.ToString();
							txtNgayHenTra.Text = kyCanThu.NgayHenTra.ToString("dd/MM/yyyy");
							txtSoTienDinhKy.Text = kyCanThu.SoTienPhaiTra.ToString("N0");

							decimal tienPhat = (DateTime.Now.Date > kyCanThu.NgayHenTra.Date) ? 100000m : 0m;
							txtTienPhat.Text = tienPhat.ToString("N0");
							txtTongThu.Text = (kyCanThu.SoTienPhaiTra + tienPhat).ToString("N0");
						}
					}
					else { MessageBox.Show("Hổng thấy ai hết ní!"); }
				}
			}
			catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
		}

		private void btnXacNhan_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(cboKyHenTra.Text) || string.IsNullOrEmpty(txtTim.Text))
			{
				MessageBox.Show("Vui lòng tìm mã hợp đồng và chọn kỳ cần đóng trước nha ní!", "Thông Báo");
				return;
			}
			if (!int.TryParse(txtTim.Text, out int maHD)) return;
			int kyThanhToan = int.Parse(cboKyHenTra.Text);

			using (var db = new QLBHDbContext())
			{

				var kyCanThu = db.ChiTietHopDong.FirstOrDefault(ct => ct.HopDongID == maHD && ct.DotThanhToan == kyThanhToan);

				if (kyCanThu != null && kyCanThu.TrangThai == "Chưa đóng")
				{
					kyCanThu.TrangThai = "Đã đóng";
					kyCanThu.NgayThanhToanThucTe = DateTime.Now;

				
					var hopDong = db.HopDong.FirstOrDefault(h => h.ID == maHD);
					if (hopDong != null)
					{ 
						hopDong.ConLai -= kyCanThu.SoTienPhaiTra;

						
						if (hopDong.ConLai <= 0)
						{
							hopDong.ConLai = 0; 
							hopDong.TrangThai = "Đã hoàn thành";
						}
					}

					db.SaveChanges();

					MessageBox.Show($"Thu tiền thành công Kỳ {kyThanhToan}!\nLịch sử đóng tiền đã được cập nhật.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

					btnTim_Click(sender, e);
				}
				else
				{
					MessageBox.Show("Kỳ này đã đóng tiền rồi hoặc thông tin không chính xác!", "Lỗi");
				}
			}
		}

		private void btnHuy_Click(object sender, EventArgs e)
		{
			txtTim.Clear();

			dataGridView.Rows.Clear();
			cboKyHenTra.SelectedIndex = -1;

			cboKyHenTra.Text = "";
			txtNgayHenTra.Clear();
			txtTienPhat.Clear();
			txtTongThu.Clear();
			txtTenKhachHang.Clear();

			txtTim.Focus();
		}

		private void frmThuTienHangThang_Load(object sender, EventArgs e)
		{
			btnHuy_Click(sender, e);
		}

		private void cboKyHenTra_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cboKyHenTra.SelectedItem == null) return;
			int kyChon = int.Parse(cboKyHenTra.Text);
			int maHD = int.Parse(txtTim.Text);

			using (var db = new QLBHDbContext())
			{
				var kyData = db.ChiTietHopDong.FirstOrDefault(ct => ct.HopDongID == maHD && ct.DotThanhToan == kyChon);

				if (kyData != null)
				{
					txtNgayHenTra.Text = kyData.NgayHenTra.ToString("dd/MM/yyyy");
					txtSoTienDinhKy.Text = kyData.SoTienPhaiTra.ToString("N0");

					decimal tienPhat = (DateTime.Now.Date > kyData.NgayHenTra.Date) ? 100000m : 0m;
					txtTienPhat.Text = tienPhat.ToString("N0");
					txtTongThu.Text = (kyData.SoTienPhaiTra + tienPhat).ToString("N0");
				}
			}
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
