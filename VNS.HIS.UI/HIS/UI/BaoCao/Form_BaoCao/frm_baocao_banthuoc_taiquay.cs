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
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000114 RID: 276
	public partial class frm_baocao_banthuoc_taiquay : Form
	{
		// Token: 0x06001D0B RID: 7435 RVA: 0x0038AFA0 File Offset: 0x003891A0
		public frm_baocao_banthuoc_taiquay(string kieuthuoc_vt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.kieuthuoc_vt = kieuthuoc_vt;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocao_banthuoc_taiquay_Load;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
			this.cmdInPhieuXN.Click += this.cmdInPhieuXN_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			base.KeyDown += this.frm_baocao_banthuoc_taiquay_KeyDown;
			this.txtthuoc._OnGridSelectionChanged += this.txtdrug__OnGridSelectionChanged;
			this.txtthuoc._OnChangedView += this.txtdrug__OnChangedView;
			this.gridEXExporter1.GridEX = this.grdList;
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x0038B109 File Offset: 0x00389309
		private void txtdrug__OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc)
		{
			this.id_thuockho = id_thuockho;
			this._allowDrugChanged = false;
			this.txtDrug_ID.Text = ID;
		}

		// Token: 0x06001D0D RID: 7437 RVA: 0x0038B127 File Offset: 0x00389327
		private void txtdrug__OnChangedView(bool gridview)
		{
			PropertyLib._AppProperties.GridView = gridview;
			PropertyLib.SaveProperty(PropertyLib._AppProperties);
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x0038B144 File Offset: 0x00389344
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = new Select().From(DmucThuoc.Schema).ExecuteDataSet().Tables[0];
				if (dataTable == null)
				{
					this.txtthuoc.dtData = null;
				}
				else
				{
					this.txtthuoc.dtData = dataTable;
					this.txtthuoc.ChangeDataSource();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001D0F RID: 7439 RVA: 0x0038B1D8 File Offset: 0x003893D8
		private void frm_baocao_banthuoc_taiquay_Load(object sender, EventArgs e)
		{
			this.AutocompleteThuoc();
			if (this.kieuthuoc_vt == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("quaythuoc_baocao_doanhthu");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("quaythuoc_baocao_doanhthu_vt");
			}
			DataBinding.BindDataCombobox(this.cboDoiTuong, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Chọn đối tượng---", false);
			DataBinding.BindDataCombobox(this.cboStock, (this.kieuthuoc_vt == "THUOC") ? CommonLoadDuoc.LAYTHONGTIN_QUAYTHUOC() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
			{
				"TATCA",
				"NGOAITRU"
			}), TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn kho ---", false);
			this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
		}

		// Token: 0x06001D10 RID: 7440 RVA: 0x0038B2B4 File Offset: 0x003894B4
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x0038B2C0 File Offset: 0x003894C0
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			DataTable dataTable = Quaythuoc.QuaythuocBaoCaoDoanhThu(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), new int?(Utility.Int32Dbnull(this.cboStock.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.cboDoiTuong.SelectedValue, "-1")), Utility.Int32Dbnull(this.txtDrug_ID.Text, -1));
			Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, false, true, "1=1", "");
			GridEXColumn column = this.grdList.RootTable.Columns["THANH_TIEN"];
			decimal num = Utility.DecimaltoDbnull(this.grdList.GetTotal(column, Janus.Windows.GridEX.AggregateFunction.Sum));
			THU_VIEN_CHUNG.CreateXML(dataTable, "quaythuoc_baocao_doanhthu");
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				Utility.AddColumToDataTable(ref dataTable, "STT", typeof(int));
				int num2 = 1;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["STT"] = num2;
					num2++;
				}
				dataTable.AcceptChanges();
				Utility.UpdateLogotoDatatable(ref dataTable);
				string pVal = string.Format("Từ ngày {0} đến {1}- Đối tượng {2} - Thuộc kho :{3}", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoiTuong.SelectedIndex > 0) ? Utility.sDbnull(this.cboDoiTuong.Text) : "Tất cả",
					(this.cboStock.SelectedIndex > 0) ? Utility.sDbnull(this.cboStock.Text) : "Tất cả"
				});
				string pVal2 = globalVariables.gv_strTenNhanvien;
				if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
				{
					pVal2 = globalVariables.UserName;
				}
				try
				{
					string text = "";
					string path = "";
					string text2 = (this.kieuthuoc_vt == "THUOC") ? "quaythuoc_baocao_doanhthu" : "quaythuoc_baocao_doanhthu_vt";
					ReportDocument report = Utility.GetReport(text2, ref text, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.baocaO_TIEUDE1.TIEUDE, report, true, dataTable.Rows.Count > 0);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = text2;
						Utility.SetParameterValue(report, "StaffName", pVal2);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "FromDateToDate", pVal);
						Utility.SetParameterValue(report, "sTitleReport", this.baocaO_TIEUDE1.TIEUDE);
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "Deparment_Name", globalVariables.KhoaDuoc);
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
			}
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x0038B6F4 File Offset: 0x003898F4
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x0038B728 File Offset: 0x00389928
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.RowCount <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu", "Thông báo");
					this.grdList.Focus();
				}
				else
				{
					this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
					this.saveFileDialog1.FileName = string.Format("{0}.xls", this.baocaO_TIEUDE1.TIEUDE);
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
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x0038B848 File Offset: 0x00389A48
		private void frm_baocao_banthuoc_taiquay_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x04002F53 RID: 12115
		private bool hasLoaded = false;

		// Token: 0x04002F54 RID: 12116
		private string kieuthuoc_vt = "THUOC";

		// Token: 0x04002F55 RID: 12117
		private int id_thuockho = -1;

		// Token: 0x04002F56 RID: 12118
		private bool _allowDrugChanged;

		// Token: 0x04002F57 RID: 12119
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x04002F58 RID: 12120
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
