namespace DoAn.LTQL.Forms
{
	partial class frmDoiMatKhau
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDoiMatKhau));
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			txtMatKhauCu = new TextBox();
			txtMatKhauMoi = new TextBox();
			txtXacNhanMatKhau = new TextBox();
			btnDoi = new Button();
			btnThoat = new Button();
			pictureBox1 = new PictureBox();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.BackColor = Color.Transparent;
			label1.Location = new Point(87, 161);
			label1.Name = "label1";
			label1.Size = new Size(136, 25);
			label1.TabIndex = 0;
			label1.Text = "Mật khẩu cũ (*):";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.BackColor = Color.Transparent;
			label2.Location = new Point(74, 226);
			label2.Name = "label2";
			label2.Size = new Size(149, 25);
			label2.TabIndex = 1;
			label2.Text = "Mật khẩu mới (*):";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.BackColor = Color.Transparent;
			label3.Location = new Point(33, 306);
			label3.Name = "label3";
			label3.Size = new Size(190, 25);
			label3.TabIndex = 2;
			label3.Text = "Xác nhận mật khẩu (*):";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.BackColor = Color.Transparent;
			label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label4.Location = new Point(266, 37);
			label4.Name = "label4";
			label4.Size = new Size(287, 48);
			label4.TabIndex = 3;
			label4.Text = "ĐỔI MẬT KHẨU";
			// 
			// txtMatKhauCu
			// 
			txtMatKhauCu.Location = new Point(229, 155);
			txtMatKhauCu.Name = "txtMatKhauCu";
			txtMatKhauCu.PasswordChar = '*';
			txtMatKhauCu.Size = new Size(405, 31);
			txtMatKhauCu.TabIndex = 4;
			// 
			// txtMatKhauMoi
			// 
			txtMatKhauMoi.Location = new Point(229, 226);
			txtMatKhauMoi.Name = "txtMatKhauMoi";
			txtMatKhauMoi.PasswordChar = '*';
			txtMatKhauMoi.Size = new Size(405, 31);
			txtMatKhauMoi.TabIndex = 5;
			// 
			// txtXacNhanMatKhau
			// 
			txtXacNhanMatKhau.Location = new Point(229, 300);
			txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
			txtXacNhanMatKhau.PasswordChar = '*';
			txtXacNhanMatKhau.Size = new Size(405, 31);
			txtXacNhanMatKhau.TabIndex = 6;
			// 
			// btnDoi
			// 
			btnDoi.Location = new Point(156, 377);
			btnDoi.Name = "btnDoi";
			btnDoi.Size = new Size(112, 34);
			btnDoi.TabIndex = 7;
			btnDoi.Text = "Đổi";
			btnDoi.UseVisualStyleBackColor = true;
			btnDoi.Click += btnDoi_Click;
			// 
			// btnThoat
			// 
			btnThoat.Location = new Point(559, 377);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 8;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = true;
			btnThoat.Click += btnThoat_Click;
			// 
			// pictureBox1
			// 
			pictureBox1.Dock = DockStyle.Fill;
			pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
			pictureBox1.Location = new Point(0, 0);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(800, 450);
			pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
			pictureBox1.TabIndex = 9;
			pictureBox1.TabStop = false;
			// 
			// frmDoiMatKhau
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnThoat);
			Controls.Add(btnDoi);
			Controls.Add(txtXacNhanMatKhau);
			Controls.Add(txtMatKhauMoi);
			Controls.Add(txtMatKhauCu);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(pictureBox1);
			Name = "frmDoiMatKhau";
			Text = "Đổi Mật Khẩu";
			Load += frmDoiMatKhau_Load;
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private Label label4;
		private TextBox txtMatKhauCu;
		private TextBox txtMatKhauMoi;
		private TextBox txtXacNhanMatKhau;
		private Button btnDoi;
		private Button btnThoat;
		private PictureBox pictureBox1;
	}
}