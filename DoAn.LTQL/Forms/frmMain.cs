using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn.LTQL.Forms
{
	public partial class frmMain : Form
	{
		public bool QuyenHan;
		public string TenNhanVienDN { get; set; }

		public frmMain()
		{
			InitializeComponent();
		}

		private void MoFormCon(Form formCon)
		{
			if (pnlGiua.Controls.Count > 0)
				pnlGiua.Controls.Clear();

			formCon.TopLevel = false;
			formCon.FormBorderStyle = FormBorderStyle.None;
			formCon.Dock = DockStyle.Fill;

			pnlGiua.Controls.Add(formCon);
			pnlGiua.Tag = formCon;
			formCon.Show();
		}

		private void mnuThoat_Click(object sender, EventArgs e)
		{
			DialogResult dr = MessageBox.Show("Bạn có muốn thoát ?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dr == DialogResult.Yes)
			{
				Application.Exit();
			}
		}

		private void mnuDangXuat_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Bạn có chắc muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (result == DialogResult.Yes)
			{
				QuyenHan = false;
				this.Hide();
				frmDangNhap loginForm = new frmDangNhap();
				loginForm.ShowDialog();

				if (loginForm.DialogResult == DialogResult.OK)
				{
					this.Show();
					frmMain_Load(sender, e);
				}
				else
				{
					Application.Exit();
				}
			}
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			lblThoiGian.Text = "Hệ thống: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
		}

		private void frmMain_Load(object sender, EventArgs e)
		{
			if (QuyenHan == false)
			{
				mnuDanhMuc.Enabled = false;
				mnuBaoCaoThongKe.Enabled = false;
			}
			else
			{
				mnuDanhMuc.Enabled = true;
				mnuBaoCaoThongKe.Enabled = true;
			}

			if (!string.IsNullOrEmpty(TenNhanVienDN))
			{
				toolStripStatusLabel1.Text = "Nhân viên: " + TenNhanVienDN;
			}
		}

		private void mnuSanPham_Click(object sender, EventArgs e)
		{
			frmSanPham f = new frmSanPham();
			f.TopLevel = false;
			f.FormBorderStyle = FormBorderStyle.None;
			f.Dock = DockStyle.Fill;

			pnlGiua.Controls.Clear();
			pnlGiua.Controls.Add(f);

			f.Show();
		}

		private void mnuKhachHang_Click(object sender, EventArgs e)
		{
			frmKhachHang f = new frmKhachHang();

			f.TopLevel = false;
			f.FormBorderStyle = FormBorderStyle.None;
			f.Dock = DockStyle.Fill;

			pnlGiua.Controls.Clear();

			pnlGiua.Controls.Add(f);
			f.Show();
		}

		private void mnuNhanVien_Click(object sender, EventArgs e)
		{
			frmNhanVien f = new frmNhanVien();

			f.TopLevel = false;
			f.FormBorderStyle = FormBorderStyle.None;
			f.Dock = DockStyle.Fill;

			pnlGiua.Controls.Clear();

			pnlGiua.Controls.Add(f);
			f.Show();
		}

		private void mnuLoaiSanPham_Click(object sender, EventArgs e)
		{
			frmLoaiSanPham f = new frmLoaiSanPham(); 

			f.TopLevel = false;
			f.FormBorderStyle = FormBorderStyle.None;
			f.Dock = DockStyle.Fill;

			pnlGiua.Controls.Clear();

			pnlGiua.Controls.Add(f);
			f.Show();
		}


		private void mnuLapHopDongMoi_Click_1(object sender, EventArgs e)
		{
			if (pnlGiua.Controls.Count > 0)
			{
				pnlGiua.Controls.Clear();
			}

			frmLapHopDong f = new frmLapHopDong();

			f.TopLevel = false;
			f.Dock = DockStyle.Fill; 
			f.FormBorderStyle = FormBorderStyle.None; 

			pnlGiua.Controls.Add(f);
			f.Show();
		}

		private void mnuDanhSachHopDong_Click(object sender, EventArgs e)
		{
			frmDanhSachHopDong f = new frmDanhSachHopDong();

			f.TopLevel = false;
			f.FormBorderStyle = FormBorderStyle.None;
			f.Dock = DockStyle.Fill;

			pnlGiua.Controls.Clear();
			pnlGiua.Controls.Add(f);

			f.Show();
		}

		private void mnuThuTienDinhKy_Click(object sender, EventArgs e)
		{
			frmThuTienHangThang f = new frmThuTienHangThang();

			f.TopLevel = false;
			f.FormBorderStyle = FormBorderStyle.None;
			f.Dock = DockStyle.Fill;

			pnlGiua.Controls.Clear();

			pnlGiua.Controls.Add(f);
			f.Show();
		}

		private void mnuDoiMatKhau_Click(object sender, EventArgs e)
		{
			Form frm = Application.OpenForms["frmDoiMatKhau"];

			if (frm == null)
			{
				frmDoiMatKhau f = new frmDoiMatKhau();
				f.StartPosition = FormStartPosition.CenterScreen;

				f.ShowDialog();
			}
			else
			{
				frm.Activate();
			}
		}

		private void mnuHoaDon_Click(object sender, EventArgs e)
		{
			frmHoaDon f = new frmHoaDon();

			f.TopLevel = false;
			f.FormBorderStyle = FormBorderStyle.None;
			f.Dock = DockStyle.Fill;

			pnlGiua.Controls.Clear();
			pnlGiua.Controls.Add(f);

			f.Show();
		}

		private void mnuDoanhThuThang_Click(object sender, EventArgs e)
		{
			frmDoanhThuThang f = new frmDoanhThuThang();

			f.TopLevel = false;
			f.FormBorderStyle = FormBorderStyle.None; 
			f.Dock = DockStyle.Fill; 

			pnlGiua.Controls.Clear(); 
			pnlGiua.Controls.Add(f);

			f.Show();
		}

		private void mnuThongTinPhanMem_Click(object sender, EventArgs e)
		{
			frmThongTinPhanMem frm = new frmThongTinPhanMem();
			frm.StartPosition = FormStartPosition.CenterParent;
			frm.ShowDialog();
		}

		private void mnuHuongDanSuDung_Click(object sender, EventArgs e)
		{
			ProcessStartInfo psi = new ProcessStartInfo
			{
				FileName = "Huongdansudung.docx.doc",
				UseShellExecute = true
			};
			Process.Start(psi);
		}

		private void mnuDanhSachNoXau_Click(object sender, EventArgs e)
		{
			frmDanhSachNoXau f = new frmDanhSachNoXau();
			f.TopLevel = false;
			f.FormBorderStyle = FormBorderStyle.None; 
			f.Dock = DockStyle.Fill; 

			pnlGiua.Controls.Clear();
			pnlGiua.Controls.Add(f);

			f.Show();
		}
	}
}
