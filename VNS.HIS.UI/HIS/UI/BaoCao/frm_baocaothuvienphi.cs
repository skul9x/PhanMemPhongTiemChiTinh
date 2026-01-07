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
	// Token: 0x0200001A RID: 26
	public partial class frm_baocaothuvienphi : Form
	{
		// Token: 0x0600016E RID: 366 RVA: 0x000298AC File Offset: 0x00027AAC
		public frm_baocaothuvienphi()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.cmdExit.Click += this.cmdExit_Click;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00029980 File Offset: 0x00027B80
		private void Initevents()
		{
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocaothuvienphi_Load;
			base.KeyDown += this.frm_baocaothuvienphi_KeyDown;
			this.cmdChotDanhSach.Click += this.cmdChotDanhSach_Click;
			this.cboHoadon.SelectedIndexChanged += this.cboHoadon_SelectedIndexChanged;
			this.chkChitiet.CheckedChanged += this.chkChitiet_CheckedChanged;
			this.ShowGrid();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00029A4C File Offset: 0x00027C4C
		private void cmdChotDanhSach_Click(object sender, EventArgs e)
		{
			ActionResult actionResult = ActionResult.UNKNOW;
			if (this.radoChotMoi.Checked)
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn chốt các bản ghi thanh toán còn sót lại hay không?", "Xác nhận chốt thanh toán", true))
				{
					actionResult = new KCB_THANHTOAN().Chotbaocao(this.dtpNgayChot.Value, this.dtpNgayThanhToan.Value);
				}
			}
			else if (Utility.AcceptQuestion("Bạn có chắc chắn muốn chốt các bản ghi thanh toán còn sót lại hay không?", "Xác nhận chốt thanh toán", true))
			{
				actionResult = new KCB_THANHTOAN().ChotVetbaocao(this.dtpNgayChot.Value, this.dtpNgayThanhToan.Value);
			}
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					Utility.ShowMsg("Đã chốt thanh toán thành công");
				}
			}
			else
			{
				Utility.ShowMsg("Có lỗi trong quá trình chốt thanh toán");
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00029B0B File Offset: 0x00027D0B
		private void chkChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00029B18 File Offset: 0x00027D18
		private void ShowGrid()
		{
			if (this.chkChitiet.Checked)
			{
				this.grdChitiet.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thuvienphi_chitiet");
			}
			else
			{
				this.grdList.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thuvienphi_tonghop");
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00029B78 File Offset: 0x00027D78
		private void cboHoadon_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00029B7B File Offset: 0x00027D7B
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00029BB4 File Offset: 0x00027DB4
		private void frm_baocaothuvienphi_Load(object sender, EventArgs e)
		{
			try
			{
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				DataBinding.BindDataCombobox(this.cbonhanvien, THU_VIEN_CHUNG.LaydanhsachThunganvien(), DmucNhanvien.Columns.UserName, DmucNhanvien.Columns.TenNhanvien, "Chọn nhân viên thu ngân", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cbokhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Count<DataRow>() > 0)
				{
					this.cbokhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
				this.m_blnhasLoaded = true;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00029CB8 File Offset: 0x00027EB8
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.chkChitiet.Checked)
				{
					this._reportTable = BAOCAO_NGOAITRU.BaocaoThuvienphiChitiet(Utility.sDbnull(this.cbokhoa.SelectedValue, "-1"), new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cbonhanvien.SelectedValue, -1), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), new int?(Utility.Int32Dbnull(this.cboNTNT.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.cboHoadon.SelectedValue, -1)), new int?(this.chkLoaitimkiem.Checked ? 1 : 0));
					Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._reportTable, false, true, "1=1", "");
				}
				else
				{
					this._reportTable = BAOCAO_NGOAITRU.BaocaoThuvienphiTonghop(Utility.sDbnull(this.cbokhoa.SelectedValue, "-1"), new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cbonhanvien.SelectedValue, "-1"), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, "-1"), new int?(Utility.Int32Dbnull(this.cboNTNT.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.cboHoadon.SelectedValue, -1)), new int?(this.chkLoaitimkiem.Checked ? 1 : 0));
					Utility.SetDataSourceForDataGridEx(this.grdList, this._reportTable, false, true, "1=1", "");
				}
				THU_VIEN_CHUNG.CreateXML(this._reportTable, this.chkChitiet.Checked ? "baocao_thuvienphi_chitiet" : "baocao_thuvienphi_tonghop");
				if (this._reportTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					string pVal = globalVariables.gv_strTenNhanvien;
					if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
					{
						pVal = globalVariables.UserName;
					}
					string pVal2 = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} -TNV :{3} - Loại điều trị :{4} ", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex > 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(this.cbonhanvien.SelectedIndex > 0) ? Utility.sDbnull(this.cbonhanvien.Text) : "Tất cả",
						(this.cboNTNT.SelectedIndex > 0) ? Utility.sDbnull(this.cboNTNT.Text) : "Tất cả"
					});
					Utility.UpdateLogotoDatatable(ref this._reportTable);
					string text = this.chkChitiet.Checked ? "baocao_thuvienphi_chitiet" : "baocao_thuvienphi_tonghop";
					ReportDocument report = Utility.GetReport(text, ref this.tieude, ref this.reportname);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, this._reportTable.Rows.Count > 0);
						report.SetDataSource(this._reportTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = text;
						Utility.SetParameterValue(report, "StaffName", pVal);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "FromDateToDate", pVal2);
						Utility.SetParameterValue(report, "sTitleReport", this.tieude);
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi in báo cáo", ex);
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0002A19C File Offset: 0x0002839C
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
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0002A2A0 File Offset: 0x000284A0
		private void frm_baocaothuvienphi_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdPrint.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0002A305 File Offset: 0x00028505
		private void grdList_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x04000217 RID: 535
		public DataTable _reportTable = new DataTable();

		// Token: 0x04000218 RID: 536
		private bool m_blnhasLoaded = false;

		// Token: 0x04000219 RID: 537
		private string tieude = "";

		// Token: 0x0400021A RID: 538
		private string reportname = "";

		// Token: 0x0400021B RID: 539
		private decimal tong_tien = 0m;

		// Token: 0x0400021C RID: 540
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x0400021D RID: 541
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
