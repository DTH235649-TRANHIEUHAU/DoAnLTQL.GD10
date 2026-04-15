namespace DoAn.LTQL.Forms
{
	partial class frmLoaiSanPham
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
			TenLoai = new DataGridViewTextBoxColumn();
			groupBox1 = new GroupBox();
			btnThoat = new Button();
			btnHuyBo = new Button();
			btnLuu = new Button();
			btnXoa = new Button();
			btnSua = new Button();
			btnThem = new Button();
			label1 = new Label();
			txtTenLoai = new TextBox();
			groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(dataGridView);
			groupBox2.Dock = DockStyle.Fill;
			groupBox2.Location = new Point(0, 225);
			groupBox2.Margin = new Padding(4);
			groupBox2.Name = "groupBox2";
			groupBox2.Padding = new Padding(4);
			groupBox2.Size = new Size(1210, 700);
			groupBox2.TabIndex = 3;
			groupBox2.TabStop = false;
			groupBox2.Text = "Danh sách loại sản phẩm";
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AllowUserToDeleteRows = false;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, TenLoai });
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(4, 28);
			dataGridView.Margin = new Padding(4, 5, 4, 5);
			dataGridView.MultiSelect = false;
			dataGridView.Name = "dataGridView";
			dataGridView.RowHeadersWidth = 51;
			dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView.Size = new Size(1202, 668);
			dataGridView.TabIndex = 0;
			// 
			// ID
			// 
			ID.DataPropertyName = "ID";
			ID.HeaderText = "ID";
			ID.MinimumWidth = 8;
			ID.Name = "ID";
			// 
			// TenLoai
			// 
			TenLoai.DataPropertyName = "TenLoai";
			TenLoai.HeaderText = "Tên Loại";
			TenLoai.MinimumWidth = 8;
			TenLoai.Name = "TenLoai";
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btnThoat);
			groupBox1.Controls.Add(btnHuyBo);
			groupBox1.Controls.Add(btnLuu);
			groupBox1.Controls.Add(btnXoa);
			groupBox1.Controls.Add(btnSua);
			groupBox1.Controls.Add(btnThem);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(txtTenLoai);
			groupBox1.Dock = DockStyle.Top;
			groupBox1.Location = new Point(0, 0);
			groupBox1.Margin = new Padding(4);
			groupBox1.Name = "groupBox1";
			groupBox1.Padding = new Padding(4);
			groupBox1.Size = new Size(1210, 225);
			groupBox1.TabIndex = 2;
			groupBox1.TabStop = false;
			groupBox1.Text = "Thông tin loại sản phẩm";
			// 
			// btnThoat
			// 
			btnThoat.Anchor = AnchorStyles.None;
			btnThoat.Location = new Point(1031, 134);
			btnThoat.Margin = new Padding(4);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(118, 36);
			btnThoat.TabIndex = 7;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// btnHuyBo
			// 
			btnHuyBo.Anchor = AnchorStyles.None;
			btnHuyBo.Location = new Point(846, 134);
			btnHuyBo.Margin = new Padding(4);
			btnHuyBo.Name = "btnHuyBo";
			btnHuyBo.Size = new Size(118, 36);
			btnHuyBo.TabIndex = 6;
			btnHuyBo.Text = "Hủy bỏ";
			btnHuyBo.UseVisualStyleBackColor = true;
			btnHuyBo.Click += btnHuyBo_Click;
			// 
			// btnLuu
			// 
			btnLuu.Anchor = AnchorStyles.None;
			btnLuu.ForeColor = Color.Blue;
			btnLuu.Location = new Point(645, 134);
			btnLuu.Margin = new Padding(4);
			btnLuu.Name = "btnLuu";
			btnLuu.Size = new Size(118, 36);
			btnLuu.TabIndex = 5;
			btnLuu.Text = "Lưu";
			btnLuu.UseVisualStyleBackColor = true;
			btnLuu.Click += btnLuu_Click;
			// 
			// btnXoa
			// 
			btnXoa.Anchor = AnchorStyles.None;
			btnXoa.ForeColor = Color.Red;
			btnXoa.Location = new Point(463, 134);
			btnXoa.Margin = new Padding(4);
			btnXoa.Name = "btnXoa";
			btnXoa.Size = new Size(118, 36);
			btnXoa.TabIndex = 4;
			btnXoa.Text = "Xóa";
			btnXoa.UseVisualStyleBackColor = true;
			btnXoa.Click += btnXoa_Click;
			// 
			// btnSua
			// 
			btnSua.Anchor = AnchorStyles.None;
			btnSua.Location = new Point(282, 134);
			btnSua.Margin = new Padding(4);
			btnSua.Name = "btnSua";
			btnSua.Size = new Size(118, 36);
			btnSua.TabIndex = 3;
			btnSua.Text = "Sửa";
			btnSua.UseVisualStyleBackColor = true;
			btnSua.Click += btnSua_Click;
			// 
			// btnThem
			// 
			btnThem.Anchor = AnchorStyles.None;
			btnThem.Location = new Point(79, 134);
			btnThem.Margin = new Padding(4);
			btnThem.Name = "btnThem";
			btnThem.Size = new Size(118, 36);
			btnThem.TabIndex = 2;
			btnThem.Text = "Thêm";
			btnThem.UseVisualStyleBackColor = true;
			btnThem.Click += btnThem_Click;
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.None;
			label1.AutoSize = true;
			label1.Location = new Point(79, 72);
			label1.Margin = new Padding(4, 0, 4, 0);
			label1.Name = "label1";
			label1.Size = new Size(177, 25);
			label1.TabIndex = 1;
			label1.Text = "Tên loại sản phẩm (*)";
			// 
			// txtTenLoai
			// 
			txtTenLoai.Anchor = AnchorStyles.None;
			txtTenLoai.Location = new Point(282, 66);
			txtTenLoai.Margin = new Padding(4);
			txtTenLoai.Name = "txtTenLoai";
			txtTenLoai.Size = new Size(858, 31);
			txtTenLoai.TabIndex = 0;
			// 
			// frmLoaiSanPham
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1210, 925);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "frmLoaiSanPham";
			Text = "Loại Sản Phẩm";
			Load += frmLoaiSanPham_Load;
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
		private Button btnHuyBo;
		private Button btnLuu;
		private Button btnXoa;
		private Button btnSua;
		private Button btnThem;
		private Label label1;
		private TextBox txtTenLoai;
		private DataGridViewTextBoxColumn ID;
		private DataGridViewTextBoxColumn TenLoai;
	}
}