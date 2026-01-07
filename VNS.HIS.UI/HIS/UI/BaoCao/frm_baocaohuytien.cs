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
	// Token: 0x0200000D RID: 13
	public partial class frm_baocaohuytien : Form
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x0001049C File Offset: 0x0000E69C
		public frm_baocaohuytien(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.args = args;
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00010560 File Offset: 0x0000E760
		private void Initevents()
		{
			base.KeyDown += this.frm_baocaohuytien_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdInPhieuXN.Click += this.cmdInPhieuXN_Click;
			base.Load += this.frm_baocaohuytien_Load;
			this.optAll.CheckedChanged += this._CheckedChanged;
			this.optHuythanhtoan.CheckedChanged += this._CheckedChanged;
			this.optHuyphieuchi.CheckedChanged += this._CheckedChanged;
			this.optHuytamung.CheckedChanged += this._CheckedChanged;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00010654 File Offset: 0x0000E854
		private void _CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00010658 File Offset: 0x0000E858
		private void frm_baocaohuytien_Load(object sender, EventArgs eventArgs)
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

		// Token: 0x060000B9 RID: 185 RVA: 0x000106A0 File Offset: 0x0000E8A0
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000106D4 File Offset: 0x0000E8D4
		private void frm_baocaohuytien_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060000BB RID: 187 RVA: 0x00010739 File Offset: 0x0000E939
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00010744 File Offset: 0x0000E944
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

		// Token: 0x060000BD RID: 189 RVA: 0x00010814 File Offset: 0x0000EA14
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			byte b = 3;
			if (this.optHuythanhtoan.Checked)
			{
				b = 0;
			}
			if (this.optHuyphieuchi.Checked)
			{
				b = 1;
			}
			if (this.optHuytamung.Checked)
			{
				b = 2;
			}
			this._dtData = BAOCAO_NGOAITRU.BaocaoHuytien((int)Utility.Int16Dbnull(this.txtNhanvien.MyID, -1), this.chkByDate.Checked ? this.dtFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", b);
			Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, false, true, "1=1", "");
			Utility.UpdateLogotoDatatable(ref this._dtData);
			THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_huytien.xml");
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				string pVal = string.Format("Từ ngày {0} đến {1} - Người hủy :{2} ", this.dtFromDate.Text, this.dtToDate.Text, this.txtNhanvien.Text);
				ReportDocument report = Utility.GetReport("baocao_huytien", ref this.tieude, ref this.reportname);
				if (report != null)
				{
					this.tieude += ((b == 3) ? "" : ((b == 0) ? "Thanh toán" : ((b == 1) ? "Phiếu chi" : "Tạm ứng")));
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
						frmPrintPreview.mv_sReportCode = "baocao_huytien";
						Utility.SetParameterValue(report, "StaffName", pVal2);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "FromDateToDate", pVal);
						Utility.SetParameterValue(report, "sTitleReport", this.tieude);
						Utility.SetParameterValue(report, "Tongtien_chu", new MoneyByLetter().sMoneyToLetter(this._dtData.Compute("SUM(sotien_huy)", "1=1").ToString()));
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

		// Token: 0x060000BE RID: 190 RVA: 0x00010B64 File Offset: 0x0000ED64
		private void cboKhoa_ThucHien_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00010B67 File Offset: 0x0000ED67
		private void label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000046 RID: 70
		public DataTable _dtData = new DataTable();

		// Token: 0x04000047 RID: 71
		private bool m_blnhasLoaded = false;

		// Token: 0x04000048 RID: 72
		private string tieude = "";

		// Token: 0x04000049 RID: 73
		private string reportname = "";

		// Token: 0x0400004A RID: 74
		private decimal tong_tien = 0m;

		// Token: 0x0400004B RID: 75
		private string args = "ALL";

		// Token: 0x0400004C RID: 76
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
