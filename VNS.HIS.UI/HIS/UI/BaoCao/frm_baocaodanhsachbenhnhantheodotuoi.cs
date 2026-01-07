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
	// Token: 0x02000012 RID: 18
	public partial class frm_baocaodanhsachbenhnhantheodotuoi : Form
	{
		// Token: 0x060000FA RID: 250 RVA: 0x0001904C File Offset: 0x0001724C
		public frm_baocaodanhsachbenhnhantheodotuoi()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00019114 File Offset: 0x00017314
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000191A4 File Offset: 0x000173A4
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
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

		// Token: 0x060000FD RID: 253 RVA: 0x00019280 File Offset: 0x00017480
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000192B4 File Offset: 0x000174B4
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

		// Token: 0x060000FF RID: 255 RVA: 0x00019319 File Offset: 0x00017519
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00019324 File Offset: 0x00017524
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

		// Token: 0x06000101 RID: 257 RVA: 0x000193F4 File Offset: 0x000175F4
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this.baocaO_TIEUDE1.Init();
			this._dtData = BAOCAO_NGOAITRU.BaoCaoThongKeBNTheoDotuoiCT(new int?(Utility.Int32Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.Int32Dbnull(this.cboGT.SelectedValue, -1), Utility.sDbnull(this.cboKhoa.SelectedValue, -1));
			Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._dtData, false, true, "1=1", "");
			if (this.chkDoTuoi.Checked)
			{
				if (!string.IsNullOrEmpty(this.txtTuTuoi.Text))
				{
					if (string.IsNullOrEmpty(this.txtDenTuoi.Text))
					{
						Utility.ShowMsg("Bạn phải chọn khoảng tuổi", "Thông báo");
						this.txtDenTuoi.Focus();
						return;
					}
					this.RowFiler = string.Concat(new object[]
					{
						"Tuoi >",
						Utility.Int32Dbnull(this.txtTuTuoi.Text, -1),
						" and Tuoi <=",
						Utility.Int32Dbnull(this.txtDenTuoi.Text, -1)
					});
				}
			}
			else
			{
				switch (this.cboEqual.SelectedIndex)
				{
				case 1:
					this.RowFiler = "Tuoi=" + Utility.Int32Dbnull(this.txtDenTuoi.Text, -1);
					break;
				case 2:
					this.RowFiler = "Tuoi>=" + Utility.Int32Dbnull(this.txtDenTuoi.Text, -1);
					break;
				case 3:
					this.RowFiler = "Tuoi<=" + Utility.Int32Dbnull(this.txtDenTuoi.Text, -1);
					break;
				default:
					this.RowFiler = "1=1";
					break;
				}
			}
			this._dtData.DefaultView.RowFilter = this.RowFiler;
			if (this._dtData.DefaultView.Count <= 0)
			{
				Utility.ShowMsg("Không có dữ liệu  theo các điều kiện bạn chọn!");
				Utility.DefaultNow(this);
				this.cboDoituongKCB.Focus();
			}
			else
			{
				this._dtData = this._dtData.DefaultView.ToTable();
				Utility.UpdateLogotoDatatable(ref this._dtData);
				string val = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Khoa KCB :{3} - Giới tính: {4}", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
					(this.cboKhoa.SelectedIndex > 0) ? Utility.sDbnull(this.cboKhoa.Text) : "Tất cả",
					(this.cboGT.SelectedIndex > 0) ? Utility.sDbnull(this.cboGT.Text) : "Tất cả"
				});
				string text = "baocao_thongkebn_theodotuoi_ct";
				ReportDocument report = Utility.GetReport(text, ref this.tieude, ref this.reportname);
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
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = text;
						report.SetDataSource(this._dtData);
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

		// Token: 0x06000102 RID: 258 RVA: 0x000198FC File Offset: 0x00017AFC
		private void chkDoTuoi_CheckedChanged(object sender, EventArgs e)
		{
			this.cboEqual.Visible = !this.chkDoTuoi.Checked;
			this.txtTuTuoi.Visible = this.chkDoTuoi.Checked;
			if (this.chkDoTuoi.Checked)
			{
				this.txtTuTuoi.Focus();
			}
			if (!this.chkDoTuoi.Checked)
			{
				this.cboEqual.Focus();
			}
		}

		// Token: 0x040000F1 RID: 241
		public DataTable _dtData = new DataTable();

		// Token: 0x040000F2 RID: 242
		private bool m_blnhasLoaded = false;

		// Token: 0x040000F3 RID: 243
		private string tieude = "";

		// Token: 0x040000F4 RID: 244
		private string reportname = "";

		// Token: 0x040000F5 RID: 245
		private decimal tong_tien = 0m;

		// Token: 0x040000F6 RID: 246
		private string RowFiler = "1=1";

		// Token: 0x040000F7 RID: 247
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040000F8 RID: 248
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
