namespace DoAn.LTQL.Forms
{
	partial class frmDoanhThuThang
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
			groupBox1 = new GroupBox();
			txtSoKhachHang = new TextBox();
			txtSoHopDong = new TextBox();
			txtMayBanChay = new TextBox();
			txtNVXuatSac = new TextBox();
			label6 = new Label();
			label5 = new Label();
			label4 = new Label();
			label3 = new Label();
			btnThoat = new Button();
			btnLamMoi = new Button();
			btnXuat = new Button();
			txtTongDoanhThu = new TextBox();
			btnThongKe = new Button();
			label2 = new Label();
			label1 = new Label();
			dateTimePicker1 = new DateTimePicker();
			groupBox2 = new GroupBox();
			dataGridView = new DataGridView();
			ID = new DataGridViewTextBoxColumn();
			KhachHang = new DataGridViewTextBoxColumn();
			NgayLap = new DataGridViewTextBoxColumn();
			TongTien = new DataGridViewTextBoxColumn();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			SuspendLayout();
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(txtSoKhachHang);
			groupBox1.Controls.Add(txtSoHopDong);
			groupBox1.Controls.Add(txtMayBanChay);
			groupBox1.Controls.Add(txtNVXuatSac);
			groupBox1.Controls.Add(label6);
			groupBox1.Controls.Add(label5);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(btnThoat);
			groupBox1.Controls.Add(btnLamMoi);
			groupBox1.Controls.Add(btnXuat);
			groupBox1.Controls.Add(txtTongDoanhThu);
			groupBox1.Controls.Add(btnThongKe);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(dateTimePicker1);
			groupBox1.Dock = DockStyle.Top;
			groupBox1.Location = new Point(10, 10);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(1014, 288);
			groupBox1.TabIndex = 0;
			groupBox1.TabStop = false;
			groupBox1.Text = "Bộ lọc thống kê";
			// 
			// txtSoKhachHang
			// 
			txtSoKhachHang.Anchor = AnchorStyles.None;
			txtSoKhachHang.Location = new Point(646, 115);
			txtSoKhachHang.Name = "txtSoKhachHang";
			txtSoKhachHang.Size = new Size(284, 31);
			txtSoKhachHang.TabIndex = 15;
			// 
			// txtSoHopDong
			// 
			txtSoHopDong.Anchor = AnchorStyles.None;
			txtSoHopDong.Location = new Point(646, 65);
			txtSoHopDong.Name = "txtSoHopDong";
			txtSoHopDong.Size = new Size(284, 31);
			txtSoHopDong.TabIndex = 14;
			// 
			// txtMayBanChay
			// 
			txtMayBanChay.Anchor = AnchorStyles.None;
			txtMayBanChay.Location = new Point(197, 115);
			txtMayBanChay.Name = "txtMayBanChay";
			txtMayBanChay.Size = new Size(284, 31);
			txtMayBanChay.TabIndex = 13;
			// 
			// txtNVXuatSac
			// 
			txtNVXuatSac.Anchor = AnchorStyles.None;
			txtNVXuatSac.Location = new Point(197, 68);
			txtNVXuatSac.Name = "txtNVXuatSac";
			txtNVXuatSac.Size = new Size(284, 31);
			txtNVXuatSac.TabIndex = 12;
			// 
			// label6
			// 
			label6.Anchor = AnchorStyles.None;
			label6.AutoSize = true;
			label6.Location = new Point(484, 118);
			label6.Name = "label6";
			label6.Size = new Size(156, 25);
			label6.TabIndex = 11;
			label6.Text = "Số khách hàng (*):";
			// 
			// label5
			// 
			label5.Anchor = AnchorStyles.None;
			label5.AutoSize = true;
			label5.Location = new Point(495, 74);
			label5.Name = "label5";
			label5.Size = new Size(145, 25);
			label5.TabIndex = 10;
			label5.Text = "Số HĐ đã lập (*):";
			// 
			// label4
			// 
			label4.Anchor = AnchorStyles.None;
			label4.AutoSize = true;
			label4.Location = new Point(42, 118);
			label4.Name = "label4";
			label4.Size = new Size(149, 25);
			label4.TabIndex = 9;
			label4.Text = "Máy bán chạy (*):";
			// 
			// label3
			// 
			label3.Anchor = AnchorStyles.None;
			label3.AutoSize = true;
			label3.Location = new Point(60, 71);
			label3.Name = "label3";
			label3.Size = new Size(131, 25);
			label3.TabIndex = 8;
			label3.Text = "NV xuất sắc (*):";
			// 
			// btnThoat
			// 
			btnThoat.Anchor = AnchorStyles.None;
			btnThoat.Location = new Point(840, 220);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 7;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// btnLamMoi
			// 
			btnLamMoi.Anchor = AnchorStyles.None;
			btnLamMoi.Location = new Point(343, 220);
			btnLamMoi.Name = "btnLamMoi";
			btnLamMoi.Size = new Size(112, 34);
			btnLamMoi.TabIndex = 6;
			btnLamMoi.Text = "Làm mới";
			btnLamMoi.UseVisualStyleBackColor = true;
			btnLamMoi.Click += btnLamMoi_Click;
			// 
			// btnXuat
			// 
			btnXuat.Anchor = AnchorStyles.None;
			btnXuat.Location = new Point(613, 220);
			btnXuat.Name = "btnXuat";
			btnXuat.Size = new Size(112, 34);
			btnXuat.TabIndex = 5;
			btnXuat.Text = "Xuất Excel";
			btnXuat.UseVisualStyleBackColor = true;
			// 
			// txtTongDoanhThu
			// 
			txtTongDoanhThu.Anchor = AnchorStyles.None;
			txtTongDoanhThu.Location = new Point(343, 162);
			txtTongDoanhThu.Name = "txtTongDoanhThu";
			txtTongDoanhThu.ReadOnly = true;
			txtTongDoanhThu.Size = new Size(483, 31);
			txtTongDoanhThu.TabIndex = 4;
			txtTongDoanhThu.TextAlign = HorizontalAlignment.Right;
			// 
			// btnThongKe
			// 
			btnThongKe.Anchor = AnchorStyles.None;
			btnThongKe.Location = new Point(100, 220);
			btnThongKe.Name = "btnThongKe";
			btnThongKe.Size = new Size(112, 34);
			btnThongKe.TabIndex = 3;
			btnThongKe.Text = "Thống kê";
			btnThongKe.UseVisualStyleBackColor = true;
			btnThongKe.Click += btnThongKe_Click;
			// 
			// label2
			// 
			label2.Anchor = AnchorStyles.None;
			label2.AutoSize = true;
			label2.Location = new Point(283, 27);
			label2.Name = "label2";
			label2.Size = new Size(178, 25);
			label2.TabIndex = 2;
			label2.Text = "Chọn Tháng Năm (*):";
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.None;
			label1.AutoSize = true;
			label1.Location = new Point(170, 165);
			label1.Name = "label1";
			label1.Size = new Size(167, 25);
			label1.TabIndex = 1;
			label1.Text = "Tổng doanh thu (*):";
			// 
			// dateTimePicker1
			// 
			dateTimePicker1.Anchor = AnchorStyles.None;
			dateTimePicker1.CustomFormat = "MM/yyyy";
			dateTimePicker1.Format = DateTimePickerFormat.Custom;
			dateTimePicker1.Location = new Point(477, 21);
			dateTimePicker1.Name = "dateTimePicker1";
			dateTimePicker1.ShowUpDown = true;
			dateTimePicker1.Size = new Size(273, 31);
			dateTimePicker1.TabIndex = 0;
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(dataGridView);
			groupBox2.Dock = DockStyle.Fill;
			groupBox2.Location = new Point(10, 298);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(1014, 369);
			groupBox2.TabIndex = 1;
			groupBox2.TabStop = false;
			groupBox2.Text = "Chi tiết Doanh thu tháng";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AllowUserToDeleteRows = false;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, KhachHang, NgayLap, TongTien });
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(3, 27);
			dataGridView.Name = "dataGridView";
			dataGridView.RowHeadersVisible = false;
			dataGridView.RowHeadersWidth = 62;
			dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView.Size = new Size(1008, 339);
			dataGridView.TabIndex = 0;
			// 
			// ID
			// 
			ID.DataPropertyName = "ID";
			ID.HeaderText = "ID";
			ID.MinimumWidth = 8;
			ID.Name = "ID";
			// 
			// KhachHang
			// 
			KhachHang.DataPropertyName = "KhachHang";
			KhachHang.HeaderText = "Khách hàng";
			KhachHang.MinimumWidth = 8;
			KhachHang.Name = "KhachHang";
			// 
			// NgayLap
			// 
			NgayLap.DataPropertyName = "NgayLap";
			NgayLap.HeaderText = "Ngày lập";
			NgayLap.MinimumWidth = 8;
			NgayLap.Name = "NgayLap";
			// 
			// TongTien
			// 
			TongTien.DataPropertyName = "TongTien";
			TongTien.HeaderText = "Tổng tiền";
			TongTien.MinimumWidth = 8;
			TongTien.Name = "TongTien";
			// 
			// frmDoanhThuThang
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1034, 677);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "frmDoanhThuThang";
			Padding = new Padding(10);
			Text = "Doanh Thu Tháng";
			Load += frmDoanhThuThang_Load;
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox1;
		private TextBox txtTongDoanhThu;
		private Button btnThongKe;
		private Label label2;
		private Label label1;
		private DateTimePicker dateTimePicker1;
		private GroupBox groupBox2;
		private DataGridView dataGridView;
		private Button button5;
		private Button button4;
		private Button button3;
		private Button button2;
		private Button btnXuat;
		private Button btnLamMoi;
		private Button btnThoat;
		private TextBox txtNVXuatSac;
		private Label label6;
		private Label label5;
		private Label label4;
		private Label label3;
		private TextBox txtSoKhachHang;
		private TextBox txtSoHopDong;
		private TextBox txtMayBanChay;
		private DataGridViewTextBoxColumn ID;
		private DataGridViewTextBoxColumn KhachHang;
		private DataGridViewTextBoxColumn NgayLap;
		private DataGridViewTextBoxColumn TongTien;
	}
}