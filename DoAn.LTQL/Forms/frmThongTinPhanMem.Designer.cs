namespace DoAn.LTQL.Forms
{
	partial class frmThongTinPhanMem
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThongTinPhanMem));
			panel1 = new Panel();
			pictureBox1 = new PictureBox();
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			btnDong = new Button();
			panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			SuspendLayout();
			// 
			// panel1
			// 
			panel1.BackColor = SystemColors.Control;
			panel1.Controls.Add(pictureBox1);
			panel1.Dock = DockStyle.Top;
			panel1.Location = new Point(0, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(763, 270);
			panel1.TabIndex = 0;
			// 
			// pictureBox1
			// 
			pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
			pictureBox1.Location = new Point(235, 3);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(320, 264);
			pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
			pictureBox1.TabIndex = 0;
			pictureBox1.TabStop = false;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label1.Location = new Point(146, 302);
			label1.Name = "label1";
			label1.Size = new Size(501, 32);
			label1.TabIndex = 1;
			label1.Text = "Tên Phần mềm : Quản lý bán hàng Trả Góp";
			label1.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label2.Location = new Point(169, 377);
			label2.Name = "label2";
			label2.Size = new Size(454, 32);
			label2.TabIndex = 2;
			label2.Text = "Tên sinh viên thực hiện: Trần Hiếu Hậu";
			label2.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label3.Location = new Point(283, 434);
			label3.Name = "label3";
			label3.Size = new Size(226, 32);
			label3.TabIndex = 3;
			label3.Text = "MSSV: DTH235649";
			label3.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			label4.Location = new Point(137, 496);
			label4.Name = "label4";
			label4.Size = new Size(518, 32);
			label4.TabIndex = 4;
			label4.Text = "Giáo viên hướng dẫn: Huỳnh Lý Thanh Nhàn";
			label4.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// btnDong
			// 
			btnDong.Location = new Point(334, 563);
			btnDong.Name = "btnDong";
			btnDong.Size = new Size(112, 34);
			btnDong.TabIndex = 5;
			btnDong.Text = "Đóng";
			btnDong.UseVisualStyleBackColor = true;
			btnDong.Click += btnDong_Click;
			// 
			// frmThongTinPhanMem
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(763, 627);
			Controls.Add(btnDong);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(panel1);
			Name = "frmThongTinPhanMem";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Thông tin phần mềm";
			panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Panel panel1;
		private PictureBox pictureBox1;
		private Label label1;
		private Label label2;
		private Label label3;
		private Label label4;
		private Button btnDong;
	}
}