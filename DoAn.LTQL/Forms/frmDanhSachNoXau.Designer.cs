namespace DoAn.LTQL.Forms
{
	partial class frmDanhSachNoXau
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
			DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
			label1 = new Label();
			groupBox1 = new GroupBox();
			btnThoat = new Button();
			btnXuat = new Button();
			btnLayDanhSach = new Button();
			groupBox2 = new GroupBox();
			dataGridView = new DataGridView();
			ID = new DataGridViewTextBoxColumn();
			KhachHang = new DataGridViewTextBoxColumn();
			SDT = new DataGridViewTextBoxColumn();
			NgayDenHan = new DataGridViewTextBoxColumn();
			SoTienNo = new DataGridViewTextBoxColumn();
			SoNgayTre = new DataGridViewTextBoxColumn();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.None;
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.ForeColor = Color.Red;
			label1.Location = new Point(160, 46);
			label1.Name = "label1";
			label1.Size = new Size(713, 38);
			label1.TabIndex = 0;
			label1.Text = "DANH SÁCH KHÁCH HÀNG QUÁ HẠN THANH TOÁN";
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btnThoat);
			groupBox1.Controls.Add(btnXuat);
			groupBox1.Controls.Add(btnLayDanhSach);
			groupBox1.Controls.Add(label1);
			groupBox1.Dock = DockStyle.Top;
			groupBox1.Location = new Point(10, 10);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(978, 176);
			groupBox1.TabIndex = 1;
			groupBox1.TabStop = false;
			// 
			// btnThoat
			// 
			btnThoat.Anchor = AnchorStyles.None;
			btnThoat.Location = new Point(761, 115);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 3;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// btnXuat
			// 
			btnXuat.Anchor = AnchorStyles.None;
			btnXuat.Location = new Point(451, 115);
			btnXuat.Name = "btnXuat";
			btnXuat.Size = new Size(112, 34);
			btnXuat.TabIndex = 2;
			btnXuat.Text = "Xuất Excel";
			btnXuat.UseVisualStyleBackColor = true;
			btnXuat.Click += btnXuat_Click;
			// 
			// btnLayDanhSach
			// 
			btnLayDanhSach.Anchor = AnchorStyles.None;
			btnLayDanhSach.Location = new Point(160, 115);
			btnLayDanhSach.Name = "btnLayDanhSach";
			btnLayDanhSach.Size = new Size(112, 34);
			btnLayDanhSach.TabIndex = 1;
			btnLayDanhSach.Text = "Hiện DS";
			btnLayDanhSach.UseVisualStyleBackColor = true;
			btnLayDanhSach.Click += btnLayDanhSach_Click;
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(dataGridView);
			groupBox2.Dock = DockStyle.Fill;
			groupBox2.Location = new Point(10, 186);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(978, 498);
			groupBox2.TabIndex = 2;
			groupBox2.TabStop = false;
			groupBox2.Text = "Danh sách Nợ xấu";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AllowUserToDeleteRows = false;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, KhachHang, SDT, NgayDenHan, SoTienNo, SoNgayTre });
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(3, 27);
			dataGridView.Name = "dataGridView";
			dataGridView.ReadOnly = true;
			dataGridView.RowHeadersWidth = 62;
			dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView.Size = new Size(972, 468);
			dataGridView.TabIndex = 0;
			// 
			// ID
			// 
			ID.DataPropertyName = "ID";
			ID.HeaderText = "ID";
			ID.MinimumWidth = 8;
			ID.Name = "ID";
			ID.ReadOnly = true;
			// 
			// KhachHang
			// 
			KhachHang.DataPropertyName = "KhachHang";
			KhachHang.HeaderText = "Khách hàng";
			KhachHang.MinimumWidth = 8;
			KhachHang.Name = "KhachHang";
			KhachHang.ReadOnly = true;
			// 
			// SDT
			// 
			SDT.DataPropertyName = "SDT";
			SDT.HeaderText = "SĐT";
			SDT.MinimumWidth = 8;
			SDT.Name = "SDT";
			SDT.ReadOnly = true;
			// 
			// NgayDenHan
			// 
			NgayDenHan.DataPropertyName = "NgayDenHan";
			NgayDenHan.HeaderText = "Ngày đến hẹn";
			NgayDenHan.MinimumWidth = 8;
			NgayDenHan.Name = "NgayDenHan";
			NgayDenHan.ReadOnly = true;
			// 
			// SoTienNo
			// 
			SoTienNo.DataPropertyName = "SoTienNo";
			dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridViewCellStyle1.Format = "N0";
			dataGridViewCellStyle1.NullValue = null;
			SoTienNo.DefaultCellStyle = dataGridViewCellStyle1;
			SoTienNo.HeaderText = "Số tiền nợ";
			SoTienNo.MinimumWidth = 8;
			SoTienNo.Name = "SoTienNo";
			SoTienNo.ReadOnly = true;
			// 
			// SoNgayTre
			// 
			SoNgayTre.DataPropertyName = "SoNgayTre";
			dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
			SoNgayTre.DefaultCellStyle = dataGridViewCellStyle2;
			SoNgayTre.HeaderText = "Số ngày trễ";
			SoNgayTre.MinimumWidth = 8;
			SoNgayTre.Name = "SoNgayTre";
			SoNgayTre.ReadOnly = true;
			// 
			// frmDanhSachNoXau
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(998, 694);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "frmDanhSachNoXau";
			Padding = new Padding(10);
			Text = "Danh Sách Nợ Xấu";
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Label label1;
		private GroupBox groupBox1;
		private Button btnXuat;
		private Button btnLayDanhSach;
		private GroupBox groupBox2;
		private DataGridView dataGridView;
		private Button btnThoat;
		private DataGridViewTextBoxColumn ID;
		private DataGridViewTextBoxColumn KhachHang;
		private DataGridViewTextBoxColumn SDT;
		private DataGridViewTextBoxColumn NgayDenHan;
		private DataGridViewTextBoxColumn SoTienNo;
		private DataGridViewTextBoxColumn SoNgayTre;
	}
}