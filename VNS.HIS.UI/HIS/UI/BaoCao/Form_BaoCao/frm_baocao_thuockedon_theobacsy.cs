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
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000033 RID: 51
	public partial class frm_baocao_thuockedon_theobacsy : Form
	{
		// Token: 0x06000347 RID: 839 RVA: 0x00068D00 File Offset: 0x00066F00
		public frm_baocao_thuockedon_theobacsy()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocao_thuockedon_theobacsy_Load;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.baocaO_TIEUDE1.Init();
			this.Text = this.baocaO_TIEUDE1.TIEUDE;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
			this.cmdInPhieuXN.Click += this.cmdInPhieuXN_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.gridEXExporter1.GridEX = this.grdList;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00068E54 File Offset: 0x00067054
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00068E98 File Offset: 0x00067098
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._mabschidinh = "-1";
			this._idThuoc = -1;
			if (!string.IsNullOrEmpty(this.cboBacSyChiDinh.Text))
			{
				string[] array = (from chk in this.cboBacSyChiDinh.CheckedValues.AsEnumerable<object>()
				let x = Utility.sDbnull(chk)
				select x).ToArray<string>();
				if (array.Count<string>() > 0)
				{
					this._mabschidinh = string.Join(",", array);
				}
			}
			DataTable dataTable = BAOCAO_THUOC.ThuocBaocaoTinhhinhkedonthuocTheobacsy(new int?(Utility.Int32Dbnull(this.cboStock.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.cboDoiTuong.SelectedValue, -1)), this._mabschidinh, new int?(this._idThuoc), new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.Int16Dbnull(this.cboTrangthai.SelectedValue, -1));
			if (dataTable != null)
			{
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_baocaokedon_theobacsy.xml");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					GridEXColumn column = this.grdList.RootTable.Columns["thanh_tien"];
					decimal num = Utility.DecimaltoDbnull(this.grdList.GetTotal(column, Janus.Windows.GridEX.AggregateFunction.Sum));
					dataTable.AcceptChanges();
					Utility.UpdateLogotoDatatable(ref dataTable);
					Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, false, true, "1=1", "");
					string pVal = string.Format("Từ ngày {0} đến {1}- Đối tượng {2} - Thuộc kho :{3} - Bác sỹ: {4}", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoiTuong.SelectedIndex > 0) ? Utility.sDbnull(this.cboDoiTuong.SelectedValue) : "Tất cả",
						(this.cboStock.SelectedIndex > 0) ? Utility.sDbnull(this.cboStock.Text) : "Tất cả",
						string.IsNullOrEmpty(this.cboBacSyChiDinh.Text) ? "Tất cả" : this.cboBacSyChiDinh.Text
					});
					string pVal2 = globalVariables.gv_strTenNhanvien;
					string text = "";
					string path = "";
					ReportDocument report = Utility.GetReport("thuoc_baocaokedon_theobacsy", ref text, ref path);
					if (report != null)
					{
						if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
						{
							pVal2 = globalVariables.UserName;
						}
						try
						{
							frmPrintPreview frmPrintPreview = new frmPrintPreview(this.baocaO_TIEUDE1.TIEUDE, report, true, dataTable.Rows.Count > 0);
							report.SetDataSource(dataTable);
							frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
							frmPrintPreview.mv_sReportCode = "thuoc_baocaokedon_theobacsy";
							Utility.SetParameterValue(report, "StaffName", pVal2);
							Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
							Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
							Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
							Utility.SetParameterValue(report, "FromDateToDate", pVal);
							Utility.SetParameterValue(report, "sTitleReport", this.baocaO_TIEUDE1.TIEUDE);
							Utility.SetParameterValue(report, "TienBangChu", this._moneyByLetter.sMoneyToLetter(num.ToString()));
							Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
							Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
							Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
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
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00069340 File Offset: 0x00067540
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00069374 File Offset: 0x00067574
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
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00069494 File Offset: 0x00067694
		private void frm_BAOCAO_HUYBIENLAI_TONGHOP_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00069498 File Offset: 0x00067698
		private void frm_baocao_thuockedon_theobacsy_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInPhieuXN.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000694FD File Offset: 0x000676FD
		private void cmdExportToExcel_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00069500 File Offset: 0x00067700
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

		// Token: 0x06000350 RID: 848 RVA: 0x00069594 File Offset: 0x00067794
		private void frm_baocao_thuockedon_theobacsy_Load(object sender, EventArgs e)
		{
			try
			{
				this.baocaO_TIEUDE1.Init();
				this.AutocompleteThuoc();
				DataBinding.BindDataCombobox(this.cboDoiTuong, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Chọn đối tượng---", false);
				DataBinding.BindDataCombobox(this.cboStock, CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA(), TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn kho ---", false);
				DataTable dropDownDataSource = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, -1);
				this.cboBacSyChiDinh.DropDownDataSource = dropDownDataSource;
				this.cboBacSyChiDinh.DropDownDataMember = DmucNhanvien.Columns.IdNhanvien;
				this.cboBacSyChiDinh.DropDownDisplayMember = DmucNhanvien.Columns.TenNhanvien;
				this.cboBacSyChiDinh.DropDownValueMember = DmucNhanvien.Columns.UserName;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x040005D4 RID: 1492
		private AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();

		// Token: 0x040005D5 RID: 1493
		private int _idThuoc = 0;

		// Token: 0x040005D6 RID: 1494
		private string _mabschidinh = "-1";

		// Token: 0x040005D7 RID: 1495
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040005D8 RID: 1496
		private DataTable dt_BacSyChiDinh = new DataTable();

		// Token: 0x040005D9 RID: 1497
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
