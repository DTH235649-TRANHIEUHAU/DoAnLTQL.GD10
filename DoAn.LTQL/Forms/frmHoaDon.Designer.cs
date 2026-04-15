namespace DoAn.LTQL.Forms
{
	partial class frmHoaDon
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
			btnXuat = new Button();
			btnThoat = new Button();
			btnXoa = new Button();
			btnLapHoaDon = new Button();
			groupBox1 = new GroupBox();
			dataGridView = new DataGridView();
			groupBox2 = new GroupBox();
			ID = new DataGridViewTextBoxColumn();
			HovaTenNV = new DataGridViewTextBoxColumn();
			HovaTenKH = new DataGridViewTextBoxColumn();
			NgayLap = new DataGridViewTextBoxColumn();
			TongTienHoaDon = new DataGridViewTextBoxColumn();
			XemChiTiet = new DataGridViewTextBoxColumn();
			groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			groupBox2.SuspendLayout();
			SuspendLayout();
			// 
			// btnXuat
			// 
			btnXuat.Anchor = AnchorStyles.None;
			btnXuat.Location = new Point(552, 43);
			btnXuat.Name = "btnXuat";
			btnXuat.Size = new Size(112, 34);
			btnXuat.TabIndex = 15;
			btnXuat.Text = "Xuất Excel";
			btnXuat.UseVisualStyleBackColor = true;
			btnXuat.Click += btnXuat_Click;
			// 
			// btnThoat
			// 
			btnThoat.Anchor = AnchorStyles.None;
			btnThoat.Location = new Point(800, 43);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(90, 34);
			btnThoat.TabIndex = 13;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// btnXoa
			// 
			btnXoa.Anchor = AnchorStyles.None;
			btnXoa.Location = new Point(332, 43);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(90, 34);
			btnXoa.TabIndex = 12;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = true;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnLapHoaDon
			// 
			btnLapHoaDon.Anchor = AnchorStyles.None;
			btnLapHoaDon.Location = new Point(39, 37);
			btnLapHoaDon.Name = "btnLapHoaDon";
			btnLapHoaDon.Size = new Size(166, 46);
			btnLapHoaDon.TabIndex = 9;
			btnLapHoaDon.Text = "Lập hóa đơn mới";
			btnLapHoaDon.UseVisualStyleBackColor = true;
			btnLapHoaDon.Click += btnLapHoaDon_Click;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(dataGridView);
			groupBox1.Dock = DockStyle.Fill;
			groupBox1.Location = new Point(0, 0);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(920, 491);
			groupBox1.TabIndex = 8;
			groupBox1.TabStop = false;
			groupBox1.Text = "Danh sách hóa đơn";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, HovaTenNV, HovaTenKH, NgayLap, TongTienHoaDon, XemChiTiet });
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(3, 27);
			dataGridView.MultiSelect = false;
			dataGridView.Name = "dataGridView";
			dataGridView.RowHeadersWidth = 62;
			dataGridView.Size = new Size(914, 461);
			dataGridView.TabIndex = 0;
			dataGridView.CellContentClick += dataGridView_CellContentClick;
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(btnThoat);
			groupBox2.Controls.Add(btnXoa);
			groupBox2.Controls.Add(btnXuat);
			groupBox2.Controls.Add(btnLapHoaDon);
			groupBox2.Dock = DockStyle.Bottom;
			groupBox2.Location = new Point(0, 386);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(920, 105);
			groupBox2.TabIndex = 16;
			groupBox2.TabStop = false;
			groupBox2.Text = "Các chức năng";
			// 
			// ID
			// 
			ID.DataPropertyName = "ID";
			ID.HeaderText = "ID";
			ID.MinimumWidth = 8;
			ID.Name = "ID";
			// 
			// HovaTenNV
			// 
			HovaTenNV.HeaderText = "Nhân viên";
			HovaTenNV.MinimumWidth = 8;
			HovaTenNV.Name = "HovaTenNV";
			// 
			// HovaTenKH
			// 
			HovaTenKH.DataPropertyName = "KhachHang";
			HovaTenKH.HeaderText = "Khách hàng";
			HovaTenKH.MinimumWidth = 8;
			HovaTenKH.Name = "HovaTenKH";
			// 
			// NgayLap
			// 
			NgayLap.DataPropertyName = "NgayLap";
			NgayLap.HeaderText = "Ngày lập";
			NgayLap.MinimumWidth = 8;
			NgayLap.Name = "NgayLap";
			// 
			// TongTienHoaDon
			// 
			TongTienHoaDon.DataPropertyName = "SoTien";
			TongTienHoaDon.HeaderText = "Tổng tiền";
			TongTienHoaDon.MinimumWidth = 8;
			TongTienHoaDon.Name = "TongTienHoaDon";
			// 
			// XemChiTiet
			// 
			XemChiTiet.HeaderText = "Chi tiết";
			XemChiTiet.MinimumWidth = 8;
			XemChiTiet.Name = "XemChiTiet";
			// 
			// frmHoaDon
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(920, 491);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "frmHoaDon";
			Text = "frmHoaDon";
			Load += frmHoaDon_Load;
			groupBox1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			groupBox2.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private Button btnXuat;
		private Button btnThoat;
		private Button btnXoa;
		private Button btnLapHoaDon;
		private GroupBox groupBox1;
		private DataGridView dataGridView;
		private GroupBox groupBox2;
		private DataGridViewTextBoxColumn ID;
		private DataGridViewTextBoxColumn HovaTenNV;
		private DataGridViewTextBoxColumn HovaTenKH;
		private DataGridViewTextBoxColumn NgayLap;
		private DataGridViewTextBoxColumn TongTienHoaDon;
		private DataGridViewTextBoxColumn XemChiTiet;
	}
}