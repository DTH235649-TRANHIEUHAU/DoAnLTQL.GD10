namespace DoAn.LTQL.Forms
{
	partial class frmDangNhap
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
			panel1 = new Panel();
			panel2 = new Panel();
			pictureBox1 = new PictureBox();
			label1 = new Label();
			lblEmail = new Label();
			txtEmail = new TextBox();
			txtPassword = new TextBox();
			lblPassword = new Label();
			btnDangNhap = new Button();
			btnThoat = new Button();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			SuspendLayout();
			// 
			// panel1
			// 
			panel1.BackColor = Color.FromArgb(5, 8, 100);
			panel1.Dock = DockStyle.Top;
			panel1.Location = new Point(0, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(624, 43);
			panel1.TabIndex = 0;
			// 
			// panel2
			// 
			panel2.BackColor = Color.FromArgb(5, 8, 100);
			panel2.Dock = DockStyle.Bottom;
			panel2.Location = new Point(0, 239);
			panel2.Name = "panel2";
			panel2.Size = new Size(624, 44);
			panel2.TabIndex = 1;
			// 
			// pictureBox1
			// 
			pictureBox1.Image = Properties.Resources.login;
			pictureBox1.Location = new Point(12, 49);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(199, 184);
			pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
			pictureBox1.TabIndex = 2;
			pictureBox1.TabStop = false;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.ForeColor = Color.White;
			label1.Location = new Point(245, 58);
			label1.Name = "label1";
			label1.Size = new Size(367, 26);
			label1.TabIndex = 3;
			label1.Text = "QUẢN LÝ BÁN HÀNG TRẢ GÓP";
			// 
			// lblEmail
			// 
			lblEmail.AutoSize = true;
			lblEmail.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblEmail.ForeColor = Color.White;
			lblEmail.Location = new Point(245, 119);
			lblEmail.Name = "lblEmail";
			lblEmail.Size = new Size(80, 20);
			lblEmail.TabIndex = 4;
			lblEmail.Text = "Email(*):";
			// 
			// txtEmail
			// 
			txtEmail.Location = new Point(329, 112);
			txtEmail.Name = "txtEmail";
			txtEmail.Size = new Size(283, 31);
			txtEmail.TabIndex = 5;
			// 
			// txtPassword
			// 
			txtPassword.Location = new Point(329, 159);
			txtPassword.Name = "txtPassword";
			txtPassword.PasswordChar = '*';
			txtPassword.Size = new Size(283, 31);
			txtPassword.TabIndex = 7;
			// 
			// lblPassword
			// 
			lblPassword.AutoSize = true;
			lblPassword.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblPassword.ForeColor = Color.White;
			lblPassword.Location = new Point(217, 166);
			lblPassword.Name = "lblPassword";
			lblPassword.Size = new Size(108, 20);
			lblPassword.TabIndex = 6;
			lblPassword.Text = "Password(*):";
			// 
			// btnDangNhap
			// 
			btnDangNhap.BackColor = Color.FromArgb(0, 192, 0);
			btnDangNhap.FlatStyle = FlatStyle.Popup;
			btnDangNhap.ForeColor = SystemColors.ControlText;
			btnDangNhap.Location = new Point(329, 196);
			btnDangNhap.Name = "btnDangNhap";
			btnDangNhap.Size = new Size(108, 34);
			btnDangNhap.TabIndex = 8;
			btnDangNhap.Text = "Đăng nhập";
			btnDangNhap.UseVisualStyleBackColor = false;
			btnDangNhap.Click += btnDangNhap_Click;
			// 
			// btnThoat
			// 
			btnThoat.BackColor = Color.Red;
			btnThoat.FlatStyle = FlatStyle.Flat;
			btnThoat.Location = new Point(500, 196);
			btnThoat.Name = "btnThoat";
			btnThoat.Size = new Size(112, 34);
			btnThoat.TabIndex = 9;
			btnThoat.Text = "Thoát";
			btnThoat.UseVisualStyleBackColor = false;
			btnThoat.Click += btnThoat_Click;
			// 
			// frmDangNhap
			// 
			AcceptButton = btnDangNhap;
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(3, 37, 39);
			ClientSize = new Size(624, 283);
			Controls.Add(btnThoat);
			Controls.Add(btnDangNhap);
			Controls.Add(txtPassword);
			Controls.Add(lblPassword);
			Controls.Add(txtEmail);
			Controls.Add(lblEmail);
			Controls.Add(label1);
			Controls.Add(pictureBox1);
			Controls.Add(panel2);
			Controls.Add(panel1);
			Name = "frmDangNhap";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Đăng Nhập";
			Load += frmDangNhap_Load;
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Panel panel1;
		private Panel panel2;
		private PictureBox pictureBox1;
		private Label label1;
		private Label lblEmail;
		private TextBox txtEmail;
		private TextBox txtPassword;
		private Label lblPassword;
		private Button btnDangNhap;
		private Button btnThoat;
	}
}