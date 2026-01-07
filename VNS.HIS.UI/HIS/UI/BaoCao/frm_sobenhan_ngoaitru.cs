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
	// Token: 0x02000053 RID: 83
	public partial class frm_sobenhan_ngoaitru : Form
	{
		// Token: 0x06000557 RID: 1367 RVA: 0x000B4F6C File Offset: 0x000B316C
		public frm_sobenhan_ngoaitru(string sThamSo)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.thamso = sThamSo;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x000B503C File Offset: 0x000B323C
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x000B50CC File Offset: 0x000B32CC
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				this.cboBenhAn.SelectedIndex = 0;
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

		// Token: 0x0600055A RID: 1370 RVA: 0x000B51B4 File Offset: 0x000B33B4
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000B51E8 File Offset: 0x000B33E8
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

		// Token: 0x0600055C RID: 1372 RVA: 0x000B524D File Offset: 0x000B344D
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x000B5258 File Offset: 0x000B3458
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

		// Token: 0x0600055E RID: 1374 RVA: 0x000B52A4 File Offset: 0x000B34A4
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._dtData = SPs.BaocaoThongkeSobenhan(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), Utility.sDbnull(this.cboBenhAn.SelectedValue, "-1"), Utility.sDbnull(this.cboKhoa.SelectedValue, "KKB"), this.thamso, new int?(-1)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, false, true, "1=1", "");
			THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_thongke_sobenhan.XML");
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				Utility.UpdateLogotoDatatable(ref this._dtData);
				this.reportname = "baocao_thongke_sobenhan";
				string val = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Khoa KCB :{3} - Người tiếp đón: {4}", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
					(this.cboKhoa.SelectedIndex > 0) ? Utility.sDbnull(this.cboKhoa.Text) : "Tất cả",
					(this.cboBenhAn.SelectedValue == "-1") ? "Tất cả" : this.cboBenhAn.Text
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

		// Token: 0x0600055F RID: 1375 RVA: 0x000B5620 File Offset: 0x000B3820
		private void cboKhoa_ThucHien_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x000B5623 File Offset: 0x000B3823
		private void label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x000B5626 File Offset: 0x000B3826
		private void txtNhanvientiepdon_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000B5629 File Offset: 0x000B3829
		private void txtLoaikham_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x04000965 RID: 2405
		private readonly string thamso = "";

		// Token: 0x04000966 RID: 2406
		public DataTable _dtData = new DataTable();

		// Token: 0x04000967 RID: 2407
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x04000968 RID: 2408
		private bool m_blnhasLoaded = false;

		// Token: 0x04000969 RID: 2409
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x0400096A RID: 2410
		private string reportname = "";

		// Token: 0x0400096B RID: 2411
		private string tieude = "";

		// Token: 0x0400096C RID: 2412
		private decimal tong_tien = 0m;
	}
}
