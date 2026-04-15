namespace DoAn.LTQL.Forms
{
	partial class frmNhanVien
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
			colHoVaTen = new DataGridViewTextBoxColumn();
			colDienThoai = new DataGridViewTextBoxColumn();
			colDiaChi = new DataGridViewTextBoxColumn();
			colTenDangNhap = new DataGridViewTextBoxColumn();
			colQuyenHan = new DataGridViewTextBoxColumn();
			groupBox1 = new GroupBox();
			textBox1 = new TextBox();
			cboQuyenHan = new ComboBox();
			btnThoat = new Button();
			btnXoa = new Button();
			btnTimKiem = new Button();
			btnHuyBo = new Button();
			btnSua = new Button();
			btnLuu = new Button();
			btnThem = new Button();
			txtMatKhau = new TextBox();
			txtTenDangNhap = new TextBox();
			txtDiaChi = new TextBox();
			txtDienThoai = new TextBox();
			txtHoVaTen = new TextBox();
			label6 = new Label();
			label5 = new Label();
			label4 = new Label();
			label3 = new Label();
			label2 = new Label();
			label1 = new Label();
			groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(dataGridView);
			groupBox2.Dock = DockStyle.Fill;
			groupBox2.Location = new Point(0, 226);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(1129, 436);
			groupBox2.TabIndex = 3;
			groupBox2.TabStop = false;
			groupBox2.Text = "Danh sách nhân viên";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AllowUserToDeleteRows = false;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { colID, colHoVaTen, colDienThoai, colDiaChi, colTenDangNhap, colQuyenHan });
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(3, 27);
			dataGridView.MultiSelect = false;
			dataGridView.Name = "dataGridView";
			dataGridView.RowHeadersWidth = 62;
			dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView.Size = new Size(1123, 406);
			dataGridView.TabIndex = 0;
			dataGridView.CellFormatting += dataGridView_CellFormatting;
			// 
			// colID
			// 
			colID.DataPropertyName = "ID";
			colID.HeaderText = "ID";
			colID.MinimumWidth = 8;
			colID.Name = "colID";
			// 
			// colHoVaTen
			// 
			colHoVaTen.DataPropertyName = "HoVaTen";
			colHoVaTen.HeaderText = "Họ và tên";
			colHoVaTen.MinimumWidth = 8;
			colHoVaTen.Name = "colHoVaTen";
			// 
			// colDienThoai
			// 
			colDienThoai.DataPropertyName = "DienThoai";
			colDienThoai.HeaderText = "Điện thoại";
			colDienThoai.MinimumWidth = 8;
			colDienThoai.Name = "colDienThoai";
			// 
			// colDiaChi
			// 
			colDiaChi.DataPropertyName = "DiaChi";
			colDiaChi.HeaderText = "Địa chỉ";
			colDiaChi.MinimumWidth = 8;
			colDiaChi.Name = "colDiaChi";
			// 
			// colTenDangNhap
			// 
			colTenDangNhap.DataPropertyName = "TenDangNhap";
			colTenDangNhap.HeaderText = "Tên đăng nhập";
			colTenDangNhap.MinimumWidth = 8;
			colTenDangNhap.Name = "colTenDangNhap";
			// 
			// colQuyenHan
			// 
			colQuyenHan.DataPropertyName = "QuyenHan";
			colQuyenHan.HeaderText = "Quyền hạn";
			colQuyenHan.MinimumWidth = 8;
			colQuyenHan.Name = "colQuyenHan";
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(textBox1);
			groupBox1.Controls.Add(cboQuyenHan);
			groupBox1.Controls.Add(btnThoat);
			groupBox1.Controls.Add(btnXoa);
			groupBox1.Controls.Add(btnTimKiem);
			groupBox1.Controls.Add(btnHuyBo);
			groupBox1.Controls.Add(btnSua);
			groupBox1.Controls.Add(btnLuu);
			groupBox1.Controls.Add(btnThem);
			groupBox1.Controls.Add(txtMatKhau);
			groupBox1.Controls.Add(txtTenDangNhap);
			groupBox1.Controls.Add(txtDiaChi);
			groupBox1.Controls.Add(txtDienThoai);
			groupBox1.Controls.Add(txtHoVaTen);
			groupBox1.Controls.Add(label6);
			groupBox1.Controls.Add(label5);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Dock = DockStyle.Top;
			groupBox1.Location = new Point(0, 0);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(1129, 226);
			groupBox1.TabIndex = 2;
			groupBox1.TabStop = false;
			groupBox1.Text = "Thông tin nhân viên";
			// 
			// textBox1
			// 
			textBox1.Anchor = AnchorStyles.None;
			textBox1.Location = new Point(227, 29);
			textBox1.Name = "textBox1";
			textBox1.Size = new Size(816, 31);
			textBox1.TabIndex = 22;
			// 
			// cboQuyenHan
			// 
			cboQuyenHan.Anchor = AnchorStyles.None;
			cboQuyenHan.DropDownStyle = ComboBoxStyle.DropDownList;
			cboQuyenHan.FormattingEnabled = true;
			cboQuyenHan.Items.AddRange(new object[] { "Nhân Viên", "Quản Lý" });
			cboQuyenHan.Location = new Point(602, 186);
			cboQuyenHan.Name = "cboQuyenHan";
			cboQuyenHan.Size = new Size(232, 33);
			cboQuyenHan.TabIndex = 21;
			// 
			// btnThoat
			// 
			btnThoat.Anchor = AnchorStyles.None;
			btnThoat.Location = new Point(1003, 186);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 20;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// btnXoa
			// 
			btnXoa.Anchor = AnchorStyles.None;
			btnXoa.ForeColor = Color.Red;
			btnXoa.Location = new Point(853, 185);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(112, 34);
			btnXoa.TabIndex = 14;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = true;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnTimKiem
			// 
			btnTimKiem.Anchor = AnchorStyles.None;
			btnTimKiem.Location = new Point(76, 30);
			btnTimKiem.Name = "btnTimKiem";
			btnTimKiem.Size = new Size(112, 34);
			btnTimKiem.TabIndex = 15;
			btnTimKiem.Text = "Tìm kiếm";
			btnTimKiem.UseVisualStyleBackColor = true;
			// 
			// btnHuyBo
			// 
			btnHuyBo.Anchor = AnchorStyles.None;
			btnHuyBo.Location = new Point(1003, 140);
			btnHuyBo.Name = "btnHuyBo";
			btnHuyBo.Size = new Size(112, 34);
			btnHuyBo.TabIndex = 18;
			btnHuyBo.Text = "Hủy bỏ";
			btnHuyBo.UseVisualStyleBackColor = true;
			btnHuyBo.Click += btnHuyBo_Click;
			// 
			// btnSua
			// 
			btnSua.Anchor = AnchorStyles.None;
			btnSua.Location = new Point(853, 139);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(112, 34);
			btnSua.TabIndex = 13;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = true;
			btnSua.Click += btnSua_Click;
			// 
			// btnLuu
			// 
			btnLuu.Anchor = AnchorStyles.None;
			btnLuu.Location = new Point(1003, 90);
			btnLuu.Name = "btnLuu";
			btnLuu.Size = new Size(112, 34);
			btnLuu.TabIndex = 16;
			btnLuu.Text = "Lưu";
			btnLuu.UseVisualStyleBackColor = true;
			btnLuu.Click += btnLuu_Click;
			// 
			// btnThem
			// 
			btnThem.Anchor = AnchorStyles.None;
			btnThem.Location = new Point(853, 89);
			btnThem.Name = "btnThem";
			btnThem.Size = new Size(112, 34);
			btnThem.TabIndex = 12;
			btnThem.Text = "Thêm";
			btnThem.UseVisualStyleBackColor = true;
			btnThem.Click += btnThem_Click;
			// 
			// txtMatKhau
			// 
			txtMatKhau.Anchor = AnchorStyles.None;
			txtMatKhau.Location = new Point(601, 140);
			txtMatKhau.Name = "txtMatKhau";
			txtMatKhau.Size = new Size(233, 31);
			txtMatKhau.TabIndex = 10;
			// 
			// txtTenDangNhap
			// 
			txtTenDangNhap.Anchor = AnchorStyles.None;
			txtTenDangNhap.Location = new Point(601, 90);
			txtTenDangNhap.Name = "txtTenDangNhap";
			txtTenDangNhap.Size = new Size(233, 31);
			txtTenDangNhap.TabIndex = 9;
			txtTenDangNhap.UseSystemPasswordChar = true;
			// 
			// txtDiaChi
			// 
			txtDiaChi.Anchor = AnchorStyles.None;
			txtDiaChi.Location = new Point(145, 186);
			txtDiaChi.Name = "txtDiaChi";
			txtDiaChi.Size = new Size(293, 31);
			txtDiaChi.TabIndex = 8;
			// 
			// txtDienThoai
			// 
			txtDienThoai.Anchor = AnchorStyles.None;
			txtDienThoai.Location = new Point(145, 137);
			txtDienThoai.Name = "txtDienThoai";
			txtDienThoai.Size = new Size(293, 31);
			txtDienThoai.TabIndex = 7;
			// 
			// txtHoVaTen
			// 
			txtHoVaTen.Anchor = AnchorStyles.None;
			txtHoVaTen.Location = new Point(145, 90);
			txtHoVaTen.Name = "txtHoVaTen";
			txtHoVaTen.Size = new Size(293, 31);
			txtHoVaTen.TabIndex = 6;
			// 
			// label6
			// 
			label6.Anchor = AnchorStyles.None;
			label6.AutoSize = true;
			label6.Location = new Point(470, 189);
			label6.Name = "label6";
			label6.Size = new Size(125, 25);
			label6.TabIndex = 5;
			label6.Text = "Quyền hạn (*):";
			// 
			// label5
			// 
			label5.Anchor = AnchorStyles.None;
			label5.AutoSize = true;
			label5.Location = new Point(482, 140);
			label5.Name = "label5";
			label5.Size = new Size(113, 25);
			label5.TabIndex = 4;
			label5.Text = "Mật khẩu (*):";
			// 
			// label4
			// 
			label4.Anchor = AnchorStyles.None;
			label4.AutoSize = true;
			label4.Location = new Point(439, 93);
			label4.Name = "label4";
			label4.Size = new Size(156, 25);
			label4.TabIndex = 3;
			label4.Text = "Tên đăng nhập (*):";
			// 
			// label3
			// 
			label3.Anchor = AnchorStyles.None;
			label3.AutoSize = true;
			label3.Location = new Point(59, 186);
			label3.Name = "label3";
			label3.Size = new Size(69, 25);
			label3.TabIndex = 2;
			label3.Text = "Địa chỉ:";
			// 
			// label2
			// 
			label2.Anchor = AnchorStyles.None;
			label2.AutoSize = true;
			label2.Location = new Point(31, 137);
			label2.Name = "label2";
			label2.Size = new Size(97, 25);
			label2.TabIndex = 1;
			label2.Text = "Điện thoại:";
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.None;
			label1.AutoSize = true;
			label1.Location = new Point(11, 90);
			label1.Name = "label1";
			label1.Size = new Size(117, 25);
			label1.TabIndex = 0;
			label1.Text = "Họ và Tên (*):";
			// 
			// frmNhanVien
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1129, 662);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "frmNhanVien";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Nhân Viên";
			Load += frmNhanVien_Load;
			groupBox2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox2;
		private DataGridView dataGridView;
		private GroupBox groupBox1;
		private ComboBox cboQuyenHan;
		private Button btnThoat;
		private Button btnXoa;
		private Button btnTimKiem;
		private Button btnHuyBo;
		private Button btnSua;
		private Button btnLuu;
		private Button btnThem;
		private TextBox txtMatKhau;
		private TextBox txtTenDangNhap;
		private TextBox txtDiaChi;
		private TextBox txtDienThoai;
		private TextBox txtHoVaTen;
		private Label label6;
		private Label label5;
		private Label label4;
		private Label label3;
		private Label label2;
		private Label label1;
		private TextBox textBox1;
		private DataGridViewTextBoxColumn colID;
		private DataGridViewTextBoxColumn colHoVaTen;
		private DataGridViewTextBoxColumn colDienThoai;
		private DataGridViewTextBoxColumn colDiaChi;
		private DataGridViewTextBoxColumn colTenDangNhap;
		private DataGridViewTextBoxColumn colQuyenHan;
	}
}