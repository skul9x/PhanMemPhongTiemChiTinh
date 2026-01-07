using System;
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
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using VNS.HIS.DAL;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000052 RID: 82
	public partial class frm_danhsachbenhnhan_ngoaitru : Form
	{
		// Token: 0x06000548 RID: 1352 RVA: 0x000B385C File Offset: 0x000B1A5C
		public frm_danhsachbenhnhan_ngoaitru(string sThamSo)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.thamso = sThamSo;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x000B392C File Offset: 0x000B1B2C
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x000B39BC File Offset: 0x000B1BBC
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				this.cbolankham.SelectedIndex = 0;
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
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x000B3AA4 File Offset: 0x000B1CA4
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x000B3AD8 File Offset: 0x000B1CD8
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

		// Token: 0x0600054D RID: 1357 RVA: 0x000B3B3D File Offset: 0x000B1D3D
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x000B3B48 File Offset: 0x000B1D48
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				ExcelUtlity.ExportGridEx(this.grdList);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x000B3B94 File Offset: 0x000B1D94
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._dtData = SPs.BaocaoThongkeDanhsachBenhnhan(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), Utility.sDbnull(this.cboKhoa.SelectedValue, "KKB"), this.thamso, new int?((int)Utility.Int16Dbnull(this.cbolankham.SelectedValue, -1))).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, false, true, "1=1", "");
			THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_thongke_danhsach_benhnhan.XML");
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				Utility.UpdateLogotoDatatable(ref this._dtData);
				this.reportname = "baocao_thongke_danhsach_benhnhan";
				string val = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Khoa KCB :{3}", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
					(this.cboKhoa.SelectedIndex > 0) ? Utility.sDbnull(this.cboKhoa.Text) : "Tất cả"
				});
				ReportDocument report = Utility.GetReport(this.reportname, ref this.tieude, ref this.reportname);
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
						frmPrintPreview.mv_sReportCode = this.reportname;
						report.SetParameterValue("StaffName", val2);
						report.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
						report.SetParameterValue("BranchName", globalVariables.Branch_Name);
						report.SetParameterValue("Address", globalVariables.Branch_Address);
						report.SetParameterValue("FromDateToDate", val);
						report.SetParameterValue("sTitleReport", this.tieude);
						report.SetParameterValue("sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						report.SetParameterValue("BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
					catch (Exception ex)
					{
						Utility.ShowMsg("Lỗi:" + ex.Message);
					}
					finally
					{
						Utility.FreeMemory(report);
					}
				}
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x000B3EE8 File Offset: 0x000B20E8
		private void cboKhoa_ThucHien_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x000B3EEB File Offset: 0x000B20EB
		private void label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x000B3EEE File Offset: 0x000B20EE
		private void txtNhanvientiepdon_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x000B3EF1 File Offset: 0x000B20F1
		private void txtLoaikham_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x04000946 RID: 2374
		private readonly string thamso = "";

		// Token: 0x04000947 RID: 2375
		public DataTable _dtData = new DataTable();

		// Token: 0x04000948 RID: 2376
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x04000949 RID: 2377
		private bool m_blnhasLoaded = false;

		// Token: 0x0400094A RID: 2378
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x0400094B RID: 2379
		private string reportname = "";

		// Token: 0x0400094C RID: 2380
		private string tieude = "";

		// Token: 0x0400094D RID: 2381
		private decimal tong_tien = 0m;
	}
}
