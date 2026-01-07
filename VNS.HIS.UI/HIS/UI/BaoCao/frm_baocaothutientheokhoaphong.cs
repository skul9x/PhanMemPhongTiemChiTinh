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
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200001C RID: 28
	public partial class frm_baocaothutientheokhoaphong : Form
	{
		// Token: 0x0600018C RID: 396 RVA: 0x0002E894 File Offset: 0x0002CA94
		public frm_baocaothutientheokhoaphong()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.cmdExit.Click += this.cmdExit_Click;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0002E968 File Offset: 0x0002CB68
		private void Initevents()
		{
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocaothutientheokhoaphong_Load;
			base.KeyDown += this.frm_baocaothutientheokhoaphong_KeyDown;
			this.chkChitiet.CheckedChanged += this.chkChitiet_CheckedChanged;
			this.cbokhoa.SelectedIndexChanged += this.cbokhoa_SelectedIndexChanged;
			this.ShowGrid();
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0002EA1B File Offset: 0x0002CC1B
		private void cbokhoa_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0002EA1E File Offset: 0x0002CC1E
		private void chkChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0002EA28 File Offset: 0x0002CC28
		private void ShowGrid()
		{
			if (this.chkChitiet.Checked)
			{
				this.grdChitiet.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thutientheokhoa_chitiet");
			}
			else
			{
				this.grdList.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_thutientheokhoa_tonghop");
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0002EA88 File Offset: 0x0002CC88
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0002EAC0 File Offset: 0x0002CCC0
		private void frm_baocaothutientheokhoaphong_Load(object sender, EventArgs e)
		{
			try
			{
				DataTable dropDownDataSource = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOMBAOCAOCLS", true);
				this.cboNhomdichvuCLS.DropDownDataSource = dropDownDataSource;
				this.cboNhomdichvuCLS.DropDownDataMember = DmucChung.Columns.Ma;
				this.cboNhomdichvuCLS.DropDownDisplayMember = DmucChung.Columns.Ten;
				this.cboNhomdichvuCLS.DropDownValueMember = DmucChung.Columns.Ma;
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
				DataBinding.BindDataCombobox(this.cboPhong, THU_VIEN_CHUNG.LaydanhmucPhong(-1), DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn phòng thực hiện", true);
				this.m_blnhasLoaded = true;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0002EC78 File Offset: 0x0002CE78
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				string nhomdichvu = "-1";
				if (!string.IsNullOrEmpty(this.cboNhomdichvuCLS.Text) && this.cboNhomdichvuCLS.CheckedValues != null)
				{
					string[] array = (from chk in this.cboNhomdichvuCLS.CheckedValues.AsEnumerable<object>()
					let x = Utility.sDbnull(chk)
					select x).ToArray<string>();
					if (array.Count<string>() > 0)
					{
						nhomdichvu = string.Join(",", array);
					}
				}
				if (this.chkChitiet.Checked)
				{
					this._reportTable = BAOCAO_NGOAITRU.BaocaoThutientheokhoaChitiet(Utility.sDbnull(this.cboPhong.SelectedValue, -1), new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), nhomdichvu, Utility.sDbnull(this.cbonhanvien.SelectedValue, -1), Utility.sDbnull(this.cbokhoa.SelectedValue, -1));
					Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._reportTable, false, true, "1=1", "");
					GridEXColumn column = this.grdChitiet.RootTable.Columns["Thanh_Tien"];
					this.tong_tien = Utility.Int32Dbnull(this.grdChitiet.GetTotal(column, AggregateFunction.Sum));
				}
				else
				{
					this._reportTable = BAOCAO_NGOAITRU.BaocaoThutientheokhoaTonghop(Utility.sDbnull(this.cboPhong.SelectedValue, -1), new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), nhomdichvu, Utility.sDbnull(this.cbonhanvien.SelectedValue, -1), Utility.sDbnull(this.cbokhoa.SelectedValue, -1));
					Utility.SetDataSourceForDataGridEx(this.grdList, this._reportTable, false, true, "1=1", "");
					GridEXColumn column = this.grdList.RootTable.Columns["Thanh_Tien"];
					this.tong_tien = Utility.Int32Dbnull(this.grdList.GetTotal(column, AggregateFunction.Sum));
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
					string pVal2 = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Nhân viên :{3} - Khoa chỉ định :{4} - Phòng thực hiện :{5} - Nhóm dịch vụ: {6}", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex > 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(this.cbonhanvien.SelectedIndex > 0) ? Utility.sDbnull(this.cbonhanvien.Text) : "Tất cả",
						(this.cbokhoa.SelectedIndex > 0) ? Utility.sDbnull(this.cbokhoa.Text) : "Tất cả",
						(this.cboPhong.SelectedIndex > 0) ? Utility.sDbnull(this.cboPhong.Text) : "Tất cả",
						(this.cboNhomdichvuCLS.CheckedValues != null) ? Utility.sDbnull(this.cboNhomdichvuCLS.Text) : "Tất cả"
					});
					Utility.UpdateLogotoDatatable(ref this._reportTable);
					string text = this.chkChitiet.Checked ? "baocao_thutientheokhoa_chitiet" : "baocao_thutientheokhoa_tonghop";
					ReportDocument report = Utility.GetReport(text, ref this.tieude, ref this.reportname);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, this._reportTable.Rows.Count > 0);
						report.SetDataSource(this._reportTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = text;
						Utility.SetParameterValue(report, "StaffName", pVal);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "FromDateToDate", pVal2);
						Utility.SetParameterValue(report, "sTitleReport", this.tieude);
						Utility.SetParameterValue(report, "Tongtien_chu", new MoneyByLetter().sMoneyToLetter(this.tong_tien.ToString()));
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

		// Token: 0x06000194 RID: 404 RVA: 0x0002F268 File Offset: 0x0002D468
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

		// Token: 0x06000195 RID: 405 RVA: 0x0002F36C File Offset: 0x0002D56C
		private void frm_baocaothutientheokhoaphong_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x04000276 RID: 630
		public DataTable _reportTable = new DataTable();

		// Token: 0x04000277 RID: 631
		private bool m_blnhasLoaded = false;

		// Token: 0x04000278 RID: 632
		private string tieude = "";

		// Token: 0x04000279 RID: 633
		private string reportname = "";

		// Token: 0x0400027A RID: 634
		private decimal tong_tien = 0m;

		// Token: 0x0400027B RID: 635
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x0400027C RID: 636
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
