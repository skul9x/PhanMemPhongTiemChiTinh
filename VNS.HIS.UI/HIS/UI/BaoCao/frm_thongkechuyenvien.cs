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
using Janus.Windows.UI.Dock;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200001F RID: 31
	public partial class frm_thongkechuyenvien : Form
	{
		// Token: 0x060001BA RID: 442 RVA: 0x00035328 File Offset: 0x00033528
		public frm_thongkechuyenvien()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.cmdExit.Click += this.cmdExit_Click;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000353F4 File Offset: 0x000335F4
		private void Initevents()
		{
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_thongkechuyenvien_Load;
			base.KeyDown += this.frm_thongkechuyenvien_KeyDown;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00035470 File Offset: 0x00033670
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0003547C File Offset: 0x0003367C
		private void ShowGrid()
		{
			if (this.radChuyenDen.Checked)
			{
				this.grdChuyenDen.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thongke_chuyenden");
			}
			else
			{
				this.grdChuyendi.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thongke_chuyendi");
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00035508 File Offset: 0x00033708
		private void frm_thongkechuyenvien_Load(object sender, EventArgs e)
		{
			try
			{
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.txtBenhVien.Init(globalVariables.gv_dtDmucBenhVien, new List<string>
				{
					DmucBenhvien.Columns.IdBenhvien,
					DmucBenhvien.Columns.MaBenhvien,
					DmucBenhvien.Columns.TenBenhvien
				});
				this.txtTenBenh.Init(globalVariables.gv_dtDmucBenh, new List<string>
				{
					DmucBenh.Columns.IdBenh,
					DmucBenh.Columns.MaBenh,
					DmucBenh.Columns.TenBenh
				});
				this.txtBacSy.Init(globalVariables.gv_dtDmucNhanvien, new List<string>
				{
					DmucNhanvien.Columns.IdNhanvien,
					DmucNhanvien.Columns.MaNhanvien,
					DmucNhanvien.Columns.TenNhanvien
				});
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cbokhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Any<DataRow>())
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

		// Token: 0x060001BF RID: 447 RVA: 0x000356AC File Offset: 0x000338AC
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.radChuyenDi.Checked)
				{
					this._reportTable = BAOCAO_NGOAITRU.BaoCaoThongkeChuyenVienDi(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.txtTenBenh.MyCode, "-1"), Utility.Int32Dbnull(this.txtBacSy.MyID, -1), Utility.Int32Dbnull(this.txtBenhVien.MyID, -1), Utility.Int32Dbnull(this.cboNTNT.SelectedValue, -1), Utility.Int32Dbnull(this.cboDoituongKCB.SelectedValue, -1));
					THU_VIEN_CHUNG.CreateXML(this._reportTable, "baocao_thongke_chuyendi.XML");
					Utility.SetDataSourceForDataGridEx(this.grdChuyendi, this._reportTable, false, true, "1=1", "");
				}
				else
				{
					this._reportTable = BAOCAO_NGOAITRU.BaoCaoThongkeChuyenVienDen(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.Int32Dbnull(this.txtBenhVien.MyID, -1), Utility.Int32Dbnull(this.cboNTNT.SelectedValue, -1), Utility.Int32Dbnull(this.cboDoituongKCB.SelectedValue, -1));
					THU_VIEN_CHUNG.CreateXML(this._reportTable, "baocao_thongke_chuyenden.XML");
					Utility.SetDataSourceForDataGridEx(this.grdChuyenDen, this._reportTable, false, true, "1=1", "");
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
					string pVal2 = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Loại điều trị :{3} ", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex > 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(this.cboNTNT.SelectedIndex > 0) ? Utility.sDbnull(this.cboNTNT.Text) : "Tất cả"
					});
					Utility.UpdateLogotoDatatable(ref this._reportTable);
					string text = this.radChuyenDen.Checked ? "baocao_thongke_chuyenden" : "baocao_thongke_chuyendi";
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
						Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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

		// Token: 0x060001C0 RID: 448 RVA: 0x00035B14 File Offset: 0x00033D14
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.radChuyenDen.Checked)
				{
					ExcelUtlity.ExportGridEx(this.grdChuyenDen);
				}
				else
				{
					ExcelUtlity.ExportGridEx(this.grdChuyendi);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi" + ex.Message);
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00035B84 File Offset: 0x00033D84
		private void frm_thongkechuyenvien_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060001C2 RID: 450 RVA: 0x00035BE9 File Offset: 0x00033DE9
		private void radChuyenDi_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00035BF3 File Offset: 0x00033DF3
		private void radChuyenDen_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00035BFD File Offset: 0x00033DFD
		private void panel2_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00035C00 File Offset: 0x00033E00
		private void cmdPrint_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x040002E9 RID: 745
		public DataTable _reportTable = new DataTable();

		// Token: 0x040002EA RID: 746
		private bool m_blnhasLoaded = false;

		// Token: 0x040002EB RID: 747
		private string tieude = "";

		// Token: 0x040002EC RID: 748
		private string reportname = "";

		// Token: 0x040002ED RID: 749
		private decimal tong_tien = 0m;

		// Token: 0x040002EE RID: 750
		private DataTable m_dtKhoathucHien = new DataTable();
	}
}
