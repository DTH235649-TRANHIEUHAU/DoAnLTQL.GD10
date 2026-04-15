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
	public partial class frmHoaDon : Form
	{

		QLBHDbContext context = new QLBHDbContext();

		public frmHoaDon()
		{
			InitializeComponent();
		}

		private void btnLapHoaDon_Click(object sender, EventArgs e)
		{
			frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet();
			frm.id = 0;
			frm.ShowDialog();
			frmHoaDon_Load(sender, e);
		}

		private void frmHoaDon_Load(object sender, EventArgs e)
		{
			try
			{
				using (var db = new QLBHDbContext())
				{
					var ds = (from hd in db.HoaDon
							  join kh in db.KhachHang on hd.KhachHangID equals kh.ID
							  select new
							  {
								  ID = hd.ID,
								  KhachHang = kh.HoVaTen,
								  NgayLap = hd.NgayLap,
								  SoTien = hd.TongTien, 
								  NoiDung = hd.GhiChu    
							  }).ToList();

					dataGridView.AutoGenerateColumns = false;
					dataGridView.DataSource = ds;
					
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Vẫn còn lỗi: " + ex.Message);
			}
		}

		private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (dataGridView.Columns[e.ColumnIndex].Name == "ChiTiet" && e.RowIndex >= 0)
			{
				int hdID = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value.ToString());

				frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet();
				frm.id = hdID;

				if (frm.ShowDialog() == DialogResult.OK)
				{
					frmHoaDon_Load(sender, e);
				}
			}
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (dataGridView.CurrentRow != null)
			{
				int hdID = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
				if (MessageBox.Show("Ní chắc chắn muốn xóa hóa đơn này không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					var chiTiets = context.HoaDon_ChiTiet.Where(ct => ct.HoaDonID == hdID);
					context.HoaDon_ChiTiet.RemoveRange(chiTiets);

					var hd = context.HoaDon.Find(hdID);
					context.HoaDon.Remove(hd);

					context.SaveChanges();
					frmHoaDon_Load(sender, e);
				}
			}
		}

		private void btnXuat_Click(object sender, EventArgs e)
		{
			if (dataGridView.Rows.Count == 0) return;

			Microsoft.Office.Interop.Excel.Application exApp = new Microsoft.Office.Interop.Excel.Application();
			exApp.Workbooks.Add();
			Microsoft.Office.Interop.Excel.Worksheet exSheet = (Microsoft.Office.Interop.Excel.Worksheet)exApp.ActiveSheet;

			for (int i = 0; i < dataGridView.Columns.Count; i++)
				exSheet.Cells[1, i + 1] = dataGridView.Columns[i].HeaderText;

			for (int i = 0; i < dataGridView.Rows.Count; i++)
				for (int j = 0; j < dataGridView.Columns.Count; j++)
					exSheet.Cells[i + 2, j + 1] = dataGridView.Rows[i].Cells[j].Value?.ToString();

			exApp.Visible = true;
		}
	}
}
