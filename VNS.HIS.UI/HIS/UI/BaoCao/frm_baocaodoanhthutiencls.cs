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
	// Token: 0x02000016 RID: 22
	public partial class frm_baocaodoanhthutiencls : Form
	{
		// Token: 0x0600012F RID: 303 RVA: 0x00021734 File Offset: 0x0001F934
		public frm_baocaodoanhthutiencls()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000217F0 File Offset: 0x0001F9F0
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
			this.chkChitiet.CheckedChanged += this.chkChitiet_CheckedChanged;
			this.ShowGrid();
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00021873 File Offset: 0x0001FA73
		private void chkChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00021880 File Offset: 0x0001FA80
		private void ShowGrid()
		{
			if (this.chkChitiet.Checked)
			{
				this.grdChitiet.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thutienkham_chitiet");
			}
			else
			{
				this.grdList.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thutienkham_tonghop");
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0002190C File Offset: 0x0001FB0C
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

		// Token: 0x06000134 RID: 308 RVA: 0x00021A08 File Offset: 0x0001FC08
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00021A3C File Offset: 0x0001FC3C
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

		// Token: 0x06000136 RID: 310 RVA: 0x00021AA1 File Offset: 0x0001FCA1
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00021AAC File Offset: 0x0001FCAC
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
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00021B90 File Offset: 0x0001FD90
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			if (this.chkChitiet.Checked)
			{
				this._dtData = BAOCAO_NGOAITRU.BaocaoThutienkhamChitiet(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.sDbnull(this.cboNhanvien.SelectedValue, -1), Utility.Int16Dbnull(this.cboLoaidichvu.SelectedValue, -1), Utility.sDbnull(this.cboKhoa.SelectedValue, -1));
				Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._dtData, false, true, "1=1", "");
				GridEXColumn column = this.grdChitiet.RootTable.Columns["Thanh_Tien"];
				this.tong_tien = Utility.Int32Dbnull(this.grdChitiet.GetTotal(column, AggregateFunction.Sum));
			}
			else
			{
				this._dtData = BAOCAO_NGOAITRU.BaocaoThutienkhamTonghop(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.sDbnull(this.cboNhanvien.SelectedValue, -1), Utility.Int16Dbnull(this.cboLoaidichvu.SelectedValue, -1), Utility.sDbnull(this.cboKhoa.SelectedValue, -1));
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
				ReportDocument report = Utility.GetReport(this.chkChitiet.Checked ? "baocao_thutienkham_chitiet" : "baocao_thutienkham_tonghop", ref this.tieude, ref this.reportname);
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
						frmPrintPreview.mv_sReportCode = Path.GetFileName(this.reportname);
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
						Utility.ShowMsg("Lỗi:" + ex.Message);
					}
				}
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0002200C File Offset: 0x0002020C
		private void cboKhoa_ThucHien_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0002200F File Offset: 0x0002020F
		private void label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0400018A RID: 394
		public DataTable _dtData = new DataTable();

		// Token: 0x0400018B RID: 395
		private bool m_blnhasLoaded = false;

		// Token: 0x0400018C RID: 396
		private string tieude = "";

		// Token: 0x0400018D RID: 397
		private string reportname = "";

		// Token: 0x0400018E RID: 398
		private decimal tong_tien = 0m;

		// Token: 0x0400018F RID: 399
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x04000190 RID: 400
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
