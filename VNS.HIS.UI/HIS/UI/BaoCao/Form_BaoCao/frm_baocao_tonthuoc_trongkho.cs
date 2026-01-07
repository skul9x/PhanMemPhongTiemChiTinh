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
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000031 RID: 49
	public partial class frm_baocao_tonthuoc_trongkho : Form
	{
		// Token: 0x06000321 RID: 801 RVA: 0x00064100 File Offset: 0x00062300
		public frm_baocao_tonthuoc_trongkho(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.chkInbienbankiemke.CheckedChanged += this.chkInbienbankiemke_CheckedChanged;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00064180 File Offset: 0x00062380
		private void chkInbienbankiemke_CheckedChanged(object sender, EventArgs e)
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				if (!this.chkInbienbankiemke.Checked)
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocaothuocton_theokho");
				}
				else
				{
					this.baocaO_TIEUDE1.Init("thuoc_bienban_kiemkethuoc");
				}
			}
			else if (!this.chkInbienbankiemke.Checked)
			{
				this.baocaO_TIEUDE1.Init("vt_baocaovtton_theokho");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_bienban_kiemkevt");
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00064214 File Offset: 0x00062414
		private void frm_baocao_tonthuoc_trongkho_Load(object sender, EventArgs e)
		{
			if (this.KIEU_THUOC_VT.Contains("THUOC"))
			{
				this.dt_KhoThuoc = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA();
				this.baocaO_TIEUDE1.Init("thuoc_baocaothuocton_theokho");
			}
			else
			{
				this.dt_KhoThuoc = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA();
				this.baocaO_TIEUDE1.Init("vt_baocaovtton_theokho");
			}
			this.cboKhoThuoc.DropDownDataSource = this.dt_KhoThuoc;
			this.cboKhoThuoc.DropDownDataMember = TDmucKho.Columns.IdKho;
			this.cboKhoThuoc.DropDownDisplayMember = TDmucKho.Columns.TenKho;
			this.cboKhoThuoc.DropDownValueMember = TDmucKho.Columns.IdKho;
			this.AutocompleteLoaithuoc();
			this.AutocompleteThuoc();
		}

		// Token: 0x06000324 RID: 804 RVA: 0x000642CC File Offset: 0x000624CC
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = new Select().From(DmucLoaithuoc.Schema).ExecuteDataSet().Tables[0];
			this.txtLoaithuoc.Init(dataTable, new List<string>
			{
				DmucLoaithuoc.Columns.IdLoaithuoc,
				DmucLoaithuoc.Columns.MaLoaithuoc,
				DmucLoaithuoc.Columns.TenLoaithuoc
			});
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00064334 File Offset: 0x00062534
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
			catch
			{
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000643B0 File Offset: 0x000625B0
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000643F4 File Offset: 0x000625F4
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			try
			{
				if (!string.IsNullOrEmpty(this.cboKhoThuoc.Text))
				{
					string[] array = (from chk in this.cboKhoThuoc.CheckedValues.AsEnumerable<object>()
					let x = Utility.sDbnull(chk)
					select x).ToArray<string>();
					if (array.Any<string>())
					{
						this.chuoiIDKhoThuoc = string.Join(",", array);
					}
				}
				short value;
				if (this.radTatCa.Checked)
				{
					value = -1;
				}
				else if (this.radChuaHetHan.Checked)
				{
					value = 0;
				}
				else if (this.radDaHetHan.Checked)
				{
					value = 1;
				}
				else
				{
					value = -1;
				}
				DataTable dataTable = BAOCAO_THUOC.ThuocBaocaoSoluongtonthuoctheokho(this.chuoiIDKhoThuoc, new int?(Utility.Int32Dbnull(this.txtDrugID.Text, -1)), Utility.Int32Dbnull(this.txtLoaithuoc.MyID, -1), new short?(value), this.KIEU_THUOC_VT);
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_baocaothuocton_theokho.xml");
				Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, false, true, "1=1", "");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					Utility.AddColumToDataTable(ref dataTable, "STT", typeof(int));
					int num = 1;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["STT"] = num;
						num++;
					}
					dataTable.AcceptChanges();
					Utility.UpdateLogotoDatatable(ref dataTable);
					string pVal = string.Format("Thuộc kho :{0} - Thuốc: {1}", string.IsNullOrEmpty(this.cboKhoThuoc.Text) ? "Tất cả" : this.cboKhoThuoc.Text, string.IsNullOrEmpty(this.txtthuoc.Text) ? "Tất cả" : this.txtthuoc.Text);
					string text = globalVariables.gv_strTenNhanvien;
					string text2 = "";
					string path = "";
					string text3 = this.chkInbienbankiemke.Checked ? "vt_bienban_kiemkevt" : "vt_baocaovtton_theokho";
					if (this.KIEU_THUOC_VT == "THUOC")
					{
						text3 = (this.chkInbienbankiemke.Checked ? "thuoc_bienban_kiemkethuoc" : "thuoc_baocaothuocton_theokho");
					}
					ReportDocument report = Utility.GetReport(text3, ref text2, ref path);
					if (report != null)
					{
						if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
						{
							text = globalVariables.UserName;
						}
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.baocaO_TIEUDE1.TIEUDE, report, true, dataTable.Rows.Count > 0);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = text3;
						Utility.SetParameterValue(report, "ReportCondition", pVal);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "ReportTitle", this.baocaO_TIEUDE1.TIEUDE);
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "DayOfWarning", this.nmrSongay.Value);
						Utility.SetParameterValue(report, "ngay_in", this.dtNgayInPhieu.Value.ToString("dd/MM/yyyy"));
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00064888 File Offset: 0x00062A88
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
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00064990 File Offset: 0x00062B90
		private void frm_baocao_tonthuoc_trongkho_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if ((e.Control && e.KeyCode == Keys.P) || e.KeyCode == Keys.F4)
			{
				this.cmdInPhieuXN.PerformClick();
			}
			if ((e.Control && e.KeyCode == Keys.E) || e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
		}

		// Token: 0x0400058C RID: 1420
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400058D RID: 1421
		private AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();

		// Token: 0x0400058E RID: 1422
		private int _drugID = 0;

		// Token: 0x0400058F RID: 1423
		private string chuoiIDKhoThuoc = "-1";

		// Token: 0x04000590 RID: 1424
		private DataTable dt_KhoThuoc = new DataTable();
	}
}
