namespace DoAn.LTQL.Forms
{
	partial class frmDanhSachHopDong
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
			btnThoat = new Button();
			btnXoa = new Button();
			btnLamMoi = new Button();
			btnTim = new Button();
			txtTim = new TextBox();
			label1 = new Label();
			groupBox2 = new GroupBox();
			dgvHopDong = new DataGridView();
			groupBox3 = new GroupBox();
			dgvChiTiet = new DataGridView();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvHopDong).BeginInit();
			groupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
			SuspendLayout();
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btnThoat);
			groupBox1.Controls.Add(btnXoa);
			groupBox1.Controls.Add(btnLamMoi);
			groupBox1.Controls.Add(btnTim);
			groupBox1.Controls.Add(txtTim);
			groupBox1.Controls.Add(label1);
			groupBox1.Dock = DockStyle.Top;
			groupBox1.Location = new Point(10, 10);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(1058, 166);
			groupBox1.TabIndex = 0;
			groupBox1.TabStop = false;
			groupBox1.Text = "Các chức năng";
			// 
			// btnThoat
			// 
			btnThoat.Anchor = AnchorStyles.None;
			btnThoat.Location = new Point(793, 104);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 5;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// btnXoa
			// 
			btnXoa.Anchor = AnchorStyles.None;
			btnXoa.Location = new Point(483, 104);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(172, 34);
			btnXoa.TabIndex = 4;
			btnXoa.Text = "Xóa Hợp Đồng";
			btnXoa.UseVisualStyleBackColor = true;
			btnXoa.Click += btnXoa_Click_1;
			// 
			// btnLamMoi
			// 
			btnLamMoi.Anchor = AnchorStyles.None;
			btnLamMoi.Location = new Point(233, 104);
			btnLamMoi.Name = "btnLamMoi";
			btnLamMoi.Size = new Size(112, 34);
			btnLamMoi.TabIndex = 3;
			btnLamMoi.Text = "Làm mới";
			btnLamMoi.UseVisualStyleBackColor = true;
			btnLamMoi.Click += btnLamMoi_Click;
			// 
			// btnTim
			// 
			btnTim.Anchor = AnchorStyles.None;
			btnTim.Location = new Point(930, 36);
			btnTim.Name = "btnTim";
			btnTim.Size = new Size(69, 34);
			btnTim.TabIndex = 2;
			btnTim.Text = "Tìm";
			btnTim.UseVisualStyleBackColor = true;
			btnTim.Click += btnTim_Click;
			// 
			// txtTim
			// 
			txtTim.Anchor = AnchorStyles.None;
			txtTim.Location = new Point(233, 38);
			txtTim.Name = "txtTim";
			txtTim.Size = new Size(672, 31);
			txtTim.TabIndex = 1;
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.None;
			label1.AutoSize = true;
			label1.Location = new Point(21, 38);
			label1.Name = "label1";
			label1.Size = new Size(217, 25);
			label1.TabIndex = 0;
			label1.Text = "Nhập tên Khách Hàng (*): ";
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(dgvHopDong);
			groupBox2.Dock = DockStyle.Fill;
			groupBox2.Location = new Point(10, 176);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(1058, 188);
			groupBox2.TabIndex = 1;
			groupBox2.TabStop = false;
			groupBox2.Text = "Thông tin Danh sách hợp đồng";
			// 
			// dgvHopDong
			// 
			dgvHopDong.AllowUserToAddRows = false;
			dgvHopDong.AllowUserToDeleteRows = false;
			dgvHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvHopDong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvHopDong.Dock = DockStyle.Fill;
			dgvHopDong.Location = new Point(3, 27);
			dgvHopDong.MultiSelect = false;
			dgvHopDong.Name = "dgvHopDong";
			dgvHopDong.RowHeadersVisible = false;
			dgvHopDong.RowHeadersWidth = 62;
			dgvHopDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgvHopDong.Size = new Size(1052, 158);
			dgvHopDong.TabIndex = 0;
			dgvHopDong.CellClick += dgvHopDong_CellClick;
			// 
			// groupBox3
			// 
			groupBox3.Controls.Add(dgvChiTiet);
			groupBox3.Dock = DockStyle.Bottom;
			groupBox3.Location = new Point(10, 364);
			groupBox3.Name = "groupBox3";
			groupBox3.Size = new Size(1058, 320);
			groupBox3.TabIndex = 1;
			groupBox3.TabStop = false;
			groupBox3.Text = "Chi tiết lịch trả lời";
			// 
			// dgvChiTiet
			// 
			dgvChiTiet.AllowUserToAddRows = false;
			dgvChiTiet.AllowUserToDeleteRows = false;
			dgvChiTiet.AllowUserToOrderColumns = true;
			dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvChiTiet.Dock = DockStyle.Fill;
			dgvChiTiet.Location = new Point(3, 27);
			dgvChiTiet.Name = "dgvChiTiet";
			dgvChiTiet.RowHeadersVisible = false;
			dgvChiTiet.RowHeadersWidth = 62;
			dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgvChiTiet.Size = new Size(1052, 290);
			dgvChiTiet.TabIndex = 0;
			// 
			// frmDanhSachHopDong
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1078, 694);
			Controls.Add(groupBox2);
			Controls.Add(groupBox3);
			Controls.Add(groupBox1);
			Name = "frmDanhSachHopDong";
			Padding = new Padding(10);
			Text = "frmDanhSachHopDong";
			Load += frmDanhSachHopDong_Load;
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dgvHopDong).EndInit();
			groupBox3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox1;
		private GroupBox groupBox2;
		private DataGridView dgvHopDong;
		private GroupBox groupBox3;
		private DataGridView dgvChiTiet;
		private Button btnXoa;
		private Button btnLamMoi;
		private Button btnTim;
		private TextBox txtTim;
		private Label label1;
		private Button btnThoat;
	}
}