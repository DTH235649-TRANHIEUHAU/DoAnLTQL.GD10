using DoAn.LTQL.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn.LTQL.Forms
{
	public partial class frmSanPham : Form
	{

		string imagesFolder = Path.Combine(Application.StartupPath, "Images");
		QLBHDbContext context = new QLBHDbContext();
		bool xuLyThem = false;
		int id;

		public void NapDuLieuVaoBang()
		{
			var ds = context.SanPham
				.Select(r => new
				{
					ID = r.ID,
					TenSanPham = r.TenSanPham, 
					DonGia = r.DonGia,         
					SoLuong = r.SoLuong,       
					TenHang = r.HangSanXuat.TenHangSanXuat, 
					TenLoai = r.LoaiSanPham.TenLoai         
				}).ToList();

			if (dataGridView != null)
			{
				dataGridView.AutoGenerateColumns = false;
				dataGridView.DataSource = null;
				dataGridView.DataSource = ds;
			}
		}

		private void BatTatChucNang(bool giaTri)
		{
			btnLuu.Enabled = giaTri;
			btnHuyBo.Enabled = giaTri;

			cboLoaiSanPham.Enabled = giaTri;
			cboHangSanXuat.Enabled = giaTri;
			txtTenSanPham.Enabled = giaTri;
			numSoLuong.Enabled = giaTri;
			numDonGia.Enabled = giaTri;
			txtMoTa.Enabled = giaTri;

			btnThem.Enabled = !giaTri;
			btnSua.Enabled = !giaTri;
			btnXoa.Enabled = !giaTri;
		}

		public frmSanPham()
		{
			InitializeComponent();
			typeof(DataGridView).InvokeMember("DoubleBuffered",
			System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
			null, dataGridView, new object[] { true });
		}

		public void LayLoaiSanPhamVaoComboBox()
		{
			var list = context.LoaiSanPham.ToList();
			if (list.Count > 0)
			{
				cboLoaiSanPham.DataSource = list;
				cboLoaiSanPham.ValueMember = "ID";
				cboLoaiSanPham.DisplayMember = "TenLoai";
			}
		}

		public void LayHangSanXuatVaoComboBox()
		{
			var list = context.HangSanXuat.ToList();
			if (list.Count > 0)
			{
				cboHangSanXuat.DataSource = list;
				cboHangSanXuat.ValueMember = "ID";
				cboHangSanXuat.DisplayMember = "TenHangSanXuat";
			}
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
			{
				MessageBox.Show("Vui lòng nhập tên Sản Phẩm", "Lỗi");
				return;
			}

			try
			{
				if (xuLyThem)
				{
					SanPham sp = new SanPham();
					sp.TenSanPham = txtTenSanPham.Text;
					sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
					sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
					sp.SoLuong = (int)numSoLuong.Value;
					sp.DonGia = (int)numDonGia.Value;
					sp.MoTa = txtMoTa.Text;

					context.SanPham.Add(sp);
				}
				else
				{
					SanPham sp = context.SanPham.Find(id);
					if (sp != null)
					{
						sp.TenSanPham = txtTenSanPham.Text;
						sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
						sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;
						sp.SoLuong = (int)numSoLuong.Value;
						sp.DonGia = (int)numDonGia.Value;
						sp.MoTa = txtMoTa.Text;
					}
				}

				context.SaveChanges();
				MessageBox.Show("Đã nhập kho thành công!", "Thông báo");
				NapDuLieuVaoBang();

				BatTatChucNang(false);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi lưu rồi Hậu ơi: " + ex.Message);
			}
		}

		private void frmSanPham_Load(object sender, EventArgs e)
		{
			try
			{
				BatTatChucNang(false);

				LayLoaiSanPhamVaoComboBox();
				LayHangSanXuatVaoComboBox();

				NapDuLieuVaoBang();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi mở Form: " + ex.Message);
			}
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			if (dataGridView.CurrentRow != null)
			{
				xuLyThem = false;
				BatTatChucNang(true);

				id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
				txtTenSanPham.Focus();
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (dataGridView.CurrentRow != null)
			{
				string tenSP = txtTenSanPham.Text;
				if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm [" + tenSP + "] không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value.ToString());
					var sp = context.SanPham.Find(id);
					if (sp != null)
					{
						context.SanPham.Remove(sp);
						context.SaveChanges();
						frmSanPham_Load(sender, e);
					}
				}
			}
		}

		private void btnHuyBo_Click(object sender, EventArgs e)
		{
			frmSanPham_Load(sender, e);
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
			{
				try
				{
					string path = Path.Combine(imagesFolder, e.Value.ToString());

					if (File.Exists(path))
					{
						Image img = Image.FromFile(path);

						e.Value = new Bitmap(img, 32, 32);
					}
				}
				catch
				{
				}
			}
		}

		private void btnThem_Click(object sender, EventArgs e)
		{
			xuLyThem = true; 
			BatTatChucNang(true);

			txtTenSanPham.Text = "";
			numSoLuong.Value = 0;
			numDonGia.Value = 0;
			txtMoTa.Text = "";

			txtTenSanPham.Focus(); 
		}

		private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			/*if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dataGridView.Rows[e.RowIndex];
				id = Convert.ToInt32(row.Cells["colID"].Value); 
				txtTenSanPham.Text = row.Cells["TenSanPham"].Value.ToString();
				numSoLuong.Value = Convert.ToDecimal(row.Cells["SoLuong"].Value);
				numDonGia.Value = Convert.ToDecimal(row.Cells["DonGia"].Value);

				cboHangSanXuat.Text = row.Cells["TenHang"].Value.ToString();
				cboLoaiSanPham.Text = row.Cells["TenLoai"].Value.ToString();
			}*/

			if (e.RowIndex >= 0)
			{
				// Lấy dòng vừa được click
				DataGridViewRow row = dataGridView.Rows[e.RowIndex];

				// Sửa tất cả các dòng đang dùng Cells["TenSanPham"] thành số 3
				txtTenSanPham.Text = row.Cells[3].Value.ToString();

				// Tương tự cho mấy ô kia để không bị lỗi dây chuyền
				numDonGia.Text = row.Cells[4].Value.ToString();
				numSoLuong.Text = row.Cells[5].Value.ToString();
			}
		}
	}
}
