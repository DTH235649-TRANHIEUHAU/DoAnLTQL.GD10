using DoAn.LTQL.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace DoAn.LTQL.Forms
{
	public partial class frmHoaDon_ChiTiet : Form
	{

		QLBHDbContext context = new QLBHDbContext();

		public int id { get; set; }

		public frmHoaDon_ChiTiet()
		{
			InitializeComponent();
		}

		private void LoadComboHopDong()
		{
			using (var db = new QLBHDbContext())
			{
				cboHopDong.DataSource = db.HopDong.ToList();
				cboHopDong.DisplayMember = "ID";
				cboHopDong.ValueMember = "ID";
				cboHopDong.SelectedIndex = -1;
			}
		}

		private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
		{
			LoadComboHopDong();

			txtKhachHang.ReadOnly = true;
			txtNhanVien.ReadOnly = true;
			txtTongTien.ReadOnly = true;
			txtKhachHang.BackColor = Color.LightGray;
		}


		private void DinhDangLuoi()
		{
			dataGridView.Columns[0].HeaderText = "Mã Sản Phẩm";
			dataGridView.Columns[1].HeaderText = "Số Lượng";
			dataGridView.Columns[2].HeaderText = "Đơn Giá";
			dataGridView.Columns[3].HeaderText = "Thành Tiền";

			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		}

		private void cboHopDong_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cboHopDong.SelectedValue == null || !(cboHopDong.SelectedValue is int)) return;
			int maHD = (int)cboHopDong.SelectedValue;

			using (var db = new QLBHDbContext())
			{
				var data = (from hd in db.HopDong
							join kh in db.KhachHang on hd.KhachHangID equals kh.ID
							join sp in db.SanPham on hd.SanPhamID equals sp.ID
							where hd.ID == maHD
							select new
							{
								TenKH = kh.HoVaTen,     
								TenSP = sp.TenSanPham,  
								Gia = sp.DonGia,        
								MaSP = sp.ID
							}).FirstOrDefault();

				if (data != null)
				{
					txtKhachHang.Text = data.TenKH;
					txtNhanVien.Text = "Trần Hiếu Hậu";

					dataGridView.Rows.Clear();
					dataGridView.Rows.Add(data.MaSP, data.TenSP, data.Gia, 1, data.Gia);

					txtTongTien.Text = data.Gia.ToString("N0");
				}
			}
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			try
			{
				using (var db = new QLBHDbContext())
				{
					var hdMoi = new HoaDon
					{
						NgayLap = DateTime.Now,
						HopDongID = (int)cboHopDong.SelectedValue,
						GhiChu = txtGhiChu.Text,
					};
					db.HoaDon.Add(hdMoi);
					db.SaveChanges();

					var ct = new HoaDon_ChiTiet
					{
						HoaDonID = hdMoi.ID,
						SanPhamID = int.Parse(dataGridView.Rows[0].Cells[0].Value.ToString()),
						SoLuongBan = 1,
						DonGiaBan = double.Parse(dataGridView.Rows[0].Cells[2].Value.ToString())
					};
					db.HoaDon_ChiTiet.Add(ct);
					db.SaveChanges();

					MessageBox.Show("Đã lưu thành công!", "Thành công");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message);
			}
		}

		private void btnHuy_Click(object sender, EventArgs e)
		{
			cboHopDong.SelectedIndex = -1;
			txtKhachHang.Clear();
			txtGhiChu.Clear();
			txtTongTien.Clear();
			dataGridView.Rows.Clear();
		}

		private void btnXuat_Click(object sender, EventArgs e)
		{
			if (dataGridView.Rows.Count == 0)
			{
				MessageBox.Show("Chưa có dữ liệu để xuất Excel!", "Thông báo");
				return;
			}

			try
			{
				Excel.Application exApp = new Excel.Application();
				Excel.Workbook exBook = exApp.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet);
				Excel.Worksheet exSheet = (Excel.Worksheet)exBook.Worksheets[1];

				// 1. Xuất tiêu đề cột
				for (int i = 0; i < dataGridView.Columns.Count; i++)
				{
					exSheet.Cells[1, i + 1] = dataGridView.Columns[i].HeaderText;
				}

				// 2. Xuất dữ liệu từ lưới
				for (int i = 0; i < dataGridView.Rows.Count; i++)
				{
					for (int j = 0; j < dataGridView.Columns.Count; j++)
					{
						if (dataGridView.Rows[i].Cells[j].Value != null)
						{
							exSheet.Cells[i + 2, j + 1] = dataGridView.Rows[i].Cells[j].Value.ToString();
						}
					}
				}

				exApp.Visible = true; // Hiện file Excel lên cho ní xem luôn
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi xuất Excel rồi: " + ex.Message);
			}
		}


		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnThem_Click(object sender, EventArgs e)
		{
			cboHopDong.SelectedIndex = -1;

			// 2. Xóa sạch các ô TextBox
			txtKhachHang.Clear();
			txtGhiChu.Clear();
			txtTongTien.Clear();

			// 3. Xóa hết dữ liệu trong bảng chi tiết
			dataGridView.Rows.Clear();

			// 4. Đưa con trỏ vào ô chọn Hợp đồng để bắt đầu cái mới cho lẹ
			cboHopDong.Focus();

			// 5. Hiện thông báo nhẹ nhàng (tùy ní, không cần cũng được)
			// MessageBox.Show("Mời ní chọn Hợp đồng mới để lập hóa đơn nha!", "Thông báo");
		}

	}
}
