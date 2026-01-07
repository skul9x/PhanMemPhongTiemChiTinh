using System;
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
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200001D RID: 29
	public partial class fm_baocaodoanhthutienkham : Form
	{
		// Token: 0x0600019B RID: 411 RVA: 0x00030910 File Offset: 0x0002EB10
		public fm_baocaodoanhthutienkham()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600019C RID: 412 RVA: 0x000309CC File Offset: 0x0002EBCC
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
			this.chkChitiet.CheckedChanged += this.chkChitiet_CheckedChanged;
			this.ShowGrid();
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00030A4F File Offset: 0x0002EC4F
		private void chkChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00030A5C File Offset: 0x0002EC5C
		private void ShowGrid()
		{
			if (this.chkChitiet.Checked)
			{
				this.grdChitiet.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thutien_tiemchung_chitiet");
			}
			else
			{
				this.grdList.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thutien_tiemchung_tonghop");
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00030AE8 File Offset: 0x0002ECE8
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				DataBinding.BindDataCombobox(this.cboNhanvien, THU_VIEN_CHUNG.LaydanhsachThunganvien(), DmucNhanvien.Columns.UserName, DmucNhanvien.Columns.TenNhanvien, "Chọn nhân viên thu ngân", true);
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

		// Token: 0x060001A0 RID: 416 RVA: 0x00030BE4 File Offset: 0x0002EDE4
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00030C18 File Offset: 0x0002EE18
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060001A2 RID: 418 RVA: 0x00030C7D File Offset: 0x0002EE7D
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00030C88 File Offset: 0x0002EE88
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

		// Token: 0x060001A4 RID: 420 RVA: 0x00030D58 File Offset: 0x0002EF58
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			if (this.chkChitiet.Checked)
			{
				this._dtData = BAOCAO_NGOAITRU.BaocaoThutienkhamChitiet(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.sDbnull(this.cboNhanvien.SelectedValue, -1), Utility.Int16Dbnull(this.cboLoaidichvu.SelectedValue, -1), Utility.sDbnull(this.cboKhoa.SelectedValue, -1));
				THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_thutien_tiemchung_chitiet.xml");
				Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._dtData, false, true, "1=1", "");
				GridEXColumn column = this.grdChitiet.RootTable.Columns["Thanh_Tien"];
				this.tong_tien = Utility.Int32Dbnull(this.grdChitiet.GetTotal(column, AggregateFunction.Sum));
			}
			else
			{
				this._dtData = BAOCAO_NGOAITRU.BaocaoThutienkhamTonghop(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.sDbnull(this.cboNhanvien.SelectedValue, -1), Utility.Int16Dbnull(this.cboLoaidichvu.SelectedValue, -1), Utility.sDbnull(this.cboKhoa.SelectedValue, -1));
				THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_thutien_tiemchung_tonghop.xml");
				Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, false, true, "1=1", "");
				GridEXColumn column = this.grdList.RootTable.Columns["Thanh_Tien"];
				this.tong_tien = Utility.Int32Dbnull(this.grdList.GetTotal(column, AggregateFunction.Sum));
			}
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				Utility.UpdateLogotoDatatable(ref this._dtData);
				string val = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Nhân viên :{3}", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
					(this.cboNhanvien.SelectedIndex > 0) ? Utility.sDbnull(this.cboNhanvien.Text) : "Tất cả"
				});
				ReportDocument report = Utility.GetReport(this.chkChitiet.Checked ? "baocao_thutien_tiemchung_chitiet" : "baocao_thutien_tiemchung_tonghop", ref this.tieude, ref this.reportname);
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
						frmPrintPreview.mv_sReportCode = (this.chkChitiet.Checked ? "baocao_thutien_tiemchung_chitiet" : "baocao_thutien_tiemchung_tonghop");
						report.SetParameterValue("StaffName", val2);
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
					}
				}
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0003120C File Offset: 0x0002F40C
		private void cboKhoa_ThucHien_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0003120F File Offset: 0x0002F40F
		private void label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0400029D RID: 669
		public DataTable _dtData = new DataTable();

		// Token: 0x0400029E RID: 670
		private bool m_blnhasLoaded = false;

		// Token: 0x0400029F RID: 671
		private string tieude = "";

		// Token: 0x040002A0 RID: 672
		private string reportname = "";

		// Token: 0x040002A1 RID: 673
		private decimal tong_tien = 0m;

		// Token: 0x040002A2 RID: 674
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040002A3 RID: 675
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
