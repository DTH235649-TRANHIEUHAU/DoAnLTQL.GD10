namespace DoAn.LTQL.Forms
{
	partial class frmHoaDon_ChiTiet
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
			groupBox2 = new GroupBox();
			dataGridView = new DataGridView();
			ID = new DataGridViewTextBoxColumn();
			TenSP = new DataGridViewTextBoxColumn();
			DonGia = new DataGridViewTextBoxColumn();
			SoLuongBan = new DataGridViewTextBoxColumn();
			ThanhTien = new DataGridViewTextBoxColumn();
			btnXoa = new Button();
			btnXacNhanBan = new Button();
			numericUpDown2 = new NumericUpDown();
			label6 = new Label();
			numericUpDown1 = new NumericUpDown();
			label5 = new Label();
			label4 = new Label();
			comboBox1 = new ComboBox();
			groupBox1 = new GroupBox();
			btnThoat = new Button();
			txtTongTien = new TextBox();
			label8 = new Label();
			txtGhiChu = new TextBox();
			label7 = new Label();
			btnXuat = new Button();
			btnLuu = new Button();
			btnHuy = new Button();
			button2 = new Button();
			btnThem = new Button();
			txtNhanVien = new TextBox();
			label3 = new Label();
			txtKhachHang = new TextBox();
			cboHopDong = new ComboBox();
			label2 = new Label();
			label1 = new Label();
			groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
			((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(dataGridView);
			groupBox2.Controls.Add(btnXoa);
			groupBox2.Controls.Add(btnXacNhanBan);
			groupBox2.Controls.Add(numericUpDown2);
			groupBox2.Controls.Add(label6);
			groupBox2.Controls.Add(numericUpDown1);
			groupBox2.Controls.Add(label5);
			groupBox2.Controls.Add(label4);
			groupBox2.Controls.Add(comboBox1);
			groupBox2.Dock = DockStyle.Fill;
			groupBox2.Location = new Point(10, 294);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(967, 331);
			groupBox2.TabIndex = 3;
			groupBox2.TabStop = false;
			groupBox2.Text = "Thông tin chi tiết hóa đơn";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AllowUserToDeleteRows = false;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, TenSP, DonGia, SoLuongBan, ThanhTien });
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(3, 27);
			dataGridView.MultiSelect = false;
			dataGridView.Name = "dataGridView";
			dataGridView.ReadOnly = true;
			dataGridView.RowHeadersWidth = 62;
			dataGridView.Size = new Size(961, 301);
			dataGridView.TabIndex = 15;
			// 
			// ID
			// 
			ID.HeaderText = "ID";
			ID.MinimumWidth = 8;
			ID.Name = "ID";
			ID.ReadOnly = true;
			// 
			// TenSP
			// 
			TenSP.HeaderText = "Tên sản phẩm";
			TenSP.MinimumWidth = 8;
			TenSP.Name = "TenSP";
			TenSP.ReadOnly = true;
			// 
			// DonGia
			// 
			DonGia.HeaderText = "Đơn giá bán ";
			DonGia.MinimumWidth = 8;
			DonGia.Name = "DonGia";
			DonGia.ReadOnly = true;
			// 
			// SoLuongBan
			// 
			SoLuongBan.HeaderText = "Số lượng bán";
			SoLuongBan.MinimumWidth = 8;
			SoLuongBan.Name = "SoLuongBan";
			SoLuongBan.ReadOnly = true;
			// 
			// ThanhTien
			// 
			ThanhTien.HeaderText = "Thành tiền";
			ThanhTien.MinimumWidth = 8;
			ThanhTien.Name = "ThanhTien";
			ThanhTien.ReadOnly = true;
			// 
			// btnXoa
			// 
			btnXoa.Location = new Point(812, 62);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(112, 34);
			btnXoa.TabIndex = 14;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = true;
			// 
			// btnXacNhanBan
			// 
			btnXacNhanBan.Location = new Point(694, 62);
			btnXacNhanBan.Name = "btnXacNhanBan";
			btnXacNhanBan.Size = new Size(112, 34);
			btnXacNhanBan.TabIndex = 13;
			btnXacNhanBan.Text = "Xác nhận bán";
			btnXacNhanBan.UseVisualStyleBackColor = true;
			// 
			// numericUpDown2
			// 
			numericUpDown2.Location = new Point(490, 65);
			numericUpDown2.Name = "numericUpDown2";
			numericUpDown2.Size = new Size(180, 31);
			numericUpDown2.TabIndex = 12;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(490, 35);
			label6.Name = "label6";
			label6.Size = new Size(147, 25);
			label6.TabIndex = 11;
			label6.Text = "Số lương bán (*):";
			// 
			// numericUpDown1
			// 
			numericUpDown1.Location = new Point(268, 67);
			numericUpDown1.Name = "numericUpDown1";
			numericUpDown1.Size = new Size(180, 31);
			numericUpDown1.TabIndex = 10;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(268, 37);
			label5.Name = "label5";
			label5.Size = new Size(137, 25);
			label5.TabIndex = 9;
			label5.Text = "Đơn giá bán (*):";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(26, 37);
			label4.Name = "label4";
			label4.Size = new Size(119, 25);
			label4.TabIndex = 8;
			label4.Text = "Sản phẩm (*):";
			// 
			// comboBox1
			// 
			comboBox1.FormattingEnabled = true;
			comboBox1.Location = new Point(26, 65);
			comboBox1.Name = "comboBox1";
			comboBox1.Size = new Size(223, 33);
			comboBox1.TabIndex = 7;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btnThoat);
			groupBox1.Controls.Add(txtTongTien);
			groupBox1.Controls.Add(label8);
			groupBox1.Controls.Add(txtGhiChu);
			groupBox1.Controls.Add(label7);
			groupBox1.Controls.Add(btnXuat);
			groupBox1.Controls.Add(btnLuu);
			groupBox1.Controls.Add(btnHuy);
			groupBox1.Controls.Add(button2);
			groupBox1.Controls.Add(btnThem);
			groupBox1.Controls.Add(txtNhanVien);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(txtKhachHang);
			groupBox1.Controls.Add(cboHopDong);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Dock = DockStyle.Top;
			groupBox1.Location = new Point(10, 10);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(967, 284);
			groupBox1.TabIndex = 2;
			groupBox1.TabStop = false;
			groupBox1.Text = "Thông tin hóa đơn";
			// 
			// btnThoat
			// 
			btnThoat.Location = new Point(822, 218);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 18;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// txtTongTien
			// 
			txtTongTien.Location = new Point(148, 247);
			txtTongTien.Name = "txtTongTien";
			txtTongTien.Size = new Size(407, 31);
			txtTongTien.TabIndex = 17;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Location = new Point(30, 250);
			label8.Name = "label8";
			label8.Size = new Size(114, 25);
			label8.TabIndex = 16;
			label8.Text = "Tổng tiền (*):";
			// 
			// txtGhiChu
			// 
			txtGhiChu.Location = new Point(148, 203);
			txtGhiChu.Name = "txtGhiChu";
			txtGhiChu.Size = new Size(407, 31);
			txtGhiChu.TabIndex = 15;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(30, 206);
			label7.Name = "label7";
			label7.Size = new Size(98, 25);
			label7.TabIndex = 14;
			label7.Text = "Ghi chú (*):";
			// 
			// btnXuat
			// 
			btnXuat.Location = new Point(618, 218);
			btnXuat.Name = "btnXuat";
			btnXuat.Size = new Size(112, 34);
			btnXuat.TabIndex = 13;
			btnXuat.Text = "Xuất Excel";
			btnXuat.UseVisualStyleBackColor = true;
			btnXuat.Click += btnXuat_Click;
			// 
			// btnLuu
			// 
			btnLuu.Location = new Point(618, 138);
			btnLuu.Name = "btnLuu";
			btnLuu.Size = new Size(112, 34);
			btnLuu.TabIndex = 11;
			btnLuu.Text = "Lưu";
			btnLuu.UseVisualStyleBackColor = true;
			btnLuu.Click += btnLuu_Click;
			// 
			// btnHuy
			// 
			btnHuy.Location = new Point(822, 138);
			btnHuy.Name = "btnHuy";
			btnHuy.Size = new Size(112, 34);
			btnHuy.TabIndex = 10;
			btnHuy.Text = "Hủy";
			btnHuy.UseVisualStyleBackColor = true;
			btnHuy.Click += btnHuy_Click;
			// 
			// button2
			// 
			button2.Location = new Point(822, 64);
			button2.Name = "button2";
			button2.Size = new Size(112, 34);
			button2.TabIndex = 9;
			button2.Text = "Xóa";
			button2.UseVisualStyleBackColor = true;
			// 
			// btnThem
			// 
			btnThem.Location = new Point(618, 64);
			btnThem.Name = "btnThem";
			btnThem.Size = new Size(112, 34);
			btnThem.TabIndex = 8;
			btnThem.Text = "Thêm";
			btnThem.UseVisualStyleBackColor = true;
			btnThem.Click += btnThem_Click;
			// 
			// txtNhanVien
			// 
			txtNhanVien.Location = new Point(148, 155);
			txtNhanVien.Name = "txtNhanVien";
			txtNhanVien.ReadOnly = true;
			txtNhanVien.Size = new Size(407, 31);
			txtNhanVien.TabIndex = 7;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(30, 158);
			label3.Name = "label3";
			label3.Size = new Size(118, 25);
			label3.TabIndex = 6;
			label3.Text = "Nhân viên (*):";
			// 
			// txtKhachHang
			// 
			txtKhachHang.Location = new Point(148, 97);
			txtKhachHang.Name = "txtKhachHang";
			txtKhachHang.ReadOnly = true;
			txtKhachHang.Size = new Size(407, 31);
			txtKhachHang.TabIndex = 5;
			// 
			// cboHopDong
			// 
			cboHopDong.FormattingEnabled = true;
			cboHopDong.Location = new Point(148, 38);
			cboHopDong.Name = "cboHopDong";
			cboHopDong.Size = new Size(407, 33);
			cboHopDong.TabIndex = 4;
			cboHopDong.SelectedIndexChanged += cboHopDong_SelectedIndexChanged;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(17, 100);
			label2.Name = "label2";
			label2.Size = new Size(131, 25);
			label2.TabIndex = 3;
			label2.Text = "Khách hàng (*):";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(26, 41);
			label1.Name = "label1";
			label1.Size = new Size(122, 25);
			label1.TabIndex = 1;
			label1.Text = "Hợp đồng (*):";
			// 
			// frmHoaDon_ChiTiet
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(987, 635);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "frmHoaDon_ChiTiet";
			Padding = new Padding(10);
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Chi tiết Hóa đơn";
			Load += frmHoaDon_ChiTiet_Load;
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
			((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox2;
		private DataGridView dataGridView;
		private DataGridViewTextBoxColumn ID;
		private DataGridViewTextBoxColumn TenSP;
		private DataGridViewTextBoxColumn DonGia;
		private DataGridViewTextBoxColumn SoLuongBan;
		private DataGridViewTextBoxColumn ThanhTien;
		private Button btnXoa;
		private Button btnXacNhanBan;
		private NumericUpDown numericUpDown2;
		private Label label6;
		private NumericUpDown numericUpDown1;
		private Label label5;
		private Label label4;
		private ComboBox comboBox1;
		private GroupBox groupBox1;
		private Label label2;
		private Label label1;
		private ComboBox cboHopDong;
		private TextBox txtKhachHang;
		private TextBox txtNhanVien;
		private Label label3;
		private Button btnHuy;
		private Button button2;
		private Button btnThem;
		private Button btnXuat;
		private Button btnLuu;
		private TextBox txtGhiChu;
		private Label label7;
		private TextBox txtTongTien;
		private Label label8;
		private Button btnThoat;
	}
}