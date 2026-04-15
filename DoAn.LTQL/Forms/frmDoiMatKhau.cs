using DoAn.LTQL.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn.LTQL.Forms
{
	public partial class frmDoiMatKhau : Form
	{
		public frmDoiMatKhau()
		{
			InitializeComponent();
		}

		private void frmDoiMatKhau_Load(object sender, EventArgs e)
		{

		}

		private void btnDoi_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtMatKhauCu.Text) ||
				string.IsNullOrWhiteSpace(txtMatKhauMoi.Text) ||
				string.IsNullOrWhiteSpace(txtXacNhanMatKhau.Text))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ các ô nha ní!", "Thông báo");
				return;
			}

			if (txtMatKhauMoi.Text != txtXacNhanMatKhau.Text)
			{
				MessageBox.Show("Mật khẩu mới và xác nhận hổng khớp rồi!", "Lỗi");
				return;
			}

			try
			{
				using (var db = new QLBHDbContext())
				{
					var nv = db.NhanVien.FirstOrDefault(x => x.ID == BienToanCuc.MaNhanVien);

					if (nv != null)
					{
						if (nv.MatKhau != txtMatKhauCu.Text)
						{
							MessageBox.Show("Mật khẩu cũ không chính xác!", "Sai mật khẩu");
							return;
						}
						nv.MatKhau = txtMatKhauMoi.Text;
						db.SaveChanges();

						MessageBox.Show("Đổi mật khẩu thành công!", "Thành công");
						this.Close(); 
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Đã xảy ra lỗi : " + ex.Message);
			}
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}

	}
}
