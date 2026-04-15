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
	public partial class frmLoaiSanPham : Form
	{

		QLBHDbContext context = new QLBHDbContext();
		bool xuLyThem = false;
		int idLoai;

		public frmLoaiSanPham()
		{
			InitializeComponent();
		}

		private void LoadDuLieu()
		{
			dataGridView.AutoGenerateColumns = false;

			var ds = context.LoaiSanPham.ToList();
			dataGridView.DataSource = ds;
		}

		private void BatTatChucNang(bool giaTri)
		{
			btnLuu.Enabled = btnHuyBo.Enabled = giaTri;
			txtTenLoai.Enabled = giaTri; 
			btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = !giaTri;
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
			{
				MessageBox.Show("Ní chưa nhập tên loại kìa!", "Nhắc nhở");
				return;
			}

			if (xuLyThem)
			{
				LoaiSanPham loai = new LoaiSanPham();
				loai.TenLoai = txtTenLoai.Text;
				context.LoaiSanPham.Add(loai);
			}
			else
			{
				var loai = context.LoaiSanPham.Find(ID);
				if (loai != null) loai.TenLoai = txtTenLoai.Text;
			}
			context.SaveChanges();
			frmLoaiSanPham_Load(sender, e);
		}

		private void frmLoaiSanPham_Load(object sender, EventArgs e)
		{
			BatTatChucNang(false);
			LoadDuLieu();
		}

		private void btnHuyBo_Click(object sender, EventArgs e)
		{
			frmLoaiSanPham_Load(sender, e);
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (dataGridView.CurrentRow != null)
			{
				string ten = dataGridView.CurrentRow.Cells["TenLoai"].Value.ToString();
				if (MessageBox.Show($"Bạn có muốn xóa loại [{ten}] này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					idLoai = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
					var loai = context.LoaiSanPham.Find(idLoai);
					if (loai != null)
					{
						context.LoaiSanPham.Remove(loai);
						context.SaveChanges();
						LoadDuLieu();
					}
				}
			}
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			if (this.Parent != null) this.Parent.Controls.Clear();
			else this.Close();
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			if (dataGridView.CurrentRow != null)
			{
				xuLyThem = false;
				BatTatChucNang(true);

				idLoai = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
				txtTenLoai.Text = dataGridView.CurrentRow.Cells["TenLoai"].Value.ToString();
				txtTenLoai.Focus();
			}
		}

		private void btnThem_Click(object sender, EventArgs e)
		{
			xuLyThem = true;
			BatTatChucNang(true);
			txtTenLoai.Clear();
			txtTenLoai.Focus();
		}
	}
}
