using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace DoAn.LTQL.Forms
{
	public partial class frmDangNhap : Form
	{
		public frmDangNhap()
		{
			InitializeComponent();
		}

		private void btnDangNhap_Click(object sender, EventArgs e)
		{
			string strConn = ConfigurationManager.ConnectionStrings["QLBHConnection"].ConnectionString;

			try
			{
				using (SqlConnection conn = new SqlConnection(strConn))
				{
					conn.Open();
					string sql = "SELECT * FROM NhanVien WHERE TenDangNhap = @user AND MatKhau = @pass";

					SqlCommand cmd = new SqlCommand(sql, conn);
					cmd.Parameters.AddWithValue("@user", txtEmail.Text);
					cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

					SqlDataAdapter da = new SqlDataAdapter(cmd);
					DataTable dt = new DataTable();
					da.Fill(dt);

					if (dt.Rows.Count > 0)
					{
						string hoTen = dt.Rows[0]["HoVaTen"].ToString();
						bool quyen = Convert.ToBoolean(dt.Rows[0]["QuyenHan"]);

						MessageBox.Show("Chào " + hoTen + "! Đăng nhập thành công rồi nhe.", "Thông báo");

						frmMain fMain = new frmMain();
						fMain.TenNhanVienDN = hoTen;
						fMain.QuyenHan = quyen;      

						this.Hide(); 
						fMain.ShowDialog(); 
						this.Close(); 
					}
					else
					{
						MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi kết nối rồi: " + ex.Message);
			}
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Bạn có muốn thoát", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result == DialogResult.Yes)
			{
				Application.Exit();
			}
		}

		private void frmDangNhap_Load(object sender, EventArgs e)
		{

		}
	}
}
