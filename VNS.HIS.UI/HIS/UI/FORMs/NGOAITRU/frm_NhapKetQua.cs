using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UI.Classess;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000D0 RID: 208
	public partial class frm_NhapKetQua : Form
	{
		// Token: 0x060012DD RID: 4829 RVA: 0x002587BF File Offset: 0x002569BF
		public frm_NhapKetQua()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x002587E0 File Offset: 0x002569E0
		public static StoredProcedure KcbLaythongtinchidinhTheosophieu(string sophieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_laythongtinchidinh_theosophieu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@sophieu", sophieu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00258834 File Offset: 0x00256A34
		private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					this.grdChidinh.DataSource = null;
					DataTable dataTable = frm_NhapKetQua.KcbLaythongtinchidinhTheosophieu(Utility.sDbnull(this.txtSoPhieu.Text)).GetDataSet().Tables[0];
					if (dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Số phiếu không tồn tại! \n Mời bạn check lại với phòng khám");
					}
					else
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this.txtidbenhnhan.Text = Utility.sDbnull(dataRow["id_benhnhan"], "");
							this.txtmaluotkham.Text = Utility.sDbnull(dataRow["ma_luotkham"], "");
							this.txtmathebhyt.Text = Utility.sDbnull(dataRow["mathe_bhyt"], "");
							this.txthovaten.Text = Utility.sDbnull(dataRow["ten_benhnhan"], "");
							this.txtgioitinh.Text = Utility.sDbnull(dataRow["gioi_tinh"], "");
							this.txtnamsinh.Text = Utility.sDbnull(dataRow["nam_sinh"], "");
							this.txtdiachi.Text = Utility.sDbnull(dataRow["dia_chi"], "");
							this.txtphong.Text = Utility.sDbnull(dataRow["ten_khoaphong"], "");
							this.txtchandoan.Text = Utility.sDbnull(dataRow["chandoan"], "");
						}
						this.grdChidinh.DataSource = dataTable;
						this.txtThongbao.Text = "Chỉ định xét nghiệm bệnh nhân!";
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00258A9C File Offset: 0x00256C9C
		private KcbKetquaCl Taomoiketquacls(GridEXRow row)
		{
			return new KcbKetquaCl
			{
				IdBenhnhan = Utility.Int64Dbnull(this.txtidbenhnhan.Text),
				MaLuotkham = Utility.sDbnull(this.txtmaluotkham.Text),
				MaBenhpham = Utility.sDbnull(this.txtSoPhieu.Text),
				MaChidinh = Utility.sDbnull(this.txtSoPhieu.Text),
				IdChidinh = Utility.Int64Dbnull(row.Cells["id_chidinh"].Value),
				IdChitietchidinh = Utility.Int64Dbnull(row.Cells["id_chitietchidinh"].Value),
				IdDichvu = Utility.Int32Dbnull(row.Cells["id_dichvu"].Value),
				IdDichvuchitiet = Utility.Int32Dbnull(row.Cells["id_chitietdichvu"].Value),
				IdLab = new long?(-1L),
				IdChitietLab = new long?(-1L),
				Barcode = Utility.sDbnull(this.txtSoPhieu.Text),
				SttIn = new int?(0),
				KetQua = Utility.sDbnull(row.Cells["ket_qua"].Value),
				BtNam = "",
				BtNam = "",
				TenDonvitinh = "",
				TenThongso = Utility.sDbnull(row.Cells["ten_chitietdichvu"].Value),
				TenKq = "",
				LoaiKq = new int?(0),
				ChophepHienthi = new int?(1),
				ChophepIn = new int?(1),
				MotaThem = Utility.sDbnull(row.Cells["ten_chitietdichvu"].Value),
				NguoiTao = globalVariables.UserName,
				NgayTao = new DateTime?(this.dtpNgaytraketqua.Value),
				NguoiSua = globalVariables.UserName,
				NgaySua = new DateTime?(globalVariables.SysDate),
				TrangThai = new byte?(4),
				NguoiXacnhan = globalVariables.UserName,
				NgayXacnhan = new DateTime?(globalVariables.SysDate),
				IpMaytao = "",
				IpMaysua = "",
				TenMaytao = "",
				TenMaysua = ""
			};
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00258D2C File Offset: 0x00256F2C
		private void grdChidinh_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.Control && e.KeyCode == Keys.S)
				{
					foreach (GridEXRow gridEXRow in this.grdChidinh.GetDataRows())
					{
						if (Utility.sDbnull(gridEXRow.Cells["ket_qua"].Value).Trim() != "")
						{
							SqlQuery sqlQuery = new Select().From(KcbKetquaCl.Schema).Where(KcbKetquaCl.Columns.IdChitietchidinh).IsEqualTo(gridEXRow.Cells["id_chitietchidinh"].Value).And(KcbKetquaCl.Columns.IdDichvuchitiet).IsEqualTo(gridEXRow.Cells["id_chitietdichvu"].Value);
							KcbKetquaCl kcbKetquaCl = this.Taomoiketquacls(gridEXRow);
							if (sqlQuery.GetRecordCount() > 0)
							{
								kcbKetquaCl.IsNew = false;
								kcbKetquaCl.MarkOld();
							}
							else
							{
								kcbKetquaCl.IsNew = true;
							}
							kcbKetquaCl.Save();
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.KetQua).EqualTo(Utility.sDbnull(gridEXRow.Cells["ket_qua"].Value)).Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(4).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(Utility.Int64Dbnull(gridEXRow.Cells["id_chitietchidinh"].Value)).Execute();
						}
					}
					this.txtThongbao.Text = "Lưu kết quả thành công!";
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x00258F2C File Offset: 0x0025712C
		private void frm_NhapKetQua_Load(object sender, EventArgs e)
		{
			if (globalVariables.IsAdmin)
			{
				this.txtidbenhnhan.Visible = true;
				this.dtpNgaytraketqua.Value = DateTime.Now;
			}
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x00258F66 File Offset: 0x00257166
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x00258F70 File Offset: 0x00257170
		private void cmdSave_Click(object sender, EventArgs e)
		{
			foreach (GridEXRow gridEXRow in this.grdChidinh.GetDataRows())
			{
				if (Utility.sDbnull(gridEXRow.Cells["ket_qua"].Value).Trim() != "")
				{
					SqlQuery sqlQuery = new Select().From(KcbKetquaCl.Schema).Where(KcbKetquaCl.Columns.IdChitietchidinh).IsEqualTo(gridEXRow.Cells["id_chitietchidinh"].Value).And(KcbKetquaCl.Columns.IdDichvuchitiet).IsEqualTo(gridEXRow.Cells["id_chitietdichvu"].Value);
					KcbKetquaCl kcbKetquaCl = this.Taomoiketquacls(gridEXRow);
					if (sqlQuery.GetRecordCount() > 0)
					{
						kcbKetquaCl.IsNew = false;
						kcbKetquaCl.MarkOld();
					}
					else
					{
						kcbKetquaCl.IsNew = true;
					}
					kcbKetquaCl.Save();
					new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.KetQua).EqualTo(Utility.sDbnull(gridEXRow.Cells["ket_qua"].Value)).Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(4).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(Utility.Int64Dbnull(gridEXRow.Cells["id_chitietchidinh"].Value)).Execute();
				}
			}
			this.txtThongbao.Text = "Lưu kết quả thành công!";
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x0025910C File Offset: 0x0025730C
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.KetQua).EqualTo("").Where(KcbChidinhclsChitiet.Columns.MaLuotkham).IsEqualTo(this.txtmaluotkham.Text).Execute();
			new Delete().From(KcbKetquaCl.Schema).Where(KcbKetquaCl.Columns.MaLuotkham).IsEqualTo(this.txtmaluotkham.Text).Execute();
			this.grdChidinh.DataSource = null;
			DataTable dataTable = frm_NhapKetQua.KcbLaythongtinchidinhTheosophieu(Utility.sDbnull(this.txtSoPhieu.Text)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Số phiếu không tồn tại! \n Mời bạn check lại với phòng khám");
			}
			else
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.txtidbenhnhan.Text = Utility.sDbnull(dataRow["id_benhnhan"], "");
					this.txtmaluotkham.Text = Utility.sDbnull(dataRow["ma_luotkham"], "");
					this.txtmathebhyt.Text = Utility.sDbnull(dataRow["mathe_bhyt"], "");
					this.txthovaten.Text = Utility.sDbnull(dataRow["ten_benhnhan"], "");
					this.txtgioitinh.Text = Utility.sDbnull(dataRow["gioi_tinh"], "");
					this.txtnamsinh.Text = Utility.sDbnull(dataRow["nam_sinh"], "");
					this.txtdiachi.Text = Utility.sDbnull(dataRow["dia_chi"], "");
					this.txtphong.Text = Utility.sDbnull(dataRow["ten_khoaphong"], "");
					this.txtchandoan.Text = Utility.sDbnull(dataRow["chandoan"], "");
				}
				this.grdChidinh.DataSource = dataTable;
				this.txtThongbao.Text = "Xóa kết quả thành công!";
			}
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0025938C File Offset: 0x0025758C
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = SPs.KcbThamkhamLayketquacls(this.txtmaluotkham.Text).GetDataSet().Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					DataRow[] source = dataTable.Select("id_loaidichvu = 'XN' and ket_qua <> ''");
					if (source.Any<DataRow>())
					{
						DataTable dataTable2 = source.CopyToDataTable<DataRow>();
						THU_VIEN_CHUNG.CreateXML(dataTable2, "ketqua_theonhomin.xml");
						KcbInphieu.InPhieuKetQua(dataTable2, globalVariables.SysDate, "PHIẾU KẾT QUẢ XÉT NGHIỆM", "A4", false, "THAMKHAM_KETQUA_XN");
					}
					else
					{
						Utility.ShowMsg("Không có kết quả xét nghiệm để in");
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}
	}
}
