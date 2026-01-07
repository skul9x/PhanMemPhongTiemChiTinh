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
using Janus.Windows.UI;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200000F RID: 15
	public partial class frm_baocaotamung_hoanung : Form
	{
		// Token: 0x060000CE RID: 206 RVA: 0x0001363C File Offset: 0x0001183C
		public frm_baocaotamung_hoanung(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.args = args;
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00013700 File Offset: 0x00011900
		private void Initevents()
		{
			base.KeyDown += this.frm_baocaotamung_hoanung_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdInPhieuXN.Click += this.cmdInPhieuXN_Click;
			base.Load += this.frm_baocaotamung_hoanung_Load;
			this.optHoanung.CheckedChanged += this._CheckedChanged;
			this.optTamung.CheckedChanged += this._CheckedChanged;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000137C4 File Offset: 0x000119C4
		private void _CheckedChanged(object sender, EventArgs e)
		{
			if (this.optTamung.Checked)
			{
				this.baocaO_TIEUDE1.Init("baocao_tamung");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("baocao_hoanung");
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00013808 File Offset: 0x00011A08
		private void frm_baocaotamung_hoanung_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				this.txtNhanvien.Init(this.args);
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
				DataBinding.BindDataCombobox(this.cbokhoa, dataTable, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00013898 File Offset: 0x00011A98
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000138CC File Offset: 0x00011ACC
		private void frm_baocaotamung_hoanung_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060000D4 RID: 212 RVA: 0x00013931 File Offset: 0x00011B31
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0001393C File Offset: 0x00011B3C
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

		// Token: 0x060000D6 RID: 214 RVA: 0x00013A0C File Offset: 0x00011C0C
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._dtData = BAOCAO_NGOAITRU.BaocaoTamungHoanung((int)Utility.Int16Dbnull(this.txtNhanvien.MyID, -1), this.chkByDate.Checked ? this.dtFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", Utility.Int16Dbnull(this.cbokhoa.SelectedValue, -1), Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.Bool2byte(this.optHoanung.Checked));
			Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, false, true, "1=1", "");
			Utility.UpdateLogotoDatatable(ref this._dtData);
			THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_tamung.xml");
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				string pVal = string.Format("Từ ngày {0} đến {1} - Thu ngân viên :{2} ", this.dtFromDate.Text, this.dtToDate.Text, this.txtNhanvien.Text);
				ReportDocument report = Utility.GetReport(this.optTamung.Checked ? "baocao_tamung" : "baocao_hoanung", ref this.tieude, ref this.reportname);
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
						frmPrintPreview.mv_sReportCode = (this.optTamung.Checked ? "baocao_tamung" : "baocao_hoanung");
						Utility.SetParameterValue(report, "StaffName", pVal2);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "FromDateToDate", pVal);
						Utility.SetParameterValue(report, "sTitleReport", this.tieude);
						Utility.SetParameterValue(report, "Tongtien_chu", new MoneyByLetter().sMoneyToLetter(this._dtData.Compute("SUM(so_tien)", "1=1").ToString()));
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

		// Token: 0x060000D7 RID: 215 RVA: 0x00013D40 File Offset: 0x00011F40
		private void cboKhoa_ThucHien_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00013D43 File Offset: 0x00011F43
		private void label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000085 RID: 133
		public DataTable _dtData = new DataTable();

		// Token: 0x04000086 RID: 134
		private bool m_blnhasLoaded = false;

		// Token: 0x04000087 RID: 135
		private string tieude = "";

		// Token: 0x04000088 RID: 136
		private string reportname = "";

		// Token: 0x04000089 RID: 137
		private decimal tong_tien = 0m;

		// Token: 0x0400008A RID: 138
		private string args = "ALL";

		// Token: 0x0400008B RID: 139
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
