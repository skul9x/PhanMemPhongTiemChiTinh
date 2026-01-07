using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using C1.C1Excel;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000021 RID: 33
	public partial class frm_baocao_tonghopthuoc_hangngay : Form
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x00039A24 File Offset: 0x00037C24
		public frm_baocao_tonghopthuoc_hangngay(string kieuthuoc_vt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.kieuthuoc_vt = kieuthuoc_vt;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocao_tonghopthuoc_hangngay_Load;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
			this.cmdInPhieuXN.Click += this.cmdInPhieuXN_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			base.KeyDown += this.frm_baocao_tonghopthuoc_hangngay_KeyDown;
			this.gridEXExporter1.GridEX = this.grdList;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00039B78 File Offset: 0x00037D78
		private void frm_baocao_tonghopthuoc_hangngay_Load(object sender, EventArgs e)
		{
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

		// Token: 0x060001D8 RID: 472 RVA: 0x00039C4D File Offset: 0x00037E4D
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00039C58 File Offset: 0x00037E58
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			DataTable dataTable = BAOCAO_THUOC.ThuocBaocaoTinhhinhBenhnhanlinhthuoc(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), new int?(Utility.Int32Dbnull(this.cboStock.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.cboDoiTuong.SelectedValue, "-1")), -1);
			Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, false, true, "1=1", "");
			GridEXColumn column = this.grdList.RootTable.Columns["THANH_TIEN"];
			decimal num = Utility.DecimaltoDbnull(this.grdList.GetTotal(column, AggregateFunction.Sum));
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
				}
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0003A060 File Offset: 0x00038260
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0003A094 File Offset: 0x00038294
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				try
				{
					this._dtData = SPs.ThuocSotonghopthuocHangngay(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboStock.SelectedValue, -1)), new int?((int)Utility.Int16Dbnull(this.cboDoiTuong.SelectedValue, -1)), new int?((int)Utility.Int16Dbnull(this.cbotinhtrang.SelectedValue, -1)), "").GetDataSet().Tables[0];
					if (this._dtData.Rows.Count > 0)
					{
						Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
						string pathExcel = Utility.GetPathExcel("thuoc_sotonghop_hangngay");
						C1XLBook c1XLBook = new C1XLBook();
						c1XLBook.Load(pathExcel);
						c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
						XLSheet xlsheet = c1XLBook.Sheets[0];
						DataTable dtData = this._dtData;
						int num = 6;
						int num2 = 0;
						string text = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Tình trạng :{3}", new object[]
						{
							this.dtFromDate.Text,
							this.dtToDate.Text,
							(this.cboDoiTuong.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoiTuong.Text) : "Tất cả",
							(this.cbotinhtrang.SelectedIndex > 0) ? Utility.sDbnull(this.cbotinhtrang.Text) : "Tất cả"
						});
						for (int i = 0; i < dtData.Columns.Count; i++)
						{
							if (Utility.sDbnull(dtData.Columns[i].ColumnName) == "ten_benhnhan")
							{
								xlsheet[5, i].SetValue(Utility.sDbnull("HỌ TÊN NGƯỜI BỆNH"), HamDungChung.styleStringCenter_Bold(c1XLBook));
							}
							xlsheet[5, i].SetValue(Utility.sDbnull(dtData.Columns[i].ColumnName), HamDungChung.styleStringCenter_Bold(c1XLBook));
							if (i >= 2)
							{
								xlsheet[5, i].SetValue(Utility.sDbnull(dtData.Columns[i].ColumnName), HamDungChung.styleStringCenter_Rotate(c1XLBook));
							}
						}
						for (int i = 0; i < dtData.Rows.Count; i++)
						{
							xlsheet[num, num2].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num, num2 + 1].SetValue(Convert.ToString(dtData.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
							for (int j = 2; j < dtData.Columns.Count; j++)
							{
								xlsheet[num, num2 + j].SetValue(Convert.ToString(dtData.Rows[i][dtData.Columns[j].ColumnName]), HamDungChung.styleNumber(c1XLBook));
							}
							num++;
						}
						string str = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
						string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
						if (!Directory.Exists(path))
						{
							Directory.CreateDirectory(path);
						}
						c1XLBook.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\thuoc_sotonghop_hangngay" + str + ".xls");
						Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\thuoc_sotonghop_hangngay" + str + ".xls"));
					}
					else
					{
						Utility.ShowMsg("Không có dữ liệu để báo cáo!");
					}
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi: " + ex.Message);
				}
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0003A500 File Offset: 0x00038700
		private void frm_baocao_tonghopthuoc_hangngay_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060001DD RID: 477 RVA: 0x0003A565 File Offset: 0x00038765
		private void cmdInPhieuXN_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0400033A RID: 826
		private bool hasLoaded = false;

		// Token: 0x0400033B RID: 827
		private string kieuthuoc_vt = "THUOC";

		// Token: 0x0400033C RID: 828
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x0400033D RID: 829
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x0400033E RID: 830
		private DataTable _dtData = new DataTable();

		// Token: 0x0400033F RID: 831
		private string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\ThongkethuoccapphatBN.txt";
	}
}
