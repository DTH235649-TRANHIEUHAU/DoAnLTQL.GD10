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
	public partial class frmKhachHang : Form
	{

		QLBHDbContext context = new QLBHDbContext();
		bool xuLyThem = false;
		int id;

		private void BatTatChucNang(bool giaTri)
		{
			btnLuu.Enabled = btnHuyBo.Enabled = txtHoVaTen.Enabled = txtDienThoai.Enabled = txtDiaChi.Enabled = giaTri;
			txtCCCD.Enabled = radNam.Enabled = radNu.Enabled = giaTri;
			btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = btnTimKiem.Enabled = !giaTri;
		}

		public frmKhachHang()
		{
			InitializeComponent();
		}

		private void frmKhachHang_Load(object sender, EventArgs e)
		{
			try
			{
				BatTatChucNang(false);
				var ds = context.KhachHang.ToList();
				BindingSource bin = new BindingSource();
				bin.DataSource = ds;

				dataGridView.DataSource = bin;

				txtHoVaTen.DataBindings.Clear();
				txtHoVaTen.DataBindings.Add("Text", bin, "HoVaTen", true, DataSourceUpdateMode.Never);

				txtDienThoai.DataBindings.Clear();
				txtDienThoai.DataBindings.Add("Text", bin, "DienThoai", true, DataSourceUpdateMode.Never);

				txtDiaChi.DataBindings.Clear();
				txtDiaChi.DataBindings.Add("Text", bin, "DiaChi", true, DataSourceUpdateMode.Never);

				txtCCCD.DataBindings.Clear();
				txtCCCD.DataBindings.Add("Text", bin, "CCCD", true, DataSourceUpdateMode.Never);

				bin.PositionChanged += (s, ev) => {
					if (bin.Current is KhachHang kh)
					{
						id = kh.ID; 
						if (kh.GioiTinh == "Nam") radNam.Checked = true;
						else radNu.Checked = true;
					}
				};
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi load dữ liệu rồi Hậu ơi: " + ex.Message);
			}
		}

		private void btnThem_Click(object sender, EventArgs e)
		{
			xuLyThem = true;
			BatTatChucNang(true);
			txtHoVaTen.Clear();
			txtDienThoai.Clear();
			txtDiaChi.Clear();
			txtHoVaTen.Focus();
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtHoVaTen.Text) || string.IsNullOrWhiteSpace(txtCCCD.Text))
			{
				MessageBox.Show("Vui lòng nhập Họ tên và CCCD!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (xuLyThem)
			{
				KhachHang kh = new KhachHang();
				kh.HoVaTen = txtHoVaTen.Text;
				kh.CCCD = txtCCCD.Text;
				kh.DienThoai = txtDienThoai.Text;
				kh.DiaChi = txtDiaChi.Text;
				kh.GioiTinh = radNam.Checked ? "Nam" : "Nữ";

				context.KhachHang.Add(kh);
			}
			else
			{

				KhachHang kh = context.KhachHang.Find(id);
				if (kh != null)
				{
					kh.HoVaTen = txtHoVaTen.Text;
					kh.CCCD = txtCCCD.Text;
					kh.DienThoai = txtDienThoai.Text;
					kh.DiaChi = txtDiaChi.Text;
					kh.GioiTinh = radNam.Checked ? "Nam" : "Nữ";
					context.KhachHang.Update(kh);
				}
			}

			context.SaveChanges();
			MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
			frmKhachHang_Load(sender, e);
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Xác nhận xóa khách hàng " + txtHoVaTen.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value.ToString());
				KhachHang kh = context.KhachHang.Find(id);
				if (kh != null)
				{
					context.KhachHang.Remove(kh);
					context.SaveChanges();
					frmKhachHang_Load(sender, e);
				}
			}
		}

		private void btnHuyBo_Click(object sender, EventArgs e)
		{
			frmKhachHang_Load(sender, e);
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Parent.Controls.Clear();
		}


		private void btnSua_Click(object sender, EventArgs e)
		{
			if (id > 0)
			{
				xuLyThem = false;
				BatTatChucNang(true);
				txtHoVaTen.Focus();
			}
			else
			{
				MessageBox.Show("Vui lòng chọn khách hàng cần sửa trong danh sách!", "Thông báo");
			}
		}

		private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				id = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["colID"].Value);
				xuLyThem = false;
			}
		}

	}
}
