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
	// Token: 0x02000014 RID: 20
	public partial class frm_baocaodoanhthutiemchung_khonglaisuat : Form
	{
		// Token: 0x06000115 RID: 277 RVA: 0x0001CC8C File Offset: 0x0001AE8C
		public frm_baocaodoanhthutiemchung_khonglaisuat(string sThamso)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.thamso = sThamso;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0001CD5C File Offset: 0x0001AF5C
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
			this.chkChitiet.CheckedChanged += this.chkChitiet_CheckedChanged;
			this.ShowGrid();
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0001CDDF File Offset: 0x0001AFDF
		private void chkChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0001CDEC File Offset: 0x0001AFEC
		private void ShowGrid()
		{
			if (this.chkChitiet.Checked)
			{
				this.grdChitiet.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thutien_tiemchung_chitiet_khonglaisuat");
			}
			else
			{
				this.grdList.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thutien_tiemchung_tonghop_khonglaisuat");
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0001CE78 File Offset: 0x0001B078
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

		// Token: 0x0600011A RID: 282 RVA: 0x0001CF74 File Offset: 0x0001B174
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0001CFA8 File Offset: 0x0001B1A8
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

		// Token: 0x0600011C RID: 284 RVA: 0x0001D00D File Offset: 0x0001B20D
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0001D018 File Offset: 0x0001B218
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

		// Token: 0x0600011E RID: 286 RVA: 0x0001D0FC File Offset: 0x0001B2FC
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			string kieutimkiem = "-1";
			if (this.chktienkham.Checked && !this.chktientiem.Checked && !this.chktienvacxin.Checked && !this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "1";
			}
			if (this.chktienkham.Checked && this.chktientiem.Checked && !this.chktienvacxin.Checked && !this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "1,11";
			}
			if (!this.chktienkham.Checked && this.chktientiem.Checked && !this.chktienvacxin.Checked && !this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "11";
			}
			if (this.chktienkham.Checked && !this.chktientiem.Checked && this.chktienvacxin.Checked && !this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "1,3";
			}
			if (!this.chktienkham.Checked && this.chktientiem.Checked && this.chktienvacxin.Checked && !this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "11,3";
			}
			if (!this.chktienkham.Checked && this.chktientiem.Checked && this.chktienvacxin.Checked && !this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "11,3";
			}
			if (this.chktienkham.Checked && this.chktientiem.Checked && this.chktienvacxin.Checked && !this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "11,3,1";
			}
			if (!this.chktienkham.Checked && this.chktientiem.Checked && this.chktienvacxin.Checked && this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "11,3,2";
			}
			if (!this.chktienkham.Checked && !this.chktientiem.Checked && this.chktienvacxin.Checked && this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "3,2";
			}
			if (!this.chktienkham.Checked && !this.chktientiem.Checked && !this.chktienvacxin.Checked && this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "2";
			}
			if (!this.chktienkham.Checked && this.chktientiem.Checked && !this.chktienvacxin.Checked && this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "11,2";
			}
			if (!this.chktienkham.Checked && this.chktientiem.Checked && !this.chktienvacxin.Checked && this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "11,2";
			}
			if (this.chktienkham.Checked && !this.chktientiem.Checked && !this.chktienvacxin.Checked && this.chktienxetnghiem.Checked)
			{
				kieutimkiem = "1,2";
			}
			if (this.chkChitiet.Checked)
			{
				this._dtData = BAOCAO_NGOAITRU.BaocaoThutientiemchungchitiet(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.sDbnull(this.cboNhanvien.SelectedValue, -1), Utility.sDbnull(this.cboLoaidichvu.SelectedValue, ""), Utility.sDbnull(this.thamso, ""), Utility.sDbnull(this.cboKhoa.SelectedValue, -1), kieutimkiem);
				THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_thutien_tiemchung_chitiet_khonglaisuat.xml");
				Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._dtData, false, true, "1=1", "");
				GridEXColumn column = this.grdChitiet.RootTable.Columns["Thanh_Tien"];
				this.tong_tien = Utility.Int32Dbnull(this.grdChitiet.GetTotal(column, AggregateFunction.Sum));
			}
			else
			{
				this._dtData = BAOCAO_NGOAITRU.BaocaoThutientiemchungtonghop(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.sDbnull(this.cboNhanvien.SelectedValue, -1), Utility.Int16Dbnull(this.cboLoaidichvu.SelectedValue, -1), Utility.sDbnull(this.thamso, ""), Utility.sDbnull(this.cboKhoa.SelectedValue, -1));
				THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_thutien_tiemchung_tonghop_khonglaisuat.xml");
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
				if (!this.chktienkham.Checked && !this.chktientiem.Checked && this.chktienvacxin.Checked)
				{
				}
				Utility.UpdateLogotoDatatable(ref this._dtData);
				string val = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Nhân viên :{3} - Phương thức thanh toán: {4}", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
					(this.cboNhanvien.SelectedIndex > 0) ? Utility.sDbnull(this.cboNhanvien.Text) : "Tất cả",
					(this.cboLoaidichvu.SelectedIndex > 0) ? Utility.sDbnull(this.cboLoaidichvu.Text) : "Tất cả"
				});
				ReportDocument report = Utility.GetReport(this.chkChitiet.Checked ? "baocao_thutien_tiemchung_chitiet_khonglaisuat" : "baocao_thutien_tiemchung_tonghop_khonglaisuat", ref this.tieude, ref this.reportname);
				if (report != null)
				{
					THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_thutien_tiemchung_chitiet_khonglaisuat.XML");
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
						frmPrintPreview.mv_sReportCode = (this.chkChitiet.Checked ? "baocao_thutien_tiemchung_chitiet_khonglaisuat" : "baocao_thutien_tiemchung_tonghop_khonglaisuat");
						report.SetParameterValue("StaffName", val2);
						report.SetParameterValue("BranchName", globalVariables.Branch_Name);
						report.SetParameterValue("Address", globalVariables.Branch_Address);
						report.SetParameterValue("Phone", globalVariables.Branch_Phone);
						report.SetParameterValue("FromDateToDate", val);
						report.SetParameterValue("sTitleReport", this.tieude);
						report.SetParameterValue("sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						report.SetParameterValue("BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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

		// Token: 0x0400013A RID: 314
		public DataTable _dtData = new DataTable();

		// Token: 0x0400013B RID: 315
		private bool m_blnhasLoaded = false;

		// Token: 0x0400013C RID: 316
		private string tieude = "";

		// Token: 0x0400013D RID: 317
		private string reportname = "";

		// Token: 0x0400013E RID: 318
		private decimal tong_tien = 0m;

		// Token: 0x0400013F RID: 319
		private string thamso = "";

		// Token: 0x04000140 RID: 320
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x04000141 RID: 321
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
