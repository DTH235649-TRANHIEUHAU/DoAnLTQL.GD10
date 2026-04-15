namespace DoAn.LTQL.Forms
{
	partial class frmThuTienHangThang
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
			btnHuy = new Button();
			btnTim = new Button();
			txtTim = new TextBox();
			label1 = new Label();
			groupBox2 = new GroupBox();
			btnThoat = new Button();
			btnXuat = new Button();
			label5 = new Label();
			txtSoTienDinhKy = new TextBox();
			txtTongThu = new TextBox();
			label8 = new Label();
			btnXacNhan = new Button();
			label7 = new Label();
			txtTienPhat = new TextBox();
			txtNgayHenTra = new TextBox();
			label4 = new Label();
			cboKyHenTra = new ComboBox();
			label3 = new Label();
			txtTenKhachHang = new TextBox();
			label2 = new Label();
			groupBox3 = new GroupBox();
			dataGridView = new DataGridView();
			KyThu = new DataGridViewTextBoxColumn();
			NgayHenTra = new DataGridViewTextBoxColumn();
			NgayTraThucTe = new DataGridViewTextBoxColumn();
			SoTien = new DataGridViewTextBoxColumn();
			TrangThai = new DataGridViewTextBoxColumn();
			groupBox2.SuspendLayout();
			groupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			SuspendLayout();
			// 
			// btnHuy
			// 
			btnHuy.Anchor = AnchorStyles.None;
			btnHuy.Location = new Point(583, 331);
			btnHuy.Name = "btnHuy";
			btnHuy.Size = new Size(112, 34);
			btnHuy.TabIndex = 3;
			btnHuy.Text = "Hủy";
			btnHuy.UseVisualStyleBackColor = true;
			btnHuy.Click += btnHuy_Click;
			// 
			// btnTim
			// 
			btnTim.Anchor = AnchorStyles.None;
			btnTim.Location = new Point(843, 27);
			btnTim.Name = "btnTim";
			btnTim.Size = new Size(72, 31);
			btnTim.TabIndex = 2;
			btnTim.Text = "Tìm";
			btnTim.UseVisualStyleBackColor = true;
			btnTim.Click += btnTim_Click;
			// 
			// txtTim
			// 
			txtTim.Anchor = AnchorStyles.None;
			txtTim.Location = new Point(242, 30);
			txtTim.Name = "txtTim";
			txtTim.Size = new Size(573, 31);
			txtTim.TabIndex = 1;
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.None;
			label1.AutoSize = true;
			label1.Location = new Point(78, 30);
			label1.Name = "label1";
			label1.Size = new Size(158, 25);
			label1.TabIndex = 0;
			label1.Text = "Tìm Hợp Đồng (*):";
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(btnThoat);
			groupBox2.Controls.Add(btnXuat);
			groupBox2.Controls.Add(label5);
			groupBox2.Controls.Add(txtSoTienDinhKy);
			groupBox2.Controls.Add(txtTongThu);
			groupBox2.Controls.Add(label8);
			groupBox2.Controls.Add(btnXacNhan);
			groupBox2.Controls.Add(label7);
			groupBox2.Controls.Add(txtTienPhat);
			groupBox2.Controls.Add(txtNgayHenTra);
			groupBox2.Controls.Add(label4);
			groupBox2.Controls.Add(cboKyHenTra);
			groupBox2.Controls.Add(label3);
			groupBox2.Controls.Add(txtTenKhachHang);
			groupBox2.Controls.Add(label2);
			groupBox2.Controls.Add(btnHuy);
			groupBox2.Controls.Add(btnTim);
			groupBox2.Controls.Add(label1);
			groupBox2.Controls.Add(txtTim);
			groupBox2.Dock = DockStyle.Top;
			groupBox2.Location = new Point(10, 10);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(1032, 386);
			groupBox2.TabIndex = 1;
			groupBox2.TabStop = false;
			groupBox2.Text = "Thông tin đóng tiền định kỳ";
			// 
			// btnThoat
			// 
			btnThoat.Anchor = AnchorStyles.None;
			btnThoat.Location = new Point(803, 331);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 22;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// btnXuat
			// 
			btnXuat.Anchor = AnchorStyles.None;
			btnXuat.Location = new Point(354, 331);
			btnXuat.Name = "btnXuat";
			btnXuat.Size = new Size(112, 34);
			btnXuat.TabIndex = 21;
			btnXuat.Text = "Xuất Excel";
			btnXuat.UseVisualStyleBackColor = true;
			// 
			// label5
			// 
			label5.Anchor = AnchorStyles.None;
			label5.AutoSize = true;
			label5.Location = new Point(95, 182);
			label5.Name = "label5";
			label5.Size = new Size(158, 25);
			label5.TabIndex = 20;
			label5.Text = "Tiền phải đóng (*):";
			// 
			// txtSoTienDinhKy
			// 
			txtSoTienDinhKy.Anchor = AnchorStyles.None;
			txtSoTienDinhKy.Location = new Point(285, 179);
			txtSoTienDinhKy.Name = "txtSoTienDinhKy";
			txtSoTienDinhKy.Size = new Size(630, 31);
			txtSoTienDinhKy.TabIndex = 19;
			// 
			// txtTongThu
			// 
			txtTongThu.Anchor = AnchorStyles.None;
			txtTongThu.Location = new Point(285, 288);
			txtTongThu.Name = "txtTongThu";
			txtTongThu.Size = new Size(630, 31);
			txtTongThu.TabIndex = 18;
			// 
			// label8
			// 
			label8.Anchor = AnchorStyles.None;
			label8.AutoSize = true;
			label8.Location = new Point(89, 288);
			label8.Name = "label8";
			label8.Size = new Size(181, 25);
			label8.TabIndex = 17;
			label8.Text = "Số tiền phải đóng (*):";
			// 
			// btnXacNhan
			// 
			btnXacNhan.Anchor = AnchorStyles.None;
			btnXacNhan.Location = new Point(158, 328);
			btnXacNhan.Name = "btnXacNhan";
			btnXacNhan.Size = new Size(112, 34);
			btnXacNhan.TabIndex = 16;
			btnXacNhan.Text = "Xác Nhận";
			btnXacNhan.UseVisualStyleBackColor = true;
			btnXacNhan.Click += btnXacNhan_Click;
			// 
			// label7
			// 
			label7.Anchor = AnchorStyles.None;
			label7.AutoSize = true;
			label7.Location = new Point(95, 239);
			label7.Name = "label7";
			label7.Size = new Size(172, 25);
			label7.TabIndex = 15;
			label7.Text = "Tiền phạt trễ hạn (*):";
			// 
			// txtTienPhat
			// 
			txtTienPhat.Anchor = AnchorStyles.None;
			txtTienPhat.Location = new Point(285, 236);
			txtTienPhat.Name = "txtTienPhat";
			txtTienPhat.Size = new Size(630, 31);
			txtTienPhat.TabIndex = 14;
			// 
			// txtNgayHenTra
			// 
			txtNgayHenTra.Anchor = AnchorStyles.None;
			txtNgayHenTra.Location = new Point(610, 132);
			txtNgayHenTra.Name = "txtNgayHenTra";
			txtNgayHenTra.Size = new Size(305, 31);
			txtNgayHenTra.TabIndex = 9;
			// 
			// label4
			// 
			label4.Anchor = AnchorStyles.None;
			label4.AutoSize = true;
			label4.Location = new Point(463, 138);
			label4.Name = "label4";
			label4.Size = new Size(141, 25);
			label4.TabIndex = 8;
			label4.Text = "Ngày hẹn trả (*):";
			// 
			// cboKyHenTra
			// 
			cboKyHenTra.Anchor = AnchorStyles.None;
			cboKyHenTra.Enabled = false;
			cboKyHenTra.FormattingEnabled = true;
			cboKyHenTra.Location = new Point(218, 130);
			cboKyHenTra.Name = "cboKyHenTra";
			cboKyHenTra.Size = new Size(239, 33);
			cboKyHenTra.TabIndex = 7;
			cboKyHenTra.SelectedIndexChanged += cboKyHenTra_SelectedIndexChanged;
			// 
			// label3
			// 
			label3.Anchor = AnchorStyles.None;
			label3.AutoSize = true;
			label3.Location = new Point(95, 135);
			label3.Name = "label3";
			label3.Size = new Size(117, 25);
			label3.TabIndex = 6;
			label3.Text = "Kỳ hẹn trả (*):";
			// 
			// txtTenKhachHang
			// 
			txtTenKhachHang.Anchor = AnchorStyles.None;
			txtTenKhachHang.Location = new Point(242, 77);
			txtTenKhachHang.Name = "txtTenKhachHang";
			txtTenKhachHang.Size = new Size(673, 31);
			txtTenKhachHang.TabIndex = 5;
			// 
			// label2
			// 
			label2.Anchor = AnchorStyles.None;
			label2.AutoSize = true;
			label2.Location = new Point(78, 80);
			label2.Name = "label2";
			label2.Size = new Size(165, 25);
			label2.TabIndex = 4;
			label2.Text = "Tên Khách Hàng (*):";
			// 
			// groupBox3
			// 
			groupBox3.Controls.Add(dataGridView);
			groupBox3.Dock = DockStyle.Fill;
			groupBox3.Location = new Point(10, 396);
			groupBox3.Name = "groupBox3";
			groupBox3.Size = new Size(1032, 281);
			groupBox3.TabIndex = 2;
			groupBox3.TabStop = false;
			groupBox3.Text = "Lịch sử các kỳ đóng tiền";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AllowUserToDeleteRows = false;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { KyThu, NgayHenTra, NgayTraThucTe, SoTien, TrangThai });
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(3, 27);
			dataGridView.Name = "dataGridView";
			dataGridView.ReadOnly = true;
			dataGridView.RowHeadersVisible = false;
			dataGridView.RowHeadersWidth = 62;
			dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView.Size = new Size(1026, 251);
			dataGridView.TabIndex = 0;
			dataGridView.CellFormatting += dataGridView_CellFormatting;
			// 
			// KyThu
			// 
			KyThu.DataPropertyName = "KyThu";
			KyThu.HeaderText = "Kỳ Thứ";
			KyThu.MinimumWidth = 8;
			KyThu.Name = "KyThu";
			KyThu.ReadOnly = true;
			// 
			// NgayHenTra
			// 
			NgayHenTra.DataPropertyName = "NgayHenTra";
			NgayHenTra.HeaderText = "Ngày hẹn trả";
			NgayHenTra.MinimumWidth = 8;
			NgayHenTra.Name = "NgayHenTra";
			NgayHenTra.ReadOnly = true;
			// 
			// NgayTraThucTe
			// 
			NgayTraThucTe.DataPropertyName = "NgayTraThucTe";
			NgayTraThucTe.HeaderText = "Ngày trả thực tế";
			NgayTraThucTe.MinimumWidth = 8;
			NgayTraThucTe.Name = "NgayTraThucTe";
			NgayTraThucTe.ReadOnly = true;
			// 
			// SoTien
			// 
			SoTien.DataPropertyName = "SoTien";
			SoTien.HeaderText = "Số Tiền";
			SoTien.MinimumWidth = 8;
			SoTien.Name = "SoTien";
			SoTien.ReadOnly = true;
			// 
			// TrangThai
			// 
			TrangThai.DataPropertyName = "TrangThai";
			TrangThai.HeaderText = "Trạng Thái";
			TrangThai.MinimumWidth = 8;
			TrangThai.Name = "TrangThai";
			TrangThai.ReadOnly = true;
			// 
			// frmThuTienHangThang
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1052, 687);
			Controls.Add(groupBox3);
			Controls.Add(groupBox2);
			Name = "frmThuTienHangThang";
			Padding = new Padding(10);
			StartPosition = FormStartPosition.CenterParent;
			Text = "Thu Tiền Hàng Tháng";
			Load += frmThuTienHangThang_Load;
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			groupBox3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			ResumeLayout(false);
		}

		#endregion
		private Button btnTim;
		private TextBox txtTim;
		private Label label1;
		private GroupBox groupBox2;
		private GroupBox groupBox3;
		private Button btnHuy;
		private Label label2;
		private TextBox txtNgayHenTra;
		private Label label4;
		private ComboBox cboKyHenTra;
		private Label label3;
		private TextBox txtTenKhachHang;
		private Button btnXacNhan;
		private Label label7;
		private TextBox txtTienPhat;
		private DataGridView dataGridView;
		private DataGridViewTextBoxColumn KyThu;
		private DataGridViewTextBoxColumn NgayHenTra;
		private DataGridViewTextBoxColumn NgayTraThucTe;
		private DataGridViewTextBoxColumn SoTien;
		private DataGridViewTextBoxColumn TrangThai;
		private Label label8;
		private TextBox txtTongThu;
		private Label label5;
		private TextBox txtSoTienDinhKy;
		private Button btnThoat;
		private Button btnXuat;
	}
}