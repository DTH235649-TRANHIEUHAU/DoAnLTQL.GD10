namespace DoAn.LTQL.Forms
{
	partial class frmSanPham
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
			colID = new DataGridViewTextBoxColumn();
			colHangSanXuat = new DataGridViewTextBoxColumn();
			colLoaiSanPham = new DataGridViewTextBoxColumn();
			colTenSanPham = new DataGridViewTextBoxColumn();
			colDonGia = new DataGridViewTextBoxColumn();
			colSoLuong = new DataGridViewTextBoxColumn();
			groupBox1 = new GroupBox();
			btnThoat = new Button();
			btnHuyBo = new Button();
			btnLuu = new Button();
			btnXoa = new Button();
			btnSua = new Button();
			btnThem = new Button();
			numDonGia = new NumericUpDown();
			numSoLuong = new NumericUpDown();
			txtMoTa = new TextBox();
			txtTenSanPham = new TextBox();
			cboHangSanXuat = new ComboBox();
			cboLoaiSanPham = new ComboBox();
			label6 = new Label();
			label5 = new Label();
			label4 = new Label();
			label3 = new Label();
			label2 = new Label();
			label1 = new Label();
			groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
			((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
			SuspendLayout();
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(dataGridView);
			groupBox2.Dock = DockStyle.Fill;
			groupBox2.Location = new Point(10, 267);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(1067, 375);
			groupBox2.TabIndex = 3;
			groupBox2.TabStop = false;
			groupBox2.Text = "Danh sách sản phẩm";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AllowUserToDeleteRows = false;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { colID, colHangSanXuat, colLoaiSanPham, colTenSanPham, colDonGia, colSoLuong });
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(3, 27);
			dataGridView.Name = "dataGridView";
			dataGridView.RowHeadersWidth = 62;
			dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView.Size = new Size(1061, 345);
			dataGridView.TabIndex = 0;
			dataGridView.CellClick += dataGridView_CellClick;
			// 
			// colID
			// 
			colID.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			colID.DataPropertyName = "ID";
			colID.HeaderText = "Mã SP";
			colID.MinimumWidth = 8;
			colID.Name = "colID";
			colID.Width = 98;
			// 
			// colHangSanXuat
			// 
			colHangSanXuat.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			colHangSanXuat.DataPropertyName = "TenHang";
			colHangSanXuat.HeaderText = "Hãng Sản Xuất";
			colHangSanXuat.MinimumWidth = 8;
			colHangSanXuat.Name = "colHangSanXuat";
			colHangSanXuat.Width = 120;
			// 
			// colLoaiSanPham
			// 
			colLoaiSanPham.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			colLoaiSanPham.DataPropertyName = "TenLoai";
			colLoaiSanPham.HeaderText = "Loại Sản Phẩm";
			colLoaiSanPham.MinimumWidth = 8;
			colLoaiSanPham.Name = "colLoaiSanPham";
			colLoaiSanPham.Width = 151;
			// 
			// colTenSanPham
			// 
			colTenSanPham.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			colTenSanPham.DataPropertyName = "TenSanPham";
			colTenSanPham.HeaderText = "Tên Sản Phẩm";
			colTenSanPham.MinimumWidth = 8;
			colTenSanPham.Name = "colTenSanPham";
			// 
			// colDonGia
			// 
			colDonGia.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			colDonGia.DataPropertyName = "DonGia";
			colDonGia.HeaderText = "Đơn Giá";
			colDonGia.MinimumWidth = 8;
			colDonGia.Name = "colDonGia";
			colDonGia.Width = 104;
			// 
			// colSoLuong
			// 
			colSoLuong.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			colSoLuong.DataPropertyName = "SoLuong";
			colSoLuong.HeaderText = "Số Lượng";
			colSoLuong.MinimumWidth = 8;
			colSoLuong.Name = "colSoLuong";
			colSoLuong.Width = 116;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btnThoat);
			groupBox1.Controls.Add(btnHuyBo);
			groupBox1.Controls.Add(btnLuu);
			groupBox1.Controls.Add(btnXoa);
			groupBox1.Controls.Add(btnSua);
			groupBox1.Controls.Add(btnThem);
			groupBox1.Controls.Add(numDonGia);
			groupBox1.Controls.Add(numSoLuong);
			groupBox1.Controls.Add(txtMoTa);
			groupBox1.Controls.Add(txtTenSanPham);
			groupBox1.Controls.Add(cboHangSanXuat);
			groupBox1.Controls.Add(cboLoaiSanPham);
			groupBox1.Controls.Add(label6);
			groupBox1.Controls.Add(label5);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Dock = DockStyle.Top;
			groupBox1.Location = new Point(10, 10);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(1067, 257);
			groupBox1.TabIndex = 2;
			groupBox1.TabStop = false;
			groupBox1.Text = "Thông tin sản phẩm";
			// 
			// btnThoat
			// 
			btnThoat.Anchor = AnchorStyles.None;
			btnThoat.Location = new Point(837, 196);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 17;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// btnHuyBo
			// 
			btnHuyBo.Anchor = AnchorStyles.None;
			btnHuyBo.Location = new Point(710, 196);
			btnHuyBo.Name = "btnHuyBo";
			btnHuyBo.Size = new Size(112, 34);
			btnHuyBo.TabIndex = 16;
			btnHuyBo.Text = "Hủy bỏ";
			btnHuyBo.UseVisualStyleBackColor = true;
			btnHuyBo.Click += btnHuyBo_Click;
			// 
			// btnLuu
			// 
			btnLuu.Anchor = AnchorStyles.None;
			btnLuu.Location = new Point(592, 196);
			btnLuu.Name = "btnLuu";
			btnLuu.Size = new Size(112, 34);
			btnLuu.TabIndex = 15;
			btnLuu.Text = "Lưu";
			btnLuu.UseVisualStyleBackColor = true;
			btnLuu.Click += btnLuu_Click;
			// 
			// btnXoa
			// 
			btnXoa.Anchor = AnchorStyles.None;
			btnXoa.Location = new Point(461, 196);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(112, 34);
			btnXoa.TabIndex = 14;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = true;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnSua
			// 
			btnSua.Anchor = AnchorStyles.None;
			btnSua.Location = new Point(333, 196);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(112, 34);
			btnSua.TabIndex = 13;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = true;
			btnSua.Click += btnSua_Click;
			// 
			// btnThem
			// 
			btnThem.Anchor = AnchorStyles.None;
			btnThem.Location = new Point(203, 196);
			btnThem.Name = "btnThem";
			btnThem.Size = new Size(112, 34);
			btnThem.TabIndex = 12;
			btnThem.Text = "Thêm";
			btnThem.UseVisualStyleBackColor = true;
			btnThem.Click += btnThem_Click;
			// 
			// numDonGia
			// 
			numDonGia.Anchor = AnchorStyles.None;
			numDonGia.Location = new Point(791, 89);
			numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
			numDonGia.Name = "numDonGia";
			numDonGia.Size = new Size(260, 31);
			numDonGia.TabIndex = 11;
			numDonGia.ThousandsSeparator = true;
			// 
			// numSoLuong
			// 
			numSoLuong.Anchor = AnchorStyles.None;
			numSoLuong.Location = new Point(791, 40);
			numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
			numSoLuong.Name = "numSoLuong";
			numSoLuong.Size = new Size(260, 31);
			numSoLuong.TabIndex = 10;
			numSoLuong.ThousandsSeparator = true;
			// 
			// txtMoTa
			// 
			txtMoTa.Anchor = AnchorStyles.None;
			txtMoTa.Location = new Point(791, 139);
			txtMoTa.Name = "txtMoTa";
			txtMoTa.Size = new Size(260, 31);
			txtMoTa.TabIndex = 9;
			// 
			// txtTenSanPham
			// 
			txtTenSanPham.Anchor = AnchorStyles.None;
			txtTenSanPham.Location = new Point(181, 139);
			txtTenSanPham.Name = "txtTenSanPham";
			txtTenSanPham.Size = new Size(260, 31);
			txtTenSanPham.TabIndex = 8;
			// 
			// cboHangSanXuat
			// 
			cboHangSanXuat.Anchor = AnchorStyles.None;
			cboHangSanXuat.FormattingEnabled = true;
			cboHangSanXuat.Location = new Point(181, 87);
			cboHangSanXuat.Name = "cboHangSanXuat";
			cboHangSanXuat.Size = new Size(260, 33);
			cboHangSanXuat.TabIndex = 7;
			// 
			// cboLoaiSanPham
			// 
			cboLoaiSanPham.Anchor = AnchorStyles.None;
			cboLoaiSanPham.FormattingEnabled = true;
			cboLoaiSanPham.Location = new Point(181, 37);
			cboLoaiSanPham.Name = "cboLoaiSanPham";
			cboLoaiSanPham.Size = new Size(260, 33);
			cboLoaiSanPham.TabIndex = 6;
			// 
			// label6
			// 
			label6.Anchor = AnchorStyles.None;
			label6.AutoSize = true;
			label6.Location = new Point(673, 95);
			label6.Name = "label6";
			label6.Size = new Size(102, 25);
			label6.TabIndex = 5;
			label6.Text = "Đơn giá (*):";
			// 
			// label5
			// 
			label5.Anchor = AnchorStyles.None;
			label5.AutoSize = true;
			label5.Location = new Point(663, 40);
			label5.Name = "label5";
			label5.Size = new Size(112, 25);
			label5.TabIndex = 4;
			label5.Text = "Số lượng (*):";
			// 
			// label4
			// 
			label4.Anchor = AnchorStyles.None;
			label4.AutoSize = true;
			label4.Location = new Point(629, 142);
			label4.Name = "label4";
			label4.Size = new Size(146, 25);
			label4.TabIndex = 3;
			label4.Text = "Mô tả sản phẩm:";
			// 
			// label3
			// 
			label3.Anchor = AnchorStyles.None;
			label3.AutoSize = true;
			label3.Location = new Point(17, 139);
			label3.Name = "label3";
			label3.Size = new Size(148, 25);
			label3.TabIndex = 2;
			label3.Text = "Tên sản phẩm (*):";
			// 
			// label2
			// 
			label2.Anchor = AnchorStyles.None;
			label2.AutoSize = true;
			label2.Location = new Point(13, 87);
			label2.Name = "label2";
			label2.Size = new Size(152, 25);
			label2.TabIndex = 1;
			label2.Text = "Hãng sản xuất (*):";
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.None;
			label1.AutoSize = true;
			label1.Location = new Point(54, 40);
			label1.Name = "label1";
			label1.Size = new Size(111, 25);
			label1.TabIndex = 0;
			label1.Text = "Phân loại (*):";
			// 
			// frmSanPham
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1087, 652);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			FormBorderStyle = FormBorderStyle.None;
			Name = "frmSanPham";
			Padding = new Padding(10);
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Sản Phẩm";
			WindowState = FormWindowState.Maximized;
			Load += frmSanPham_Load;
			groupBox2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
			((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox2;
		private GroupBox groupBox1;
		private Button btnThoat;
		private Button btnHuyBo;
		private Button btnLuu;
		private Button btnXoa;
		private Button btnSua;
		private Button btnThem;
		private NumericUpDown numDonGia;
		private NumericUpDown numSoLuong;
		private TextBox txtMoTa;
		private TextBox txtTenSanPham;
		private ComboBox cboHangSanXuat;
		private ComboBox cboLoaiSanPham;
		private Label label6;
		private Label label5;
		private Label label4;
		private Label label3;
		private Label label2;
		private Label label1;
		private DataGridView dataGridView;
		private DataGridViewTextBoxColumn colID;
		private DataGridViewTextBoxColumn colHangSanXuat;
		private DataGridViewTextBoxColumn colLoaiSanPham;
		private DataGridViewTextBoxColumn colTenSanPham;
		private DataGridViewTextBoxColumn colDonGia;
		private DataGridViewTextBoxColumn colSoLuong;
	}
}