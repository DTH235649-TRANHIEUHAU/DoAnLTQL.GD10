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
	public partial class frmLapHopDong : Form
	{
		public frmLapHopDong()
		{
			InitializeComponent();
		}


		private void frmLapHopDong_Load(object sender, EventArgs e)
		{
			using (var db = new QLBHDbContext())
			{
				cboTenSanPham.DataSource = db.SanPham.ToList();
				cboTenSanPham.DisplayMember = "TenSanPham";
				cboTenSanPham.ValueMember = "ID";

				cboTenSanPham.SelectedIndex = -1;
				txtMaSanPham.Clear();
				numGiaBan.Value = 0;
				txtLaiSuat.Text = "1";
			}
		}

		private void TinhTongTien()
		{
			decimal gia = numGiaBan.Value;
			int sl = (int)numSoLuong.Value;

			decimal tong = gia * sl;

			txtTongTienSanPham.Text = tong.ToString("N0");
		}

		private void btnTinhLichTra_Click(object sender, EventArgs e)
		{
			if (decimal.TryParse(txtConNo.Text.Replace(",", ""), out decimal conNo) &&
			decimal.TryParse(txtTienLai.Text.Replace(",", ""), out decimal tienLai) &&
			int.TryParse(cboKyHan.Text.Replace(" tháng", "").Trim(), out int kyHan))
			{
				dataGridView.Rows.Clear();

				decimal tongTienPhaiTra = conNo + tienLai;

				decimal tienMoiThang = Math.Round(tongTienPhaiTra / kyHan, 0);
				decimal tongDaTinh = 0;

				DateTime ngayLap = DateTime.Now;

				for (int i = 1; i <= kyHan; i++)
				{
					decimal tienKyNay = tienMoiThang;

					if (i == kyHan)
					{
						tienKyNay = tongTienPhaiTra - tongDaTinh;
					}

					tongDaTinh += tienKyNay;

					DateTime ngayHen = ngayLap.AddMonths(i);

					dataGridView.Rows.Add(
						i,                                      
						ngayHen.ToString("dd/MM/yyyy"),         
						tienKyNay.ToString("N0"),               
						"Chưa đóng"                             
					);
				}
			}
			else
			{
				MessageBox.Show("Hãy nhập đủ thông tin !!!", "Thông tin");
			}
		}

		private void txtTienTraTruoc_TextChanged(object sender, EventArgs e)
		{
			try
			{
				decimal tongTien = decimal.Parse(txtTongTienSanPham.Text.Replace(",", "").Replace(".", ""));

				decimal traTruoc = 0;
				string sTraTruoc = txtTienTraTruoc.Text.Replace(",", "").Replace(".", "");
				if (!string.IsNullOrEmpty(sTraTruoc))
				{
					traTruoc = decimal.Parse(sTraTruoc);
				}

				decimal conNo = tongTien - traTruoc;
				txtConNo.Text = conNo.ToString("N0");
			}
			catch
			{
				txtConNo.Text = txtTongTienSanPham.Text;
			}
		}

		private void cboTenSanPham_SelectedIndexChanged(object sender, EventArgs e)
		{
			var sp = cboTenSanPham.SelectedItem as SanPham;
			if (sp != null)
			{
				txtMaSanPham.Text = sp.ID.ToString();
				numGiaBan.Value = Convert.ToDecimal(sp.DonGia);
				numSoLuong.Value = 1;

				using (var db = new QLBHDbContext())
				{
					var hang = db.HangSanXuat.FirstOrDefault(h => h.ID == sp.HangSanXuatID);

					if (hang != null)
					{
						txtHangSanPham.Text = hang.TenHangSanXuat;
					}
					else
					{
						txtHangSanPham.Text = "Không xác định";
					}
				}

				TinhTongTien();
			}
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			using (var db = new QLBHDbContext())
			{
				using (var transaction = db.Database.BeginTransaction())
				{
					try
					{
						var hd = new HopDong
						{
							NgayLap = DateTime.Now,
							KhachHangID = int.Parse(txtMaKhachHang.Text),
							SanPhamID = int.Parse(txtMaSanPham.Text),
							NhanVienID = 1,
							TongTien = decimal.Parse(txtTongTienSanPham.Text.Replace(",", "")),
							TraTruoc = decimal.Parse(txtTienTraTruoc.Text.Replace(",", "")),
							ConLai = decimal.Parse(txtConNo.Text.Replace(",", "")),
							LaiSuat = float.Parse(txtLaiSuat.Text),
							KyHan = int.Parse(cboKyHan.Text.Split(' ')[0]),
							TrangThai = "Đang thực hiện"
						};

						db.HopDong.Add(hd);
						db.SaveChanges();

						foreach (DataGridViewRow row in dataGridView.Rows)
						{
							if (row.Cells[0].Value != null)
							{
								var ct = new ChiTietHopDong
								{
									HopDongID = hd.ID,
									DotThanhToan = int.Parse(row.Cells[0].Value.ToString()),
									NgayHenTra = DateTime.ParseExact(row.Cells[1].Value.ToString(), "dd/MM/yyyy", null),
									SoTienPhaiTra = decimal.Parse(row.Cells[2].Value.ToString().Replace(",", "")),
									TrangThai = "Chưa đóng"
								};
								db.ChiTietHopDong.Add(ct);
							}
						}

						db.SaveChanges();
						transaction.Commit();
						MessageBox.Show("Lập hợp đồng thành công rồi ní ơi!", "Thông báo");
					}
					catch (Exception ex)
					{
						transaction.Rollback();
						var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
						MessageBox.Show("Lỗi lưu rồi ní: " + message);
					}
				}
			}
		}

		private void btnHuy_Click(object sender, EventArgs e)
		{
			try
			{
				txtMaKhachHang.Clear();
				txtHoVaTen.Clear();
				txtSDT.Clear();
				txtCCCD.Clear();
				txtDiaChi.Clear();

				cboTenSanPham.SelectedIndex = -1;
				txtMaSanPham.Clear();
				txtHangSanPham.Clear();
				numGiaBan.Value = 0;
				numSoLuong.Value = 1;

				txtTongTienSanPham.Clear();
				txtTienTraTruoc.Clear();
				txtConNo.Clear();
				txtLaiSuat.Text = "1";
				cboKyHan.SelectedIndex = -1;

				dtpNgaySinh.Value = new DateTime(2000, 1, 1);

				dataGridView.Rows.Clear();

				MessageBox.Show("Đã làm mới thông tin, mời ní lập hợp đồng mới!", "Thông báo");

				txtMaKhachHang.Focus();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi nút Hủy: " + ex.Message);
			}
		}

		private void numSoLuong_ValueChanged(object sender, EventArgs e)
		{
			TinhTongTien();
		}

		private void txtMaKhachHang_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(txtMaKhachHang.Text))
			{
				using (var db = new QLBHDbContext())
				{
					if (int.TryParse(txtMaKhachHang.Text, out int id))
					{
						var kh = db.KhachHang.FirstOrDefault(k => k.ID == id);
						if (kh != null)
						{
							txtHoVaTen.Text = kh.HoVaTen; 
							txtSDT.Text = kh.DienThoai;   
							txtCCCD.Text = kh.CCCD;
							txtDiaChi.Text = kh.DiaChi;

							if (kh.NgaySinh.HasValue && kh.NgaySinh.Value.Year > 1900)
							{
								dtpNgaySinh.Value = kh.NgaySinh.Value;
							}
							else
							{
								dtpNgaySinh.Value = new DateTime(2000, 1, 1);
							}

							if (kh.GioiTinh == "Nam")
							{
								radNam.Checked = true;
							}
							else if (kh.GioiTinh == "Nữ")
							{
								radNu.Checked = true;
							}
						}
						else
						{
							MessageBox.Show("Mã khách hàng này không tồn tại!");
							txtMaKhachHang.Clear();
						}
					}
				}
			}
		}

		private void cboKyHan_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cboKyHan.Text == "6 tháng")
			{
				txtLaiSuat.Text = "10";
			}
			else if (cboKyHan.Text == "12 tháng")
			{
				txtLaiSuat.Text = "15";
			}
			else
			{
				txtLaiSuat.Text = "0";
			}
			TinhTienLai();
		}

		private void TinhTienLai()
		{
			if (decimal.TryParse(txtConNo.Text, out decimal conNo) &&
				decimal.TryParse(txtLaiSuat.Text, out decimal laiSuat))
			{
				decimal tienLai = conNo * (laiSuat / 100);

				txtTienLai.Text = tienLai.ToString("N0");
			}
			else
			{
				txtTienLai.Text = "0";
			}
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
