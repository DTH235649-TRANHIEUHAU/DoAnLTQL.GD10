namespace DoAn.LTQL.Forms
{
	partial class frmLapHopDong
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
			DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
			groupBox1 = new GroupBox();
			groupBox5 = new GroupBox();
			numSoLuong = new NumericUpDown();
			numGiaBan = new NumericUpDown();
			cboTenSanPham = new ComboBox();
			txtHangSanPham = new TextBox();
			txtMaSanPham = new TextBox();
			label10 = new Label();
			label9 = new Label();
			label8 = new Label();
			label7 = new Label();
			label6 = new Label();
			groupBox4 = new GroupBox();
			txtMaKhachHang = new TextBox();
			label11 = new Label();
			label5 = new Label();
			txtDiaChi = new TextBox();
			radNu = new RadioButton();
			radNam = new RadioButton();
			dtpNgaySinh = new DateTimePicker();
			label4 = new Label();
			txtCCCD = new TextBox();
			label3 = new Label();
			txtSDT = new TextBox();
			label2 = new Label();
			txtHoVaTen = new TextBox();
			label1 = new Label();
			groupBox2 = new GroupBox();
			btnThoat = new Button();
			txtTienLai = new TextBox();
			label17 = new Label();
			btnHuy = new Button();
			btnTinhLichTra = new Button();
			btnLuu = new Button();
			txtLaiSuat = new TextBox();
			txtConNo = new TextBox();
			txtTienTraTruoc = new TextBox();
			cboKyHan = new ComboBox();
			txtTongTienSanPham = new TextBox();
			label16 = new Label();
			label15 = new Label();
			label14 = new Label();
			label13 = new Label();
			label12 = new Label();
			groupBox3 = new GroupBox();
			dataGridView = new DataGridView();
			KyThu = new DataGridViewTextBoxColumn();
			NgayHenTra = new DataGridViewTextBoxColumn();
			SoTienDong = new DataGridViewTextBoxColumn();
			TrangThai = new DataGridViewTextBoxColumn();
			groupBox1.SuspendLayout();
			groupBox5.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
			((System.ComponentModel.ISupportInitialize)numGiaBan).BeginInit();
			groupBox4.SuspendLayout();
			groupBox2.SuspendLayout();
			groupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			SuspendLayout();
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(groupBox5);
			groupBox1.Controls.Add(groupBox4);
			groupBox1.Dock = DockStyle.Top;
			groupBox1.Location = new Point(10, 10);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(1008, 281);
			groupBox1.TabIndex = 0;
			groupBox1.TabStop = false;
			groupBox1.Text = "Thông tin Hợp Đồng";
			// 
			// groupBox5
			// 
			groupBox5.Anchor = AnchorStyles.None;
			groupBox5.Controls.Add(numSoLuong);
			groupBox5.Controls.Add(numGiaBan);
			groupBox5.Controls.Add(cboTenSanPham);
			groupBox5.Controls.Add(txtHangSanPham);
			groupBox5.Controls.Add(txtMaSanPham);
			groupBox5.Controls.Add(label10);
			groupBox5.Controls.Add(label9);
			groupBox5.Controls.Add(label8);
			groupBox5.Controls.Add(label7);
			groupBox5.Controls.Add(label6);
			groupBox5.Location = new Point(493, 27);
			groupBox5.Name = "groupBox5";
			groupBox5.Size = new Size(512, 251);
			groupBox5.TabIndex = 1;
			groupBox5.TabStop = false;
			groupBox5.Text = "Sản Phẩm";
			// 
			// numSoLuong
			// 
			numSoLuong.Location = new Point(164, 209);
			numSoLuong.Name = "numSoLuong";
			numSoLuong.Size = new Size(326, 31);
			numSoLuong.TabIndex = 9;
			numSoLuong.ValueChanged += numSoLuong_ValueChanged;
			// 
			// numGiaBan
			// 
			numGiaBan.Enabled = false;
			numGiaBan.Location = new Point(164, 166);
			numGiaBan.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
			numGiaBan.Name = "numGiaBan";
			numGiaBan.ReadOnly = true;
			numGiaBan.Size = new Size(326, 31);
			numGiaBan.TabIndex = 8;
			numGiaBan.ThousandsSeparator = true;
			// 
			// cboTenSanPham
			// 
			cboTenSanPham.FormattingEnabled = true;
			cboTenSanPham.Location = new Point(164, 75);
			cboTenSanPham.Name = "cboTenSanPham";
			cboTenSanPham.Size = new Size(326, 33);
			cboTenSanPham.TabIndex = 7;
			cboTenSanPham.SelectedIndexChanged += cboTenSanPham_SelectedIndexChanged;
			// 
			// txtHangSanPham
			// 
			txtHangSanPham.Location = new Point(164, 120);
			txtHangSanPham.Name = "txtHangSanPham";
			txtHangSanPham.ReadOnly = true;
			txtHangSanPham.Size = new Size(326, 31);
			txtHangSanPham.TabIndex = 6;
			// 
			// txtMaSanPham
			// 
			txtMaSanPham.Enabled = false;
			txtMaSanPham.Location = new Point(164, 24);
			txtMaSanPham.Name = "txtMaSanPham";
			txtMaSanPham.Size = new Size(326, 31);
			txtMaSanPham.TabIndex = 5;
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Location = new Point(53, 211);
			label10.Name = "label10";
			label10.Size = new Size(112, 25);
			label10.TabIndex = 4;
			label10.Text = "Số lượng (*):";
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Location = new Point(18, 30);
			label9.Name = "label9";
			label9.Size = new Size(147, 25);
			label9.TabIndex = 3;
			label9.Text = "Mã sản phẩm (*):";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Location = new Point(66, 168);
			label8.Name = "label8";
			label8.Size = new Size(99, 25);
			label8.TabIndex = 2;
			label8.Text = "Giá bán (*):";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(0, 123);
			label7.Name = "label7";
			label7.Size = new Size(165, 25);
			label7.TabIndex = 1;
			label7.Text = "Hãng sản phẩm (*):";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(17, 78);
			label6.Name = "label6";
			label6.Size = new Size(148, 25);
			label6.TabIndex = 0;
			label6.Text = "Tên sản phẩm (*):";
			// 
			// groupBox4
			// 
			groupBox4.Anchor = AnchorStyles.None;
			groupBox4.Controls.Add(txtMaKhachHang);
			groupBox4.Controls.Add(label11);
			groupBox4.Controls.Add(label5);
			groupBox4.Controls.Add(txtDiaChi);
			groupBox4.Controls.Add(radNu);
			groupBox4.Controls.Add(radNam);
			groupBox4.Controls.Add(dtpNgaySinh);
			groupBox4.Controls.Add(label4);
			groupBox4.Controls.Add(txtCCCD);
			groupBox4.Controls.Add(label3);
			groupBox4.Controls.Add(txtSDT);
			groupBox4.Controls.Add(label2);
			groupBox4.Controls.Add(txtHoVaTen);
			groupBox4.Controls.Add(label1);
			groupBox4.Location = new Point(3, 27);
			groupBox4.Name = "groupBox4";
			groupBox4.Size = new Size(484, 251);
			groupBox4.TabIndex = 0;
			groupBox4.TabStop = false;
			groupBox4.Text = "Khách Hàng";
			// 
			// txtMaKhachHang
			// 
			txtMaKhachHang.Location = new Point(172, 21);
			txtMaKhachHang.Name = "txtMaKhachHang";
			txtMaKhachHang.Size = new Size(281, 31);
			txtMaKhachHang.TabIndex = 13;
			txtMaKhachHang.KeyDown += txtMaKhachHang_KeyDown;
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Location = new Point(6, 27);
			label11.Name = "label11";
			label11.Size = new Size(160, 25);
			label11.TabIndex = 12;
			label11.Text = "Mã khách hàng (*):";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(28, 206);
			label5.Name = "label5";
			label5.Size = new Size(92, 25);
			label5.TabIndex = 11;
			label5.Text = "Địa chỉ (*):";
			// 
			// txtDiaChi
			// 
			txtDiaChi.Location = new Point(126, 206);
			txtDiaChi.Name = "txtDiaChi";
			txtDiaChi.ReadOnly = true;
			txtDiaChi.Size = new Size(327, 31);
			txtDiaChi.TabIndex = 10;
			// 
			// radNu
			// 
			radNu.AutoSize = true;
			radNu.Location = new Point(392, 94);
			radNu.Name = "radNu";
			radNu.Size = new Size(61, 29);
			radNu.TabIndex = 9;
			radNu.TabStop = true;
			radNu.Text = "Nữ";
			radNu.UseVisualStyleBackColor = true;
			// 
			// radNam
			// 
			radNam.AutoSize = true;
			radNam.Location = new Point(298, 94);
			radNam.Name = "radNam";
			radNam.Size = new Size(75, 29);
			radNam.TabIndex = 8;
			radNam.TabStop = true;
			radNam.Text = "Nam";
			radNam.UseVisualStyleBackColor = true;
			// 
			// dtpNgaySinh
			// 
			dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
			dtpNgaySinh.Format = DateTimePickerFormat.Custom;
			dtpNgaySinh.Location = new Point(127, 94);
			dtpNgaySinh.MaxDate = new DateTime(2026, 4, 7, 15, 6, 3, 0);
			dtpNgaySinh.Name = "dtpNgaySinh";
			dtpNgaySinh.Size = new Size(149, 31);
			dtpNgaySinh.TabIndex = 7;
			dtpNgaySinh.Value = new DateTime(2026, 4, 7, 0, 0, 0, 0);
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(3, 94);
			label4.Name = "label4";
			label4.Size = new Size(118, 25);
			label4.TabIndex = 6;
			label4.Text = "Ngày sinh (*):";
			// 
			// txtCCCD
			// 
			txtCCCD.Location = new Point(127, 169);
			txtCCCD.Name = "txtCCCD";
			txtCCCD.ReadOnly = true;
			txtCCCD.Size = new Size(326, 31);
			txtCCCD.TabIndex = 5;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(36, 172);
			label3.Name = "label3";
			label3.Size = new Size(85, 25);
			label3.TabIndex = 4;
			label3.Text = "CCCD (*):";
			// 
			// txtSDT
			// 
			txtSDT.Location = new Point(127, 131);
			txtSDT.Name = "txtSDT";
			txtSDT.ReadOnly = true;
			txtSDT.Size = new Size(326, 31);
			txtSDT.TabIndex = 3;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(50, 137);
			label2.Name = "label2";
			label2.Size = new Size(71, 25);
			label2.TabIndex = 2;
			label2.Text = "SĐT (*):";
			// 
			// txtHoVaTen
			// 
			txtHoVaTen.Location = new Point(127, 57);
			txtHoVaTen.Name = "txtHoVaTen";
			txtHoVaTen.ReadOnly = true;
			txtHoVaTen.Size = new Size(326, 31);
			txtHoVaTen.TabIndex = 1;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(4, 60);
			label1.Name = "label1";
			label1.Size = new Size(117, 25);
			label1.TabIndex = 0;
			label1.Text = "Họ và Tên (*):";
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(btnThoat);
			groupBox2.Controls.Add(txtTienLai);
			groupBox2.Controls.Add(label17);
			groupBox2.Controls.Add(btnHuy);
			groupBox2.Controls.Add(btnTinhLichTra);
			groupBox2.Controls.Add(btnLuu);
			groupBox2.Controls.Add(txtLaiSuat);
			groupBox2.Controls.Add(txtConNo);
			groupBox2.Controls.Add(txtTienTraTruoc);
			groupBox2.Controls.Add(cboKyHan);
			groupBox2.Controls.Add(txtTongTienSanPham);
			groupBox2.Controls.Add(label16);
			groupBox2.Controls.Add(label15);
			groupBox2.Controls.Add(label14);
			groupBox2.Controls.Add(label13);
			groupBox2.Controls.Add(label12);
			groupBox2.Dock = DockStyle.Fill;
			groupBox2.Location = new Point(10, 291);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(1008, 378);
			groupBox2.TabIndex = 2;
			groupBox2.TabStop = false;
			groupBox2.Text = "Thông tin trả góp";
			// 
			// btnThoat
			// 
			btnThoat.Anchor = AnchorStyles.None;
			btnThoat.Location = new Point(749, 154);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 15;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// txtTienLai
			// 
			txtTienLai.Anchor = AnchorStyles.None;
			txtTienLai.Enabled = false;
			txtTienLai.Location = new Point(657, 107);
			txtTienLai.Name = "txtTienLai";
			txtTienLai.ReadOnly = true;
			txtTienLai.Size = new Size(326, 31);
			txtTienLai.TabIndex = 14;
			// 
			// label17
			// 
			label17.Anchor = AnchorStyles.None;
			label17.AutoSize = true;
			label17.Location = new Point(564, 113);
			label17.Name = "label17";
			label17.Size = new Size(93, 25);
			label17.TabIndex = 13;
			label17.Text = "Tiền lãi (*):";
			// 
			// btnHuy
			// 
			btnHuy.Anchor = AnchorStyles.None;
			btnHuy.Location = new Point(564, 154);
			btnHuy.Name = "btnHuy";
			btnHuy.Size = new Size(112, 34);
			btnHuy.TabIndex = 12;
			btnHuy.Text = "Hủy";
			btnHuy.UseVisualStyleBackColor = true;
			btnHuy.Click += btnHuy_Click;
			// 
			// btnTinhLichTra
			// 
			btnTinhLichTra.Anchor = AnchorStyles.None;
			btnTinhLichTra.Location = new Point(390, 155);
			btnTinhLichTra.Name = "btnTinhLichTra";
			btnTinhLichTra.Size = new Size(121, 33);
			btnTinhLichTra.TabIndex = 11;
			btnTinhLichTra.Text = "Tính Lịch Trả";
			btnTinhLichTra.UseVisualStyleBackColor = true;
			btnTinhLichTra.Click += btnTinhLichTra_Click;
			// 
			// btnLuu
			// 
			btnLuu.Anchor = AnchorStyles.None;
			btnLuu.Location = new Point(213, 155);
			btnLuu.Name = "btnLuu";
			btnLuu.Size = new Size(112, 34);
			btnLuu.TabIndex = 10;
			btnLuu.Text = "Lưu";
			btnLuu.UseVisualStyleBackColor = true;
			btnLuu.Click += btnLuu_Click;
			// 
			// txtLaiSuat
			// 
			txtLaiSuat.Anchor = AnchorStyles.None;
			txtLaiSuat.Enabled = false;
			txtLaiSuat.Location = new Point(657, 69);
			txtLaiSuat.Name = "txtLaiSuat";
			txtLaiSuat.Size = new Size(326, 31);
			txtLaiSuat.TabIndex = 9;
			// 
			// txtConNo
			// 
			txtConNo.Anchor = AnchorStyles.None;
			txtConNo.Enabled = false;
			txtConNo.Location = new Point(216, 107);
			txtConNo.Name = "txtConNo";
			txtConNo.Size = new Size(271, 31);
			txtConNo.TabIndex = 8;
			// 
			// txtTienTraTruoc
			// 
			txtTienTraTruoc.Anchor = AnchorStyles.None;
			txtTienTraTruoc.Location = new Point(216, 68);
			txtTienTraTruoc.Name = "txtTienTraTruoc";
			txtTienTraTruoc.Size = new Size(271, 31);
			txtTienTraTruoc.TabIndex = 7;
			txtTienTraTruoc.TextChanged += txtTienTraTruoc_TextChanged;
			// 
			// cboKyHan
			// 
			cboKyHan.Anchor = AnchorStyles.None;
			cboKyHan.FormattingEnabled = true;
			cboKyHan.Items.AddRange(new object[] { "6 tháng", "12 tháng" });
			cboKyHan.Location = new Point(657, 30);
			cboKyHan.Name = "cboKyHan";
			cboKyHan.Size = new Size(326, 33);
			cboKyHan.TabIndex = 6;
			cboKyHan.SelectedIndexChanged += cboKyHan_SelectedIndexChanged;
			// 
			// txtTongTienSanPham
			// 
			txtTongTienSanPham.Anchor = AnchorStyles.None;
			txtTongTienSanPham.Enabled = false;
			txtTongTienSanPham.Location = new Point(216, 28);
			txtTongTienSanPham.Name = "txtTongTienSanPham";
			txtTongTienSanPham.Size = new Size(271, 31);
			txtTongTienSanPham.TabIndex = 5;
			// 
			// label16
			// 
			label16.Anchor = AnchorStyles.None;
			label16.AutoSize = true;
			label16.Location = new Point(551, 68);
			label16.Name = "label16";
			label16.Size = new Size(107, 25);
			label16.TabIndex = 4;
			label16.Text = "Lãi Suất (%):";
			// 
			// label15
			// 
			label15.Anchor = AnchorStyles.None;
			label15.AutoSize = true;
			label15.Location = new Point(564, 28);
			label15.Name = "label15";
			label15.Size = new Size(94, 25);
			label15.TabIndex = 3;
			label15.Text = "Kỳ Hạn (*):";
			// 
			// label14
			// 
			label14.Anchor = AnchorStyles.None;
			label14.AutoSize = true;
			label14.Location = new Point(110, 107);
			label14.Name = "label14";
			label14.Size = new Size(100, 25);
			label14.TabIndex = 2;
			label14.Text = "Còn Nợ (*):";
			// 
			// label13
			// 
			label13.Anchor = AnchorStyles.None;
			label13.AutoSize = true;
			label13.Location = new Point(64, 68);
			label13.Name = "label13";
			label13.Size = new Size(146, 25);
			label13.TabIndex = 1;
			label13.Text = "Tiền Trả Trước (*):";
			// 
			// label12
			// 
			label12.Anchor = AnchorStyles.None;
			label12.AutoSize = true;
			label12.Location = new Point(9, 33);
			label12.Name = "label12";
			label12.Size = new Size(201, 25);
			label12.TabIndex = 0;
			label12.Text = "Tổng Tiền Sản Phẩm (*):";
			// 
			// groupBox3
			// 
			groupBox3.Controls.Add(dataGridView);
			groupBox3.Dock = DockStyle.Bottom;
			groupBox3.Location = new Point(10, 485);
			groupBox3.Name = "groupBox3";
			groupBox3.Size = new Size(1008, 184);
			groupBox3.TabIndex = 3;
			groupBox3.TabStop = false;
			groupBox3.Text = "Thông tin trả tiền góp";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.BorderStyle = BorderStyle.None;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { KyThu, NgayHenTra, SoTienDong, TrangThai });
			dataGridView.Location = new Point(3, 27);
			dataGridView.Name = "dataGridView";
			dataGridView.RowHeadersVisible = false;
			dataGridView.RowHeadersWidth = 62;
			dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView.Size = new Size(1002, 154);
			dataGridView.TabIndex = 0;
			// 
			// KyThu
			// 
			dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
			KyThu.DefaultCellStyle = dataGridViewCellStyle5;
			KyThu.HeaderText = "Kỳ thứ";
			KyThu.MinimumWidth = 8;
			KyThu.Name = "KyThu";
			// 
			// NgayHenTra
			// 
			dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
			NgayHenTra.DefaultCellStyle = dataGridViewCellStyle6;
			NgayHenTra.HeaderText = "Ngày hẹn trả";
			NgayHenTra.MinimumWidth = 8;
			NgayHenTra.Name = "NgayHenTra";
			// 
			// SoTienDong
			// 
			dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridViewCellStyle7.Format = "N0";
			dataGridViewCellStyle7.NullValue = null;
			SoTienDong.DefaultCellStyle = dataGridViewCellStyle7;
			SoTienDong.HeaderText = "Số tiền đóng";
			SoTienDong.MinimumWidth = 8;
			SoTienDong.Name = "SoTienDong";
			// 
			// TrangThai
			// 
			dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
			TrangThai.DefaultCellStyle = dataGridViewCellStyle8;
			TrangThai.HeaderText = "Trạng thái";
			TrangThai.MinimumWidth = 8;
			TrangThai.Name = "TrangThai";
			// 
			// frmLapHopDong
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1028, 679);
			Controls.Add(groupBox3);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			FormBorderStyle = FormBorderStyle.None;
			MaximumSize = new Size(1028, 679);
			MinimumSize = new Size(1028, 679);
			Name = "frmLapHopDong";
			Padding = new Padding(10);
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Lập Hợp Đồng";
			WindowState = FormWindowState.Maximized;
			Load += frmLapHopDong_Load;
			groupBox1.ResumeLayout(false);
			groupBox5.ResumeLayout(false);
			groupBox5.PerformLayout();
			((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
			((System.ComponentModel.ISupportInitialize)numGiaBan).EndInit();
			groupBox4.ResumeLayout(false);
			groupBox4.PerformLayout();
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			groupBox3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox1;
		private GroupBox groupBox2;
		private GroupBox groupBox3;
		private DataGridView dataGridView;
		private GroupBox groupBox4;
		private TextBox txtHoVaTen;
		private Label label1;
		private GroupBox groupBox5;
		private TextBox txtSDT;
		private Label label2;
		private Label label3;
		private TextBox txtCCCD;
		private Label label4;
		private DateTimePicker dtpNgaySinh;
		private RadioButton radNam;
		private RadioButton radNu;
		private Label label5;
		private TextBox txtDiaChi;
		private Label label6;
		private Label label8;
		private Label label7;
		private Label label10;
		private Label label9;
		private NumericUpDown numSoLuong;
		private NumericUpDown numGiaBan;
		private ComboBox cboTenSanPham;
		private TextBox txtHangSanPham;
		private TextBox txtMaSanPham;
		private TextBox txtMaKhachHang;
		private Label label11;
		private Label label16;
		private Label label15;
		private Label label14;
		private Label label13;
		private Label label12;
		private TextBox txtLaiSuat;
		private TextBox txtConNo;
		private TextBox txtTienTraTruoc;
		private ComboBox cboKyHan;
		private TextBox txtTongTienSanPham;
		private Button btnHuy;
		private Button btnTinhLichTra;
		private Button btnLuu;
		private DataGridViewTextBoxColumn KyThu;
		private DataGridViewTextBoxColumn NgayHenTra;
		private DataGridViewTextBoxColumn SoTienDong;
		private DataGridViewTextBoxColumn TrangThai;
		private TextBox txtTienLai;
		private Label label17;
		private Button btnThoat;
	}
}