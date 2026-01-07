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
	// Token: 0x0200000E RID: 14
	public partial class frm_baocaotonghop_chiphibenhvien : Form
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x00011DFC File Offset: 0x0000FFFC
		public frm_baocaotonghop_chiphibenhvien(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.args = args;
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00011EC0 File Offset: 0x000100C0
		private void Initevents()
		{
			base.KeyDown += this.frm_baocaotonghop_chiphibenhvien_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdInPhieuXN.Click += this.cmdInPhieuXN_Click;
			base.Load += this.frm_baocaotonghop_chiphibenhvien_Load;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00011F54 File Offset: 0x00010154
		private void frm_baocaotonghop_chiphibenhvien_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				this.baocaO_TIEUDE1.Init("baocao_tonghopchiphi_benhvien");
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

		// Token: 0x060000C5 RID: 197 RVA: 0x00011FF8 File Offset: 0x000101F8
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0001202C File Offset: 0x0001022C
		private void frm_baocaotonghop_chiphibenhvien_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060000C7 RID: 199 RVA: 0x00012091 File Offset: 0x00010291
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0001209C File Offset: 0x0001029C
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

		// Token: 0x060000C9 RID: 201 RVA: 0x0001216C File Offset: 0x0001036C
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._dtData = BAOCAO_NGOAITRU.BaocaoTonghopchiphiBenhvien((int)Utility.Int16Dbnull(this.txtNhanvien.MyID, -1), this.chkByDate.Checked ? this.dtFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900");
			Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, false, true, "1=1", "");
			Utility.UpdateLogotoDatatable(ref this._dtData);
			THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_tonghopchiphi_benhvien.xml");
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				string pVal = string.Format("Từ ngày {0} đến {1} - Thu ngân viên :{2} ", this.dtFromDate.Text, this.dtToDate.Text, this.txtNhanvien.Text);
				ReportDocument report = Utility.GetReport("baocao_tonghopchiphi_benhvien", ref this.tieude, ref this.reportname);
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
						frmPrintPreview.mv_sReportCode = "baocao_tonghopchiphi_benhvien";
						Utility.SetParameterValue(report, "StaffName", pVal2);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "FromDateToDate", pVal);
						Utility.SetParameterValue(report, "sTitleReport", this.tieude);
						Utility.SetParameterValue(report, "Tongtien_chu", new MoneyByLetter().sMoneyToLetter(this._dtData.Compute("SUM(TONG_CHIPHI)", "1=1").ToString()));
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

		// Token: 0x060000CA RID: 202 RVA: 0x00012438 File Offset: 0x00010638
		private void cboKhoa_ThucHien_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0001243B File Offset: 0x0001063B
		private void label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000066 RID: 102
		public DataTable _dtData = new DataTable();

		// Token: 0x04000067 RID: 103
		private bool m_blnhasLoaded = false;

		// Token: 0x04000068 RID: 104
		private string tieude = "";

		// Token: 0x04000069 RID: 105
		private string reportname = "";

		// Token: 0x0400006A RID: 106
		private decimal tong_tien = 0m;

		// Token: 0x0400006B RID: 107
		private string args = "ALL";

		// Token: 0x0400006C RID: 108
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
