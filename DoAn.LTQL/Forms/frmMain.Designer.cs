namespace DoAn.LTQL.Forms
{
	partial class frmMain
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
			menuStrip1 = new MenuStrip();
			mnuHeThong = new ToolStripMenuItem();
			mnuDangXuat = new ToolStripMenuItem();
			mnuDoiMatKhau = new ToolStripMenuItem();
			mnuThoat = new ToolStripMenuItem();
			mnuDanhMuc = new ToolStripMenuItem();
			mnuNhanVien = new ToolStripMenuItem();
			mnuKhachHang = new ToolStripMenuItem();
			mnuSanPham = new ToolStripMenuItem();
			mnuLoaiSanPham = new ToolStripMenuItem();
			mnuNghiepVu = new ToolStripMenuItem();
			mnuLapHopDongMoi = new ToolStripMenuItem();
			mnuDanhSachHopDong = new ToolStripMenuItem();
			mnuThuTienDinhKy = new ToolStripMenuItem();
			mnuHoaDon = new ToolStripMenuItem();
			mnuBaoCaoThongKe = new ToolStripMenuItem();
			mnuDoanhThuThang = new ToolStripMenuItem();
			mnuDanhSachNoXau = new ToolStripMenuItem();
			thôngTinPhầnMềmToolStripMenuItem1 = new ToolStripMenuItem();
			mnuHuongDanSuDung = new ToolStripMenuItem();
			mnuThongTinPhanMem = new ToolStripMenuItem();
			statusStrip1 = new StatusStrip();
			toolStripStatusLabel1 = new ToolStripStatusLabel();
			toolStripStatusLabel2 = new ToolStripStatusLabel();
			toolStripStatusLabel3 = new ToolStripStatusLabel();
			lblThoiGian = new ToolStripStatusLabel();
			timer1 = new System.Windows.Forms.Timer(components);
			panel1 = new Panel();
			panel2 = new Panel();
			pnlGiua = new Panel();
			menuStrip1.SuspendLayout();
			statusStrip1.SuspendLayout();
			panel1.SuspendLayout();
			panel2.SuspendLayout();
			SuspendLayout();
			// 
			// menuStrip1
			// 
			menuStrip1.ImageScalingSize = new Size(24, 24);
			menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuDanhMuc, mnuNghiepVu, mnuBaoCaoThongKe, thôngTinPhầnMềmToolStripMenuItem1 });
			menuStrip1.Location = new Point(0, 0);
			menuStrip1.Name = "menuStrip1";
			menuStrip1.Size = new Size(1258, 33);
			menuStrip1.TabIndex = 0;
			menuStrip1.Text = "menuStrip1";
			// 
			// mnuHeThong
			// 
			mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangXuat, mnuDoiMatKhau, mnuThoat });
			mnuHeThong.Name = "mnuHeThong";
			mnuHeThong.Size = new Size(103, 29);
			mnuHeThong.Text = "Hệ thống";
			// 
			// mnuDangXuat
			// 
			mnuDangXuat.Name = "mnuDangXuat";
			mnuDangXuat.Size = new Size(221, 34);
			mnuDangXuat.Text = "Đăng xuất";
			mnuDangXuat.Click += mnuDangXuat_Click;
			// 
			// mnuDoiMatKhau
			// 
			mnuDoiMatKhau.Name = "mnuDoiMatKhau";
			mnuDoiMatKhau.Size = new Size(221, 34);
			mnuDoiMatKhau.Text = "Đổi mật khẩu";
			mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
			// 
			// mnuThoat
			// 
			mnuThoat.Name = "mnuThoat";
			mnuThoat.Size = new Size(221, 34);
			mnuThoat.Text = "Thoát";
			mnuThoat.Click += mnuThoat_Click;
			// 
			// mnuDanhMuc
			// 
			mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuNhanVien, mnuKhachHang, mnuSanPham, mnuLoaiSanPham });
			mnuDanhMuc.Name = "mnuDanhMuc";
			mnuDanhMuc.Size = new Size(109, 29);
			mnuDanhMuc.Text = "Danh mục";
			// 
			// mnuNhanVien
			// 
			mnuNhanVien.Name = "mnuNhanVien";
			mnuNhanVien.Size = new Size(229, 34);
			mnuNhanVien.Text = "Nhân viên";
			mnuNhanVien.Click += mnuNhanVien_Click;
			// 
			// mnuKhachHang
			// 
			mnuKhachHang.Name = "mnuKhachHang";
			mnuKhachHang.Size = new Size(229, 34);
			mnuKhachHang.Text = "Khách hàng";
			mnuKhachHang.Click += mnuKhachHang_Click;
			// 
			// mnuSanPham
			// 
			mnuSanPham.Name = "mnuSanPham";
			mnuSanPham.Size = new Size(229, 34);
			mnuSanPham.Text = "Sản phẩm";
			mnuSanPham.Click += mnuSanPham_Click;
			// 
			// mnuLoaiSanPham
			// 
			mnuLoaiSanPham.Name = "mnuLoaiSanPham";
			mnuLoaiSanPham.Size = new Size(229, 34);
			mnuLoaiSanPham.Text = "Loại sản phẩm";
			mnuLoaiSanPham.Click += mnuLoaiSanPham_Click;
			// 
			// mnuNghiepVu
			// 
			mnuNghiepVu.DropDownItems.AddRange(new ToolStripItem[] { mnuLapHopDongMoi, mnuDanhSachHopDong, mnuThuTienDinhKy, mnuHoaDon });
			mnuNghiepVu.Name = "mnuNghiepVu";
			mnuNghiepVu.Size = new Size(110, 29);
			mnuNghiepVu.Text = "Nghiệp vụ";
			// 
			// mnuLapHopDongMoi
			// 
			mnuLapHopDongMoi.Name = "mnuLapHopDongMoi";
			mnuLapHopDongMoi.Size = new Size(281, 34);
			mnuLapHopDongMoi.Text = "Lập hợp đồng mới";
			mnuLapHopDongMoi.Click += mnuLapHopDongMoi_Click_1;
			// 
			// mnuDanhSachHopDong
			// 
			mnuDanhSachHopDong.Name = "mnuDanhSachHopDong";
			mnuDanhSachHopDong.Size = new Size(281, 34);
			mnuDanhSachHopDong.Text = "Danh sách hợp đồng";
			mnuDanhSachHopDong.Click += mnuDanhSachHopDong_Click;
			// 
			// mnuThuTienDinhKy
			// 
			mnuThuTienDinhKy.Name = "mnuThuTienDinhKy";
			mnuThuTienDinhKy.Size = new Size(281, 34);
			mnuThuTienDinhKy.Text = "Thu tiền định kỳ";
			mnuThuTienDinhKy.Click += mnuThuTienDinhKy_Click;
			// 
			// mnuHoaDon
			// 
			mnuHoaDon.Name = "mnuHoaDon";
			mnuHoaDon.Size = new Size(281, 34);
			mnuHoaDon.Text = "Hóa đơn";
			mnuHoaDon.Click += mnuHoaDon_Click;
			// 
			// mnuBaoCaoThongKe
			// 
			mnuBaoCaoThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuDoanhThuThang, mnuDanhSachNoXau });
			mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
			mnuBaoCaoThongKe.Size = new Size(182, 29);
			mnuBaoCaoThongKe.Text = "Báo cáo - Thống kê";
			// 
			// mnuDoanhThuThang
			// 
			mnuDoanhThuThang.Name = "mnuDoanhThuThang";
			mnuDoanhThuThang.Size = new Size(270, 34);
			mnuDoanhThuThang.Text = "Doanh thu tháng";
			mnuDoanhThuThang.Click += mnuDoanhThuThang_Click;
			// 
			// mnuDanhSachNoXau
			// 
			mnuDanhSachNoXau.Name = "mnuDanhSachNoXau";
			mnuDanhSachNoXau.Size = new Size(270, 34);
			mnuDanhSachNoXau.Text = "Danh sách nợ xấu";
			mnuDanhSachNoXau.Click += mnuDanhSachNoXau_Click;
			// 
			// thôngTinPhầnMềmToolStripMenuItem1
			// 
			thôngTinPhầnMềmToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDanSuDung, mnuThongTinPhanMem });
			thôngTinPhầnMềmToolStripMenuItem1.Name = "thôngTinPhầnMềmToolStripMenuItem1";
			thôngTinPhầnMềmToolStripMenuItem1.Size = new Size(195, 29);
			thôngTinPhầnMềmToolStripMenuItem1.Text = "Thông tin phần mềm";
			// 
			// mnuHuongDanSuDung
			// 
			mnuHuongDanSuDung.Name = "mnuHuongDanSuDung";
			mnuHuongDanSuDung.Size = new Size(281, 34);
			mnuHuongDanSuDung.Text = "Hướng dẫn sử dụng";
			mnuHuongDanSuDung.Click += mnuHuongDanSuDung_Click;
			// 
			// mnuThongTinPhanMem
			// 
			mnuThongTinPhanMem.Name = "mnuThongTinPhanMem";
			mnuThongTinPhanMem.Size = new Size(281, 34);
			mnuThongTinPhanMem.Text = "Thông tin phần mềm";
			mnuThongTinPhanMem.Click += mnuThongTinPhanMem_Click;
			// 
			// statusStrip1
			// 
			statusStrip1.ImageScalingSize = new Size(24, 24);
			statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2, toolStripStatusLabel3, lblThoiGian });
			statusStrip1.Location = new Point(0, 10);
			statusStrip1.Name = "statusStrip1";
			statusStrip1.Size = new Size(1258, 32);
			statusStrip1.TabIndex = 1;
			statusStrip1.Text = "statusStrip1";
			// 
			// toolStripStatusLabel1
			// 
			toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			toolStripStatusLabel1.Size = new Size(144, 25);
			toolStripStatusLabel1.Text = "Chưa đăng nhập";
			// 
			// toolStripStatusLabel2
			// 
			toolStripStatusLabel2.Name = "toolStripStatusLabel2";
			toolStripStatusLabel2.Size = new Size(0, 25);
			// 
			// toolStripStatusLabel3
			// 
			toolStripStatusLabel3.Name = "toolStripStatusLabel3";
			toolStripStatusLabel3.Size = new Size(993, 25);
			toolStripStatusLabel3.Spring = true;
			// 
			// lblThoiGian
			// 
			lblThoiGian.IsLink = true;
			lblThoiGian.Name = "lblThoiGian";
			lblThoiGian.Size = new Size(106, 25);
			lblThoiGian.Text = "© 2024 FIT ";
			// 
			// timer1
			// 
			timer1.Enabled = true;
			timer1.Interval = 1000;
			timer1.Tick += timer1_Tick;
			// 
			// panel1
			// 
			panel1.Controls.Add(menuStrip1);
			panel1.Dock = DockStyle.Top;
			panel1.Location = new Point(0, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(1258, 44);
			panel1.TabIndex = 3;
			// 
			// panel2
			// 
			panel2.Controls.Add(statusStrip1);
			panel2.Dock = DockStyle.Bottom;
			panel2.Location = new Point(0, 622);
			panel2.Name = "panel2";
			panel2.Size = new Size(1258, 42);
			panel2.TabIndex = 4;
			// 
			// pnlGiua
			// 
			pnlGiua.BackgroundImage = (Image)resources.GetObject("pnlGiua.BackgroundImage");
			pnlGiua.BackgroundImageLayout = ImageLayout.Stretch;
			pnlGiua.Dock = DockStyle.Fill;
			pnlGiua.Location = new Point(0, 44);
			pnlGiua.Name = "pnlGiua";
			pnlGiua.Size = new Size(1258, 578);
			pnlGiua.TabIndex = 5;
			// 
			// frmMain
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			BackgroundImageLayout = ImageLayout.Stretch;
			ClientSize = new Size(1258, 664);
			Controls.Add(pnlGiua);
			Controls.Add(panel2);
			Controls.Add(panel1);
			IsMdiContainer = true;
			MainMenuStrip = menuStrip1;
			Name = "frmMain";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Trang Chủ";
			WindowState = FormWindowState.Maximized;
			Load += frmMain_Load;
			menuStrip1.ResumeLayout(false);
			menuStrip1.PerformLayout();
			statusStrip1.ResumeLayout(false);
			statusStrip1.PerformLayout();
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			panel2.ResumeLayout(false);
			panel2.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private MenuStrip menuStrip1;
		private ToolStripMenuItem mnuHeThong;
		private ToolStripMenuItem mnuDangXuat;
		private ToolStripMenuItem mnuDoiMatKhau;
		private ToolStripMenuItem mnuThoat;
		private ToolStripMenuItem mnuDanhMuc;
		private ToolStripMenuItem mnuNhanVien;
		private ToolStripMenuItem mnuKhachHang;
		private ToolStripMenuItem mnuSanPham;
		private ToolStripMenuItem mnuLoaiSanPham;
		private ToolStripMenuItem mnuNghiepVu;
		private ToolStripMenuItem mnuLapHopDongMoi;
		private ToolStripMenuItem mnuDanhSachHopDong;
		private ToolStripMenuItem mnuThuTienDinhKy;
		private ToolStripMenuItem mnuBaoCaoThongKe;
		private ToolStripMenuItem mnuDoanhThuThang;
		private ToolStripMenuItem mnuDanhSachNoXau;
		private ToolStripMenuItem thôngTinPhầnMềmToolStripMenuItem1;
		private ToolStripMenuItem mnuHuongDanSuDung;
		private ToolStripMenuItem mnuThongTinPhanMem;
		private StatusStrip statusStrip1;
		private ToolStripStatusLabel toolStripStatusLabel1;
		private ToolStripStatusLabel toolStripStatusLabel2;
		private ToolStripStatusLabel lblThoiGian;
		private ToolStripStatusLabel toolStripStatusLabel3;
		private System.Windows.Forms.Timer timer1;
		private Panel panel1;
		private Panel panel2;
		private Panel pnlGiua;
		private ToolStripMenuItem mnuHoaDon;
	}
}