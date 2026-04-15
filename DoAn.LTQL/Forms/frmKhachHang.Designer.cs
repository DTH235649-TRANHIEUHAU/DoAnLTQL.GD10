namespace DoAn.LTQL.Forms
{
	partial class frmKhachHang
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
			colDT = new DataGridViewTextBoxColumn();
			colDC = new DataGridViewTextBoxColumn();
			colCCCD = new DataGridViewTextBoxColumn();
			colGioiTinh = new DataGridViewTextBoxColumn();
			groupBox1 = new GroupBox();
			btnTimKiem = new Button();
			radNu = new RadioButton();
			txtTimKiem = new TextBox();
			radNam = new RadioButton();
			label4 = new Label();
			txtCCCD = new Label();
			textBox1 = new TextBox();
			btnThoat = new Button();
			btnXoa = new Button();
			btnHuyBo = new Button();
			btnSua = new Button();
			btnLuu = new Button();
			btnThem = new Button();
			txtDienThoai = new TextBox();
			txtDiaChi = new TextBox();
			txtHoVaTen = new TextBox();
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
			groupBox2.Location = new Point(0, 248);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(1122, 348);
			groupBox2.TabIndex = 3;
			groupBox2.TabStop = false;
			groupBox2.Text = "Danh sách khách hàng";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AllowUserToDeleteRows = false;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { colID, colHoVaTen, colDT, colDC, colCCCD, colGioiTinh });
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(3, 27);
			dataGridView.MultiSelect = false;
			dataGridView.Name = "dataGridView";
			dataGridView.RowHeadersWidth = 62;
			dataGridView.Size = new Size(1116, 318);
			dataGridView.TabIndex = 0;
			dataGridView.CellClick += dataGridView_CellClick;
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
			colHoVaTen.HeaderText = "Họ và Tên";
			colHoVaTen.MinimumWidth = 8;
			colHoVaTen.Name = "colHoVaTen";
			// 
			// colDT
			// 
			colDT.DataPropertyName = "DienThoai";
			colDT.HeaderText = "Điện thoại";
			colDT.MinimumWidth = 8;
			colDT.Name = "colDT";
			// 
			// colDC
			// 
			colDC.DataPropertyName = "DiaChi";
			colDC.HeaderText = "Địa chỉ";
			colDC.MinimumWidth = 8;
			colDC.Name = "colDC";
			// 
			// colCCCD
			// 
			colCCCD.DataPropertyName = "CCCD";
			colCCCD.HeaderText = "CCCD";
			colCCCD.MinimumWidth = 8;
			colCCCD.Name = "colCCCD";
			// 
			// colGioiTinh
			// 
			colGioiTinh.DataPropertyName = "GioiTinh";
			colGioiTinh.HeaderText = "Giới tính";
			colGioiTinh.MinimumWidth = 8;
			colGioiTinh.Name = "colGioiTinh";
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btnTimKiem);
			groupBox1.Controls.Add(radNu);
			groupBox1.Controls.Add(txtTimKiem);
			groupBox1.Controls.Add(radNam);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(txtCCCD);
			groupBox1.Controls.Add(textBox1);
			groupBox1.Controls.Add(btnThoat);
			groupBox1.Controls.Add(btnXoa);
			groupBox1.Controls.Add(btnHuyBo);
			groupBox1.Controls.Add(btnSua);
			groupBox1.Controls.Add(btnLuu);
			groupBox1.Controls.Add(btnThem);
			groupBox1.Controls.Add(txtDienThoai);
			groupBox1.Controls.Add(txtDiaChi);
			groupBox1.Controls.Add(txtHoVaTen);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Dock = DockStyle.Top;
			groupBox1.Location = new Point(0, 0);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(1122, 248);
			groupBox1.TabIndex = 2;
			groupBox1.TabStop = false;
			groupBox1.Text = "Thông tin khách hàng";
			// 
			// btnTimKiem
			// 
			btnTimKiem.Anchor = AnchorStyles.None;
			btnTimKiem.Location = new Point(24, 27);
			btnTimKiem.Name = "btnTimKiem";
			btnTimKiem.Size = new Size(112, 34);
			btnTimKiem.TabIndex = 9;
			btnTimKiem.Text = "Tìm kiếm";
			btnTimKiem.UseVisualStyleBackColor = true;
			// 
			// radNu
			// 
			radNu.Anchor = AnchorStyles.None;
			radNu.AutoSize = true;
			radNu.Location = new Point(662, 97);
			radNu.Name = "radNu";
			radNu.Size = new Size(61, 29);
			radNu.TabIndex = 16;
			radNu.TabStop = true;
			radNu.Text = "Nữ";
			radNu.UseVisualStyleBackColor = true;
			// 
			// txtTimKiem
			// 
			txtTimKiem.Anchor = AnchorStyles.None;
			txtTimKiem.Location = new Point(162, 30);
			txtTimKiem.Name = "txtTimKiem";
			txtTimKiem.Size = new Size(915, 31);
			txtTimKiem.TabIndex = 18;
			// 
			// radNam
			// 
			radNam.Anchor = AnchorStyles.None;
			radNam.AutoSize = true;
			radNam.Location = new Point(567, 97);
			radNam.Name = "radNam";
			radNam.Size = new Size(75, 29);
			radNam.TabIndex = 15;
			radNam.TabStop = true;
			radNam.Text = "Nam";
			radNam.UseVisualStyleBackColor = true;
			// 
			// label4
			// 
			label4.Anchor = AnchorStyles.None;
			label4.AutoSize = true;
			label4.Location = new Point(439, 99);
			label4.Name = "label4";
			label4.Size = new Size(108, 25);
			label4.TabIndex = 14;
			label4.Text = "Giới Tính (*):";
			// 
			// txtCCCD
			// 
			txtCCCD.Anchor = AnchorStyles.None;
			txtCCCD.AutoSize = true;
			txtCCCD.Location = new Point(51, 149);
			txtCCCD.Name = "txtCCCD";
			txtCCCD.Size = new Size(85, 25);
			txtCCCD.TabIndex = 13;
			txtCCCD.Text = "CCCD (*):";
			// 
			// textBox1
			// 
			textBox1.Anchor = AnchorStyles.None;
			textBox1.Location = new Point(162, 143);
			textBox1.Name = "textBox1";
			textBox1.Size = new Size(271, 31);
			textBox1.TabIndex = 12;
			// 
			// btnThoat
			// 
			btnThoat.Anchor = AnchorStyles.None;
			btnThoat.Location = new Point(965, 140);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 11;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// btnXoa
			// 
			btnXoa.Anchor = AnchorStyles.None;
			btnXoa.ForeColor = Color.Red;
			btnXoa.Location = new Point(826, 141);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(112, 34);
			btnXoa.TabIndex = 8;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = true;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnHuyBo
			// 
			btnHuyBo.Anchor = AnchorStyles.None;
			btnHuyBo.Location = new Point(965, 186);
			btnHuyBo.Name = "btnHuyBo";
			btnHuyBo.Size = new Size(112, 34);
			btnHuyBo.TabIndex = 10;
			btnHuyBo.Text = "Hủy bỏ";
			btnHuyBo.UseVisualStyleBackColor = true;
			btnHuyBo.Click += btnHuyBo_Click;
			// 
			// btnSua
			// 
			btnSua.Anchor = AnchorStyles.None;
			btnSua.Location = new Point(826, 189);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(112, 34);
			btnSua.TabIndex = 7;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = true;
			btnSua.Click += btnSua_Click;
			// 
			// btnLuu
			// 
			btnLuu.Anchor = AnchorStyles.None;
			btnLuu.Location = new Point(965, 90);
			btnLuu.Name = "btnLuu";
			btnLuu.Size = new Size(112, 34);
			btnLuu.TabIndex = 9;
			btnLuu.Text = "Lưu";
			btnLuu.UseVisualStyleBackColor = true;
			btnLuu.Click += btnLuu_Click;
			// 
			// btnThem
			// 
			btnThem.Anchor = AnchorStyles.None;
			btnThem.Location = new Point(826, 90);
			btnThem.Name = "btnThem";
			btnThem.Size = new Size(112, 34);
			btnThem.TabIndex = 6;
			btnThem.Text = "Thêm";
			btnThem.UseVisualStyleBackColor = true;
			btnThem.Click += btnThem_Click;
			// 
			// txtDienThoai
			// 
			txtDienThoai.Anchor = AnchorStyles.None;
			txtDienThoai.Location = new Point(545, 143);
			txtDienThoai.Name = "txtDienThoai";
			txtDienThoai.Size = new Size(211, 31);
			txtDienThoai.TabIndex = 5;
			// 
			// txtDiaChi
			// 
			txtDiaChi.Anchor = AnchorStyles.None;
			txtDiaChi.Location = new Point(162, 189);
			txtDiaChi.Name = "txtDiaChi";
			txtDiaChi.Size = new Size(594, 31);
			txtDiaChi.TabIndex = 4;
			// 
			// txtHoVaTen
			// 
			txtHoVaTen.Anchor = AnchorStyles.None;
			txtHoVaTen.Location = new Point(162, 99);
			txtHoVaTen.Name = "txtHoVaTen";
			txtHoVaTen.Size = new Size(271, 31);
			txtHoVaTen.TabIndex = 3;
			// 
			// label3
			// 
			label3.Anchor = AnchorStyles.None;
			label3.AutoSize = true;
			label3.Location = new Point(450, 146);
			label3.Name = "label3";
			label3.Size = new Size(97, 25);
			label3.TabIndex = 2;
			label3.Text = "Điện thoại:";
			// 
			// label2
			// 
			label2.Anchor = AnchorStyles.None;
			label2.AutoSize = true;
			label2.Location = new Point(44, 189);
			label2.Name = "label2";
			label2.Size = new Size(92, 25);
			label2.TabIndex = 1;
			label2.Text = "Địa chỉ (*):";
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.None;
			label1.AutoSize = true;
			label1.Location = new Point(20, 102);
			label1.Name = "label1";
			label1.Size = new Size(116, 25);
			label1.TabIndex = 0;
			label1.Text = "Họ và tên (*):";
			// 
			// frmKhachHang
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1122, 596);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "frmKhachHang";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Khách Hàng";
			Load += frmKhachHang_Load;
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
		private Button btnThoat;
		private Button btnXoa;
		private Button btnTimKiem;
		private Button btnHuyBo;
		private Button btnSua;
		private Button btnLuu;
		private Button btnThem;
		private TextBox txtDienThoai;
		private TextBox txtDiaChi;
		private TextBox txtHoVaTen;
		private Label label3;
		private Label label2;
		private Label label1;
		private Label txtCCCD;
		private TextBox textBox1;
		private RadioButton radNam;
		private Label label4;
		private RadioButton radNu;
		private TextBox txtTimKiem;
		private DataGridViewTextBoxColumn colID;
		private DataGridViewTextBoxColumn colHoVaTen;
		private DataGridViewTextBoxColumn colDT;
		private DataGridViewTextBoxColumn colDC;
		private DataGridViewTextBoxColumn colCCCD;
		private DataGridViewTextBoxColumn colGioiTinh;
	}
}