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
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;
using VNS.UCs;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000115 RID: 277
	public partial class frm_baocao_banthuoc_chitiet : Form
	{
		// Token: 0x06001D17 RID: 7447 RVA: 0x0038CD1C File Offset: 0x0038AF1C
		public frm_baocao_banthuoc_chitiet(string kieuthuoc_vt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.kieuthuoc_vt = kieuthuoc_vt;
			this.baocaO_TIEUDE1.Init();
			this.cmdExit.Click += this.cmdExit_Click;
			this.Text = this.baocaO_TIEUDE1.txtTieuDe.Text;
			base.Load += this.frm_baocao_banthuoc_chitiet_Load;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
			this.cmdInPhieuXN.Click += this.cmdInPhieuXN_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			base.KeyDown += this.frm_baocao_banthuoc_chitiet_KeyDown;
			this.gridEXExporter1.GridEX = this.grdList;
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x0038CE80 File Offset: 0x0038B080
		private void frm_baocao_banthuoc_chitiet_Load(object sender, EventArgs e)
		{
			if (this.kieuthuoc_vt == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("quaythuoc_banthuoc_chitiet");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_chitiet_vtcapphat_benhnhan");
			}
			DataBinding.BindDataCombobox(this.cboDoiTuong, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Chọn đối tượng---", false);
			DataBinding.BindDataCombobox(this.cboStock, (this.kieuthuoc_vt == "THUOC") ? CommonLoadDuoc.LAYTHONGTIN_QUAYTHUOC() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
			{
				"TATCA",
				"NGOAITRU"
			}), TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn kho ---", false);
			this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
			this.Napcauhinh();
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x0038CF5C File Offset: 0x0038B15C
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x0038CF68 File Offset: 0x0038B168
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			DataTable dataTable = Quaythuoc.QuaythuocBaoCaobanthuocchitiet(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), new int?(Utility.Int32Dbnull(this.cboStock.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.cboDoiTuong.SelectedValue, "-1")), new int?(this.chkThongketheongaychot.Checked ? 1 : 0), this.kieuthuoc_vt);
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
				string pVal = string.Format("Từ ngày {0} đến {1}- Đối tượng {2} - Thuộc kho :{3}", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoiTuong.SelectedIndex > 0) ? Utility.sDbnull(this.cboDoiTuong.Text) : "Tất cả",
					(this.cboStock.SelectedIndex > 0) ? Utility.sDbnull(this.cboStock.Text) : "Tất cả"
				});
				string pVal2 = globalVariables.gv_strTenNhanvien;
				THU_VIEN_CHUNG.CreateXML(dataTable, "quaythuoc_banthuoc_chitiet.xml");
				if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
				{
					pVal2 = globalVariables.UserName;
				}
				try
				{
					string pVal3 = "";
					string path = "";
					string text = (this.kieuthuoc_vt == "THUOC") ? "quaythuoc_banthuoc_chitiet" : "vt_baocao_chitiet_vtcapphat_benhnhan";
					ReportDocument report = Utility.GetReport(text, ref pVal3, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.baocaO_TIEUDE1.txtTieuDe.Text, report, true, dataTable.Rows.Count > 0);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = text;
						Utility.SetParameterValue(report, "StaffName", pVal2);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "FromDateToDate", pVal);
						Utility.SetParameterValue(report, "sTitleReport", pVal3);
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "Deparment_Name", globalVariables.KhoaDuoc);
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INGIAYXINNOP_TIENTHUOC", "0", false) == "1")
						{
							string pVal4 = "";
							string path2 = "";
							string text2 = (this.kieuthuoc_vt == "THUOC") ? "quaythuoc_baocao_giayxinnop_tienthuoc" : "vt_baocao_chitiet_vtcapphat_benhnhan";
							ReportDocument report2 = Utility.GetReport(text2, ref pVal4, ref path2);
							if (report2 != null)
							{
								frmPrintPreview frmPrintPreview2 = new frmPrintPreview(this.baocaO_TIEUDE1.txtTieuDe.Text, report2, true, dataTable.Rows.Count > 0);
								report2.SetDataSource(dataTable);
								frmPrintPreview2.mv_sReportFileName = Path.GetFileName(path2);
								frmPrintPreview2.mv_sReportCode = text2;
								Utility.SetParameterValue(report2, "StaffName", pVal2);
								Utility.SetParameterValue(report2, "BranchName", globalVariables.Branch_Name);
								Utility.SetParameterValue(report2, "Address", globalVariables.Branch_Address);
								Utility.SetParameterValue(report2, "Phone", globalVariables.Branch_Phone);
								Utility.SetParameterValue(report2, "FromDateToDate", pVal);
								Utility.SetParameterValue(report2, "sTitleReport", pVal4);
								Utility.SetParameterValue(report2, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
								Utility.SetParameterValue(report2, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
								Utility.SetParameterValue(report2, "Deparment_Name", globalVariables.KhoaDuoc);
								Utility.SetParameterValue(report2, "txtTrinhky", Utility.getTrinhky(frmPrintPreview2.mv_sReportFileName, globalVariables.SysDate));
								frmPrintPreview2.crptViewer.ReportSource = report2;
								frmPrintPreview2.ShowDialog();
							}
						}
					}
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
			}
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x0038D50C File Offset: 0x0038B70C
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x0038D540 File Offset: 0x0038B740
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
					this.saveFileDialog1.FileName = string.Format("{0}.xls", this.baocaO_TIEUDE1.txtTieuDe.Text);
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

		// Token: 0x06001D1D RID: 7453 RVA: 0x0038D650 File Offset: 0x0038B850
		private void frm_baocao_banthuoc_chitiet_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06001D1E RID: 7454 RVA: 0x0038D6B5 File Offset: 0x0038B8B5
		private void cmdInPhieuXN_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x0038D6B8 File Offset: 0x0038B8B8
		private void chkNgayChot_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.hasLoaded)
				{
					using (StreamWriter streamWriter = new StreamWriter(this.strSaveandprintPath))
					{
						streamWriter.WriteLine(this.chkThongketheongaychot.Checked ? "1" : "0");
						streamWriter.Flush();
						streamWriter.Close();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
			}
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x0038D760 File Offset: 0x0038B960
		private void Napcauhinh()
		{
			try
			{
				Utility.CreateFolder(this.strSaveandprintPath);
				using (StreamReader streamReader = new StreamReader(this.strSaveandprintPath))
				{
					this.chkThongketheongaychot.Checked = (streamReader.ReadLine().Trim() == "1");
					streamReader.BaseStream.Flush();
					streamReader.Close();
				}
			}
			catch
			{
			}
			finally
			{
				this.hasLoaded = true;
			}
		}

		// Token: 0x04002F72 RID: 12146
		private readonly string kieuthuoc_vt = "THUOC";

		// Token: 0x04002F73 RID: 12147
		private readonly string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\ThongkethuoccapphatBN.txt";

		// Token: 0x04002F74 RID: 12148
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x04002F75 RID: 12149
		private bool hasLoaded;

		// Token: 0x04002F76 RID: 12150
		private DataTable m_dtKhoathucHien = new DataTable();
	}
}
