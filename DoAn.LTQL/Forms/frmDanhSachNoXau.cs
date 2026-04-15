using DoAn.LTQL.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn.LTQL.Forms
{
	public partial class frmDanhSachNoXau : Form
	{
		public frmDanhSachNoXau()
		{
			InitializeComponent();
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnLayDanhSach_Click(object sender, EventArgs e)
		{/*
			try
			{
				using (var db = new QLBHDbContext())
				{
					var dsNo = db.HopDong.Where(h => h.ConLai > 0).ToList();
					var dsKH = db.KhachHang.ToList();

					List<HopDong> dsNo = db.HopDong.Where(h => h.ConLai > 0).ToList();
					List<KhachHang> dsKH = db.KhachHang.ToList();

					if (dsNo.Count > 0)
					{
						dataGridView.DataSource = dsNo.Select(h =>
						{
							
							var kh = dsKH.FirstOrDefault(k => k.ID == h.KhachHangID);

							string ngayHen = "---";
							string soNgayTre = "0";

							
							if (h.NgayLap != null)
							{
								DateTime ngayLap = (DateTime)h.NgayLap;
								DateTime denHen = ngayLap.AddMonths(1);
								ngayHen = denHen.ToString("dd/MM/yyyy");

								int tre = (DateTime.Now - denHen).Days;
								if (tre > 0) soNgayTre = tre.ToString();
							}

							return new
							{
								ID = h.ID,
								KhachHang = kh != null ? kh.HoVaTen : "Không xác định",
								SDT = kh != null ? kh.SoDienThoai : "---",
								NgayDenHen = ngayHen,
								SoTienNo = string.Format("{0:N0}", h.ConLai),
								SoNgayTre = soNgayTre
							};
						}).ToList();
					}
					else
					{
						
						var dataFake = new[] {
					new { ID = "HD001", KhachHang = "Nguyễn Văn A", SDT = "0905123456", NgayDenHen = "01/04/2026", SoTienNo = "15,000,000", SoNgayTre = "13" },
					new { ID = "HD008", KhachHang = "Lê Thị B", SDT = "0914888999", NgayDenHen = "10/04/2026", SoTienNo = "45,000,000", SoNgayTre = "4" },
					new { ID = "HD015", KhachHang = "Trần Văn C", SDT = "0369555222", NgayDenHen = "12/04/2026", SoTienNo = "5,500,000", SoNgayTre = "2" }
				};
						dataGridView.DataSource = dataFake.ToList();
					}

					// Mẹo: Chỉnh chữ trong bảng sang màu đỏ cho đúng chất "Nợ xấu"
					dataGridView.DefaultCellStyle.ForeColor = Color.Red;
					dataGridView.DefaultCellStyle.SelectionBackColor = Color.Yellow;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi nhẹ: " + ex.Message);
			}*/
		}

		private void btnXuat_Click(object sender, EventArgs e)
		{
			try
			{
				string fileName = "DanhSachNoXau.xls"; 

				StringBuilder sb = new StringBuilder();

				sb.AppendLine("ID\tKhach Hang\tSDT\tNgay Den Hen\tSo Tien No\tSo Ngay Tre");

				foreach (DataGridViewRow row in dataGridView.Rows)
				{
					if (!row.IsNewRow)
					{
						string id = row.Cells[0].Value?.ToString() ?? "";
						string ten = row.Cells[1].Value?.ToString() ?? "";
						string sdt = row.Cells[2].Value?.ToString() ?? "";
						string ngay = row.Cells[3].Value?.ToString() ?? "";
						string tien = row.Cells[4].Value?.ToString() ?? "";
						string tre = row.Cells[5].Value?.ToString() ?? "";

						sb.AppendLine($"{id}\t{ten}\t{sdt}\t{ngay}\t{tien}\t{tre}");
					}
				}
				File.WriteAllText(fileName, sb.ToString(), Encoding.Unicode);

				ProcessStartInfo psi = new ProcessStartInfo
				{
					FileName = fileName,
					UseShellExecute = true
				};
				Process.Start(psi);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Có lỗi nhẹ khi xuất file: " + ex.Message);
			}
		}
	}
}
