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
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000059 RID: 89
	public partial class frm_thongketheoma_ICD10 : Form
	{
		// Token: 0x060005BD RID: 1469 RVA: 0x000C23D4 File Offset: 0x000C05D4
		public frm_thongketheoma_ICD10()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x000C2480 File Offset: 0x000C0680
		private void Initevents()
		{
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
			this.chkChitiet.CheckedChanged += this.chkChitiet_CheckedChanged;
			this.ShowGrid();
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x000C24F0 File Offset: 0x000C06F0
		private void chkChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x000C24FC File Offset: 0x000C06FC
		private void ShowGrid()
		{
			if (this.chkChitiet.Checked)
			{
				this.grdChitiet.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thongketheomabenh_icd10_chitiet");
			}
			else
			{
				this.grdList.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thongketheomabenh_icd10_tonghop");
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x000C2588 File Offset: 0x000C0788
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				this.AutocompleICD10();
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cboKhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Count<DataRow>() > 0)
				{
					this.cboKhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x000C26E4 File Offset: 0x000C08E4
		private void AutocompleICD10()
		{
			DataTable dataTable = new Select(new string[]
			{
				DmucBenh.Columns.IdBenh,
				DmucBenh.Columns.MaBenh,
				DmucBenh.Columns.TenBenh
			}).From(DmucBenh.Schema).ExecuteDataSet().Tables[0];
			this.txtMaBenhICD10.Init(dataTable, new List<string>
			{
				DmucBenh.Columns.IdBenh,
				DmucBenh.Columns.MaBenh,
				DmucBenh.Columns.TenBenh
			});
			try
			{
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucBenh.Columns.TenBenh].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucBenh.Columns.TenBenh].ToString().Trim());
						string text2 = dataRow[DmucBenh.Columns.MaBenh].ToString().Trim();
						string[] array = text.ToLower().Split(new char[]
						{
							' '
						});
						string text3 = "";
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text3 = text3 + text4 + " ";
							}
						}
						text2 += text3;
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text2 += text4.Substring(0, 1);
							}
						}
						dataRow["ShortCut"] = text2;
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
				select string.Concat(new object[]
				{
					p[DmucBenh.Columns.IdBenh],
					"#",
					Utility.sDbnull(p[DmucBenh.Columns.MaBenh], ""),
					"@",
					p.Field(DmucBenh.Columns.TenBenh),
					"@",
					p.Field("shortcut")
				});
				autoCompleteList = source.ToList<string>();
				this.txtMaBenhICD10.AutoCompleteList = autoCompleteList;
				this.txtMaBenhICD10.TextAlign = HorizontalAlignment.Center;
				this.txtMaBenhICD10.CaseSensitive = false;
				this.txtMaBenhICD10.MinTypedCharacters = 1;
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x000C2A40 File Offset: 0x000C0C40
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x000C2A74 File Offset: 0x000C0C74
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000C2A80 File Offset: 0x000C0C80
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

		// Token: 0x060005C6 RID: 1478 RVA: 0x000C2B50 File Offset: 0x000C0D50
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._dtData = new DataTable();
			if (this.chkChitiet.Checked)
			{
				this._dtData = BAOCAO_NGOAITRU.BaoCaoThongkeTheoMaBenhICD10ChiTiet(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, ""), Utility.sDbnull(this.cboKhoa.SelectedValue, ""), Utility.sDbnull(this.txtListICD.Text, ""));
				THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_thongketheomabenh_icd10_chitiet.xml");
				Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._dtData, false, true, "1=1", "");
			}
			else
			{
				this._dtData = BAOCAO_NGOAITRU.BaoCaoThongkeTheoMaBenhICD10TongHop(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, ""), Utility.sDbnull(this.cboKhoa.SelectedValue, ""), Utility.sDbnull(this.txtListICD.Text, ""));
				THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_thongketheomabenh_icd10_tonghop.xml");
				Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, false, true, "1=1", "");
			}
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				Utility.UpdateLogotoDatatable(ref this._dtData);
				string val = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Khoa KCB :{3} - Người tiếp đón: {4}", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
					(this.cboKhoa.SelectedIndex > 0) ? Utility.sDbnull(this.cboKhoa.Text) : "Tất cả",
					(this.txtMaBenhICD10.MyCode == "-1") ? "Tất cả" : this.txtMaBenhICD10.Text
				});
				ReportDocument report = Utility.GetReport(this.chkChitiet.Checked ? "baocao_thongketheomabenh_icd10_chitiet" : "baocao_thongketheomabenh_icd10_tonghop", ref this.tieude, ref this.reportname);
				if (report != null)
				{
					string val2 = globalVariables.gv_strTenNhanvien;
					if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
					{
						val2 = globalVariables.UserName;
					}
					try
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, this._dtData.Rows.Count > 0);
						report.SetDataSource(this._dtData);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = (this.chkChitiet.Checked ? "baocao_thongketheomabenh_icd10_chitiet" : "baocao_thongketheomabenh_icd10_tonghop");
						report.SetParameterValue("StaffName", val2);
						report.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
						report.SetParameterValue("BranchName", globalVariables.Branch_Name);
						report.SetParameterValue("Address", globalVariables.Branch_Address);
						report.SetParameterValue("Phone", globalVariables.Branch_Phone);
						report.SetParameterValue("FromDateToDate", val);
						report.SetParameterValue("sTitleReport", this.tieude);
						report.SetParameterValue("sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						report.SetParameterValue("BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
					catch (Exception ex)
					{
						Utility.ShowMsg("Lỗi:" + ex.Message);
					}
				}
			}
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000C2FC0 File Offset: 0x000C11C0
		private void txtMaBenhICD10_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdAdd.PerformClick();
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x000C2FF0 File Offset: 0x000C11F0
		private void cmdAdd_Click(object sender, EventArgs e)
		{
			if (this._list == null)
			{
				this._list += this.txtMaBenhICD10.MyCode;
				this.txtListICD.Text = Utility.sDbnull(this._list);
			}
			else
			{
				this._list = this._list + "," + this.txtMaBenhICD10.MyCode;
				this.txtListICD.Text = Utility.sDbnull(this._list);
			}
			this.txtMaBenhICD10.Clear();
			this.txtMaBenhICD10.Focus();
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x000C3098 File Offset: 0x000C1298
		private void frm_thongketheoma_ICD10_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F3)
			{
				this.cmdInPhieuXN.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdExportToExcel.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.A)
			{
				this.cmdAdd.PerformClick();
			}
		}

		// Token: 0x04000A3D RID: 2621
		public DataTable _dtData = new DataTable();

		// Token: 0x04000A3E RID: 2622
		private string _list;

		// Token: 0x04000A3F RID: 2623
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x04000A40 RID: 2624
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x04000A41 RID: 2625
		private string reportname = "";

		// Token: 0x04000A42 RID: 2626
		private string tieude = "";
	}
}
