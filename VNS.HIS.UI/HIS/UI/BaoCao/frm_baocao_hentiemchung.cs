using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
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
	// Token: 0x02000018 RID: 24
	public partial class frm_baocao_hentiemchung : Form
	{
		// Token: 0x0600014B RID: 331 RVA: 0x00025194 File Offset: 0x00023394
		public frm_baocao_hentiemchung(string Arg)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.sthamso = Arg;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00025264 File Offset: 0x00023464
		public frm_baocao_hentiemchung()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0002532C File Offset: 0x0002352C
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
			this.chkChitiet.CheckedChanged += this.chkChitiet_CheckedChanged;
			this.txtloaidichvutiemchung._OnShowData += this.txtLoaiBN__OnShowData;
			this.txtloaidichvutiemchung._OnSaveAs += this.txtLoaiBN__OnSaveAs;
			this.ShowGrid();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000253DF File Offset: 0x000235DF
		private void chkChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000253EC File Offset: 0x000235EC
		private void ShowGrid()
		{
			if (this.chkChitiet.Checked)
			{
				this.grdChitiet.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_hentiemchung_chitiet");
			}
			else
			{
				this.grdList.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_hentiemchung_tonghop");
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00025478 File Offset: 0x00023678
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cboKhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Count<DataRow>() > 0)
				{
					this.cboKhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
				this.txtloaidichvutiemchung.Init();
				DataTable dataTable = new Select().From(DmucKhoaphong.Schema).ExecuteDataSet().Tables[0];
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00025560 File Offset: 0x00023760
		private void txtLoaiBN__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtloaidichvutiemchung.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtloaidichvutiemchung.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtloaidichvutiemchung.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtloaidichvutiemchung.myCode;
					this.txtloaidichvutiemchung.Init();
					this.txtloaidichvutiemchung.SetCode(myCode);
					this.txtloaidichvutiemchung.Focus();
				}
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000255FC File Offset: 0x000237FC
		private void txtLoaiBN__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtloaidichvutiemchung.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtloaidichvutiemchung.myCode;
				this.txtloaidichvutiemchung.Init();
				this.txtloaidichvutiemchung.SetCode(myCode);
				this.txtloaidichvutiemchung.Focus();
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00025660 File Offset: 0x00023860
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00025694 File Offset: 0x00023894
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

		// Token: 0x06000155 RID: 341 RVA: 0x000256F9 File Offset: 0x000238F9
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00025704 File Offset: 0x00023904
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0002572C File Offset: 0x0002392C
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			try
			{
				this._dtData = BAOCAO_NGOAITRU.Baocaohentiemchung(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), Utility.sDbnull(this.txtloaidichvutiemchung.myCode, ""), Utility.sDbnull(this.txtmaluotkham.Text, ""));
				Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._dtData.Tables[0], false, true, "1=1", "");
				Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData.Tables[1], false, true, "1=1", "");
				DataTable dataTable = new DataTable();
				string text;
				if (this.chkChitiet.Checked)
				{
					dataTable = this._dtData.Tables[0];
					text = "baocao_hentiemchung_chitiet";
				}
				else
				{
					dataTable = this._dtData.Tables[1];
					text = "baocao_hentiemchung_tonghop";
				}
				THU_VIEN_CHUNG.CreateXML(dataTable, string.Format("{0}.XML", text));
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
				}
				else
				{
					string val = string.Format("Từ ngày {0} đến {1} - Loại dịch vụ : {2} ", this.dtFromDate.Text, this.dtToDate.Text, this.txtloaidichvutiemchung.Text);
					ReportDocument report = Utility.GetReport(text, ref this.tieude, ref this.reportname);
					if (report != null)
					{
						string val2 = globalVariables.gv_strTenNhanvien;
						if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
						{
							val2 = globalVariables.UserName;
						}
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, dataTable.Rows.Count > 0);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = text;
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
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x040001CE RID: 462
		public DataSet _dtData = new DataSet();

		// Token: 0x040001CF RID: 463
		private bool m_blnhasLoaded = false;

		// Token: 0x040001D0 RID: 464
		private string tieude = "";

		// Token: 0x040001D1 RID: 465
		private string reportname = "";

		// Token: 0x040001D2 RID: 466
		private decimal tong_tien = 0m;

		// Token: 0x040001D3 RID: 467
		private string sthamso = "";

		// Token: 0x040001D4 RID: 468
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040001D5 RID: 469
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
