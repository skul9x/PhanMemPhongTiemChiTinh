using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000010 RID: 16
	public partial class frm_baocaomiengiam : Form
	{
		// Token: 0x060000DB RID: 219 RVA: 0x00015098 File Offset: 0x00013298
		public frm_baocaomiengiam(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.args = args;
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0001515C File Offset: 0x0001335C
		private void Initevents()
		{
			base.KeyDown += this.frm_baocaomiengiam_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdInPhieuXN.Click += this.cmdInPhieuXN_Click;
			base.Load += this.frm_baocaomiengiam_Load;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000151F0 File Offset: 0x000133F0
		private void frm_baocaomiengiam_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				this.txtNhanvien.Init(this.args);
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00015238 File Offset: 0x00013438
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0001526C File Offset: 0x0001346C
		private void frm_baocaomiengiam_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060000E0 RID: 224 RVA: 0x000152D1 File Offset: 0x000134D1
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000152DC File Offset: 0x000134DC
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
				this.saveFileDialog1.FileName = string.Format("{0}.xls", this.tieude);
				if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
				{
					string fileName = this.saveFileDialog1.FileName;
					FileStream fileStream = new FileStream(fileName, FileMode.Create);
					fileStream.CanWrite.CompareTo(true);
					fileStream.CanRead.CompareTo(true);
					this.gridEXExporter1.Export(fileStream);
					fileStream.Dispose();
				}
				this.saveFileDialog1.Dispose();
				this.saveFileDialog1.Reset();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000153AC File Offset: 0x000135AC
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._dtData = BAOCAO_NGOAITRU.BaocaoMiengiam((int)Utility.Int16Dbnull(this.txtNhanvien.MyID, -1), this.chkByDate.Checked ? this.dtFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900");
			Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, false, true, "1=1", "");
			Utility.UpdateLogotoDatatable(ref this._dtData);
			THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_miengiam.xml");
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				string pVal = string.Format("Từ ngày {0} đến {1} - Thu ngân viên :{2} ", this.dtFromDate.Text, this.dtToDate.Text, this.txtNhanvien.Text);
				ReportDocument report = Utility.GetReport("baocao_miengiam", ref this.tieude, ref this.reportname);
				if (report != null)
				{
					string pVal2 = globalVariables.gv_strTenNhanvien;
					if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
					{
						pVal2 = globalVariables.UserName;
					}
					try
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, this._dtData.Rows.Count > 0);
						report.SetDataSource(this._dtData);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = "baocao_miengiam";
						Utility.SetParameterValue(report, "StaffName", pVal2);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "FromDateToDate", pVal);
						Utility.SetParameterValue(report, "sTitleReport", this.tieude);
						Utility.SetParameterValue(report, "Tongtien_chu", new MoneyByLetter().sMoneyToLetter(this._dtData.Compute("SUM(tongtien_chietkhau)", "1=1").ToString()));
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
					catch (Exception ex)
					{
						Utility.CatchException(ex);
					}
				}
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00015678 File Offset: 0x00013878
		private void cboKhoa_ThucHien_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0001567B File Offset: 0x0001387B
		private void label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040000A6 RID: 166
		public DataTable _dtData = new DataTable();

		// Token: 0x040000A7 RID: 167
		private bool m_blnhasLoaded = false;

		// Token: 0x040000A8 RID: 168
		private string tieude = "";

		// Token: 0x040000A9 RID: 169
		private string reportname = "";

		// Token: 0x040000AA RID: 170
		private decimal tong_tien = 0m;

		// Token: 0x040000AB RID: 171
		private string args = "ALL";

		// Token: 0x040000AC RID: 172
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
