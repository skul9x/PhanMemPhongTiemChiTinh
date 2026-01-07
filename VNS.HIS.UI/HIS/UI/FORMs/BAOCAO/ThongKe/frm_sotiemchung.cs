using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using C1.C1Excel;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x02000054 RID: 84
	public partial class frm_sotiemchung : Form
	{
		// Token: 0x06000566 RID: 1382 RVA: 0x000B67D0 File Offset: 0x000B49D0
		public frm_sotiemchung(string sThamSo)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.thamso = sThamSo;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x000B6880 File Offset: 0x000B4A80
		public frm_sotiemchung()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x000B692C File Offset: 0x000B4B2C
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x000B69BC File Offset: 0x000B4BBC
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				this.Autocompletenhanvien();
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cboKhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Any<DataRow>())
				{
					this.cboKhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000B6B9C File Offset: 0x000B4D9C
		private void Autocompletenhanvien()
		{
			DataTable dataTable = SPs.DmucLaydanhsachNhanvienTiepdon().GetDataSet().Tables[0];
			try
			{
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucNhanvien.Columns.TenNhanvien].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucNhanvien.Columns.TenNhanvien].ToString().Trim());
						string text2 = dataRow[DmucNhanvien.Columns.UserName].ToString().Trim();
						string[] source = text.ToLower().Split(new char[]
						{
							' '
						});
						string str = (from word in source
						where word.Trim() != ""
						select word).Aggregate("", (string current, string word) => current + word + " ");
						text2 += str;
						text2 = (from word in source
						where word.Trim() != ""
						select word).Aggregate(text2, (string current, string word) => current + word.Substring(0, 1));
						dataRow["ShortCut"] = text2;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				if (dataTable != null)
				{
					EnumerableRowCollection<string> source2 = from p in dataTable.AsEnumerable()
					select string.Concat(new object[]
					{
						p[DmucNhanvien.Columns.IdNhanvien],
						"#",
						Utility.sDbnull(p[DmucNhanvien.Columns.UserName], ""),
						"@",
						p.Field(DmucNhanvien.Columns.TenNhanvien),
						"@",
						p.Field("shortcut")
					});
					List<string> autoCompleteList = source2.ToList<string>();
					this.txtNhanvientiepdon.AutoCompleteList = autoCompleteList;
				}
				this.txtNhanvientiepdon.TextAlign = HorizontalAlignment.Center;
				this.txtNhanvientiepdon.CaseSensitive = false;
				this.txtNhanvientiepdon.MinTypedCharacters = 1;
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x000B6E68 File Offset: 0x000B5068
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x000B6E9C File Offset: 0x000B509C
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInPhieuXN.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x000B6F01 File Offset: 0x000B5101
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x000B6F0C File Offset: 0x000B510C
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				this._dtData = SPs.BaocaoThongkeSotiemchung(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?(Utility.Int32Dbnull(this.txtNhanvientiepdon.MyID)), this.thamso).GetDataSet().Tables[0];
				if (this._dtData.Rows.Count > 0)
				{
					Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
					string pathExcel = Utility.GetPathExcel("baocao_thongke_sotiemchung");
					C1XLBook c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					XLSheet xlsheet = c1XLBook.Sheets[0];
					DataTable dtData = this._dtData;
					int num = 6;
					int num2 = 0;
					string value = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Khoa KCB :{3} - Bác sỹ chỉ định: {4}", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(this.cboKhoa.SelectedIndex > 0) ? Utility.sDbnull(this.cboKhoa.Text) : "Tất cả",
						(this.txtNhanvientiepdon.MyCode == "-1") ? "Tất cả" : this.txtNhanvientiepdon.Text
					});
					xlsheet[3, num2].SetValue(Convert.ToString(value), HamDungChung.styleStringCenter(c1XLBook));
					for (int i = 0; i < dtData.Rows.Count; i++)
					{
						if (i == 0)
						{
							xlsheet[num, num2].SetValue(string.Format("{0} {1}", "Ngày: ", Convert.ToString(dtData.Rows[i]["sngay_thanhtoan"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num++;
						}
						else if (dtData.Rows[i]["sngay_thanhtoan"].ToString() != dtData.Rows[i - 1]["sngay_thanhtoan"].ToString())
						{
							xlsheet[num, num2].SetValue(string.Format("{0} {1}", "Ngày: ", Convert.ToString(dtData.Rows[i]["sngay_thanhtoan"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num++;
						}
						xlsheet[num, num2].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToString(dtData.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(dtData.Rows[i]["nam_sinh_nam"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToString(dtData.Rows[i]["nam_sinh_nu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToString(dtData.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToString(dtData.Rows[i]["nguoi_lienhe"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToString(dtData.Rows[i]["dien_thoai"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToString(dtData.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToString(dtData.Rows[i]["so_lo"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToString(dtData.Rows[i]["ngay_hethan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 10].SetValue(Convert.ToString(dtData.Rows[i]["bacsi_chidinh"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 11].SetValue(Convert.ToString(dtData.Rows[i]["sngay_thanhtoan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 12].SetValue(Convert.ToString(dtData.Rows[i]["ghichu"]), HamDungChung.styleStringLeft(c1XLBook));
						num++;
					}
					string str = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\baocao_thongke_sotiemchung" + str + ".xls");
					Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\baocao_thongke_sotiemchung" + str + ".xls"));
				}
				else
				{
					Utility.ShowMsg("Không có dữ liệu để báo cáo!");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x000B7558 File Offset: 0x000B5758
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this.cmdExportToExcel.PerformClick();
		}

		// Token: 0x04000984 RID: 2436
		private readonly string thamso = "";

		// Token: 0x04000985 RID: 2437
		public DataTable _dtData = new DataTable();

		// Token: 0x04000986 RID: 2438
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x04000987 RID: 2439
		private string reportname = "";

		// Token: 0x04000988 RID: 2440
		private string tieude = "";
	}
}
