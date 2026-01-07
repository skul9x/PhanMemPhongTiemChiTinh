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
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000035 RID: 53
	public partial class frm_baocao_benhnhan_linhthuoc : Form
	{
		// Token: 0x06000361 RID: 865 RVA: 0x0006C920 File Offset: 0x0006AB20
		public frm_baocao_benhnhan_linhthuoc(string kieuthuoc_vt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.kieuthuoc_vt = kieuthuoc_vt;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocao_benhnhan_linhthuoc_Load;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
			this.cmdInPhieuXN.Click += this.cmdInPhieuXN_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			base.KeyDown += this.frm_baocao_benhnhan_linhthuoc_KeyDown;
			this.txtthuoc._OnGridSelectionChanged += this.txtdrug__OnGridSelectionChanged;
			this.txtthuoc._OnChangedView += this.txtdrug__OnChangedView;
			this.gridEXExporter1.GridEX = this.grdList;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0006CA89 File Offset: 0x0006AC89
		private void txtdrug__OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc)
		{
			this.id_thuockho = id_thuockho;
			this._allowDrugChanged = false;
			this.txtDrug_ID.Text = ID;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0006CAA7 File Offset: 0x0006ACA7
		private void txtdrug__OnChangedView(bool gridview)
		{
			PropertyLib._AppProperties.GridView = gridview;
			PropertyLib.SaveProperty(PropertyLib._AppProperties);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0006CAC4 File Offset: 0x0006ACC4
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

		// Token: 0x06000365 RID: 869 RVA: 0x0006CB58 File Offset: 0x0006AD58
		private void frm_baocao_benhnhan_linhthuoc_Load(object sender, EventArgs e)
		{
			this.AutocompleteThuoc();
			if (this.kieuthuoc_vt == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_danhsachBenhnhan_linhthuoc");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_danhsachBenhnhan_linhvt");
			}
			DataBinding.BindDataCombobox(this.cboDoiTuong, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Chọn đối tượng---", false);
			DataBinding.BindDataCombobox(this.cboStock, (this.kieuthuoc_vt == "THUOC") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
			{
				"TATCA",
				"NGOAITRU"
			}), TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn kho ---", false);
			this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0006CC34 File Offset: 0x0006AE34
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0006CC40 File Offset: 0x0006AE40
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			DataTable dataTable = BAOCAO_THUOC.ThuocBaocaoTinhhinhBenhnhanlinhthuoc(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), new int?(Utility.Int32Dbnull(this.cboStock.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.cboDoiTuong.SelectedValue, "-1")), Utility.Int32Dbnull(this.txtDrug_ID.Text, -1));
			Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, false, true, "1=1", "");
			GridEXColumn column = this.grdList.RootTable.Columns["THANH_TIEN"];
			decimal num = Utility.DecimaltoDbnull(this.grdList.GetTotal(column, Janus.Windows.GridEX.AggregateFunction.Sum));
			THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_baocao_danhsachBenhnhan_linhthuoc");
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
					string text2 = (this.kieuthuoc_vt == "THUOC") ? "thuoc_baocao_danhsachBenhnhan_linhthuoc" : "vt_baocao_danhsachBenhnhan_linhvt";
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

		// Token: 0x06000368 RID: 872 RVA: 0x0006D074 File Offset: 0x0006B274
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0006D0A8 File Offset: 0x0006B2A8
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

		// Token: 0x0600036A RID: 874 RVA: 0x0006D1C8 File Offset: 0x0006B3C8
		private void frm_baocao_benhnhan_linhthuoc_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x04000613 RID: 1555
		private bool hasLoaded = false;

		// Token: 0x04000614 RID: 1556
		private string kieuthuoc_vt = "THUOC";

		// Token: 0x04000615 RID: 1557
		private int id_thuockho = -1;

		// Token: 0x04000616 RID: 1558
		private bool _allowDrugChanged;

		// Token: 0x04000617 RID: 1559
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x04000618 RID: 1560
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
