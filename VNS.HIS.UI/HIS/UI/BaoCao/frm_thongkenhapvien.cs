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
	// Token: 0x02000020 RID: 32
	public partial class frm_thongkenhapvien : Form
	{
		// Token: 0x060001C9 RID: 457 RVA: 0x00037B28 File Offset: 0x00035D28
		public frm_thongkenhapvien()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.cmdExit.Click += this.cmdExit_Click;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00037BF4 File Offset: 0x00035DF4
		private void Initevents()
		{
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_thongkenhapvien_Load;
			base.KeyDown += this.frm_thongkenhapvien_KeyDown;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00037C70 File Offset: 0x00035E70
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00037C7C File Offset: 0x00035E7C
		private void ShowGrid()
		{
			if (this.radChitiet.Checked)
			{
				this.grdChitiet.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_nhapvien_chitiet");
			}
			else
			{
				this.grdTonghop.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_nhapvien_tonghop");
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00037D08 File Offset: 0x00035F08
		private void frm_thongkenhapvien_Load(object sender, EventArgs e)
		{
			try
			{
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
				DataBinding.BindDataCombobox(this.cboKhoaNoiTru, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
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

		// Token: 0x060001CE RID: 462 RVA: 0x00037DEC File Offset: 0x00035FEC
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.radChitiet.Checked)
				{
					this._reportTable = BAOCAO_NGOAITRU.BaoCaoThongkeNhapvienChitiet(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.Int32Dbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue, -1));
					THU_VIEN_CHUNG.CreateXML(this._reportTable, "baocao_nhapvien_chitiet.XML");
					Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._reportTable, false, true, "1=1", "");
				}
				else
				{
					this._reportTable = BAOCAO_NGOAITRU.BaoCaoThongkeNhapvienTonghop(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.Int32Dbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue, -1));
					THU_VIEN_CHUNG.CreateXML(this._reportTable, "baocao_nhapvien_tonghop.XML");
					Utility.SetDataSourceForDataGridEx(this.grdTonghop, this._reportTable, false, true, "1=1", "");
				}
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
					string pVal2 = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Khoa: {3} ", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex > 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(this.cboKhoaNoiTru.SelectedIndex > 0) ? Utility.sDbnull(this.cboKhoaNoiTru.Text) : "Tất cả"
					});
					Utility.UpdateLogotoDatatable(ref this._reportTable);
					string text = this.radChitiet.Checked ? "baocao_nhapvien_chitiet" : "baocao_nhapvien_tonghop";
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

		// Token: 0x060001CF RID: 463 RVA: 0x000381E0 File Offset: 0x000363E0
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdTonghop.RowCount <= 0 || this.grdChitiet.RowCount <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu", "Thông báo");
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
				Utility.ShowMsg("Lỗi" + ex.Message);
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00038300 File Offset: 0x00036500
		private void frm_thongkenhapvien_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060001D1 RID: 465 RVA: 0x00038365 File Offset: 0x00036565
		private void radChuyenDi_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0003836F File Offset: 0x0003656F
		private void radChuyenDen_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x04000314 RID: 788
		public DataTable _reportTable = new DataTable();

		// Token: 0x04000315 RID: 789
		private bool m_blnhasLoaded = false;

		// Token: 0x04000316 RID: 790
		private string tieude = "";

		// Token: 0x04000317 RID: 791
		private string reportname = "";

		// Token: 0x04000318 RID: 792
		private decimal tong_tien = 0m;

		// Token: 0x04000319 RID: 793
		private DataTable m_dtKhoathucHien = new DataTable();
	}
}
