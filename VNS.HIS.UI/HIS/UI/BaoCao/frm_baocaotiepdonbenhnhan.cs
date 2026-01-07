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
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000019 RID: 25
	public partial class frm_baocaotiepdonbenhnhan : Form
	{
		// Token: 0x0600015B RID: 347 RVA: 0x00026DF4 File Offset: 0x00024FF4
		public frm_baocaotiepdonbenhnhan(string Arg)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.sthamso = Arg;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00026EC4 File Offset: 0x000250C4
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
			this.chkChitiet.CheckedChanged += this.chkChitiet_CheckedChanged;
			this.txtLoaikham._OnShowData += this.txtLoaiBN__OnShowData;
			this.txtLoaikham._OnSaveAs += this.txtLoaiBN__OnSaveAs;
			this.ShowGrid();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00026F77 File Offset: 0x00025177
		private void chkChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00026F84 File Offset: 0x00025184
		private void ShowGrid()
		{
			if (this.chkChitiet.Checked)
			{
				this.grdChitiet.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_tiepdonbenhnhan_chitiet");
			}
			else
			{
				this.grdList.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_tiepdonbenhnhan_tonghop");
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00027010 File Offset: 0x00025210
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
				if (source.Count<DataRow>() > 0)
				{
					this.cboKhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
				this.txtLoaikham.Init();
				DataTable dataTable = new Select().From(DmucKhoaphong.Schema).ExecuteDataSet().Tables[0];
				this.txtPhongkham.Init(dataTable, new List<string>
				{
					DmucKhoaphong.Columns.IdKhoaphong,
					DmucKhoaphong.Columns.MaKhoaphong,
					DmucKhoaphong.Columns.TenKhoaphong
				});
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000271EC File Offset: 0x000253EC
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
						string[] array = text.ToLower().Split(new char[]
						{
							' '
						});
						string text3 = "";
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text3 = text3 + text4 + " ";
							}
						}
						text2 += text3;
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text2 += text4.Substring(0, 1);
							}
						}
						dataRow["ShortCut"] = text2;
					}
				}
			}
			catch
			{
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
				select string.Concat(new string[]
				{
					p[DmucNhanvien.Columns.IdNhanvien].ToString(),
					"#",
					Utility.sDbnull(p[DmucNhanvien.Columns.UserName], ""),
					"@",
					p.Field(DmucNhanvien.Columns.TenNhanvien).ToString(),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtNhanvientiepdon.AutoCompleteList = autoCompleteList;
				this.txtNhanvientiepdon.TextAlign = HorizontalAlignment.Center;
				this.txtNhanvientiepdon.CaseSensitive = false;
				this.txtNhanvientiepdon.MinTypedCharacters = 1;
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000274B4 File Offset: 0x000256B4
		private void txtLoaiBN__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtLoaikham.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLoaikham.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtLoaikham.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtLoaikham.myCode;
					this.txtLoaikham.Init();
					this.txtLoaikham.SetCode(myCode);
					this.txtLoaikham.Focus();
				}
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00027550 File Offset: 0x00025750
		private void txtLoaiBN__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLoaikham.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLoaikham.myCode;
				this.txtLoaikham.Init();
				this.txtLoaikham.SetCode(myCode);
				this.txtLoaikham.Focus();
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000275B4 File Offset: 0x000257B4
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000275E8 File Offset: 0x000257E8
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

		// Token: 0x06000165 RID: 357 RVA: 0x0002764D File Offset: 0x0002584D
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00027658 File Offset: 0x00025858
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this._dtData.Rows.Count > 0)
				{
					Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
					string pathExcel = Utility.GetPathExcel("baocao_tiepdonbenhnhan_chitiet");
					C1XLBook c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					XLSheet xlsheet = c1XLBook.Sheets[0];
					DataTable dtData = this._dtData;
					int num = 6;
					int num2 = 0;
					string value = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} ", this.dtFromDate.Text, this.dtToDate.Text, (this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả");
					xlsheet[4, num2].SetValue(Convert.ToString(value), HamDungChung.styleStringCenter(c1XLBook));
					for (int i = 0; i < dtData.Rows.Count; i++)
					{
						xlsheet[num, num2].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToString(dtData.Rows[i]["id_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(dtData.Rows[i]["ma_luotkham"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToString(dtData.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToString(dtData.Rows[i]["nam_sinh"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToString(dtData.Rows[i]["gioi_tinh"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToString(dtData.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToString(dtData.Rows[i]["mathe_bhyt"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToString(dtData.Rows[i]["ten_nhanvien"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToString(dtData.Rows[i]["ngay_tiepdon"]), HamDungChung.styleStringLeft(c1XLBook));
						num++;
					}
					string str = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\baocao_tiepdonbenhnhan_chitiet" + str + ".xls");
					Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\baocao_tiepdonbenhnhan_chitiet" + str + ".xls"));
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00027A2C File Offset: 0x00025C2C
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			if (this.chkChitiet.Checked)
			{
				this._dtData = BAOCAO_NGOAITRU.BaocaoTiepdonbenhnhanChitiet(new int?(Utility.Int32Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), this.txtNhanvientiepdon.MyCode, Utility.sDbnull(this.cboKhoa.SelectedValue, -1), (this.txtLoaikham.myCode == "-1") ? "ALL" : this.txtLoaikham.myCode, new int?(Utility.Int32Dbnull(this.txtPhongkham.MyID, -1)));
				Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._dtData, false, true, "1=1", "");
			}
			else
			{
				this._dtData = BAOCAO_NGOAITRU.BaocaoTiepdonbenhnhanTonghop(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), new int?(Utility.Int32Dbnull(this.cboDoituongKCB.SelectedValue, -1)), this.txtNhanvientiepdon.MyCode, Utility.sDbnull(this.cboKhoa.SelectedValue, -1), (this.txtLoaikham.myCode == "-1") ? "ALL" : this.txtLoaikham.myCode);
				Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, false, true, "1=1", "");
			}
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				string val = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Khoa KCB :{3} - Người tiếp đón: {4} - Phòng khám: {5}", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
					(this.cboKhoa.SelectedIndex > 0) ? Utility.sDbnull(this.cboKhoa.Text) : "Tất cả",
					(this.txtNhanvientiepdon.MyCode == "-1") ? "Tất cả" : this.txtNhanvientiepdon.Text,
					Utility.sDbnull(this.txtPhongkham.Text, "Tất cả")
				});
				ReportDocument report = Utility.GetReport(this.chkChitiet.Checked ? "baocao_tiepdonbenhnhan_chitiet" : "baocao_tiepdonbenhnhan_tonghop", ref this.tieude, ref this.reportname);
				if (report != null)
				{
					string val2 = globalVariables.gv_strTenNhanvien;
					if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
					{
						val2 = globalVariables.UserName;
					}
					try
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, this._dtData.Rows.Count > 0);
						report.SetDataSource(this._dtData);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = (this.chkChitiet.Checked ? "baocao_tiepdonbenhnhan_chitiet" : "baocao_tiepdonbenhnhan_tonghop");
						report.SetParameterValue("StaffName", val2);
						report.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
						report.SetParameterValue("BranchName", globalVariables.Branch_Name);
						report.SetParameterValue("Address", globalVariables.Branch_Address);
						report.SetParameterValue("Phone", globalVariables.Branch_Phone);
						report.SetParameterValue("FromDateToDate", val);
						report.SetParameterValue("sTitleReport", this.tieude);
						report.SetParameterValue("sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						report.SetParameterValue("BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
					catch (Exception ex)
					{
					}
				}
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00027ECC File Offset: 0x000260CC
		private void cboKhoa_ThucHien_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00027ECF File Offset: 0x000260CF
		private void label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040001F0 RID: 496
		public DataTable _dtData = new DataTable();

		// Token: 0x040001F1 RID: 497
		private bool m_blnhasLoaded = false;

		// Token: 0x040001F2 RID: 498
		private string tieude = "";

		// Token: 0x040001F3 RID: 499
		private string reportname = "";

		// Token: 0x040001F4 RID: 500
		private decimal tong_tien = 0m;

		// Token: 0x040001F5 RID: 501
		private string sthamso = "";

		// Token: 0x040001F6 RID: 502
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040001F7 RID: 503
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
