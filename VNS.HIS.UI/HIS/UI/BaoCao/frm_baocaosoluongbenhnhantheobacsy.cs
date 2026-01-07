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
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000017 RID: 23
	public partial class frm_baocaosoluongbenhnhantheobacsy : Form
	{
		// Token: 0x0600013E RID: 318 RVA: 0x000233A4 File Offset: 0x000215A4
		public frm_baocaosoluongbenhnhantheobacsy()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0002346C File Offset: 0x0002166C
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00023558 File Offset: 0x00021758
		private void Autocompletenhanvien()
		{
			DataTable dataTable = SPs.DmucLaydanhsachNhanvienTiepdon().GetDataSet().Tables[0];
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
						string text = dataRow[DmucNhanvien.Columns.TenNhanvien].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucNhanvien.Columns.TenNhanvien].ToString().Trim());
						string text2 = dataRow[DmucNhanvien.Columns.UserName].ToString().Trim();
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
			catch
			{
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
				select string.Concat(new string[]
				{
					p[DmucNhanvien.Columns.IdNhanvien].ToString(),
					"#",
					Utility.sDbnull(p[DmucNhanvien.Columns.UserName], ""),
					"@",
					p.Field(DmucNhanvien.Columns.TenNhanvien).ToString(),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtNhanvien.AutoCompleteList = autoCompleteList;
				this.txtNhanvien.TextAlign = HorizontalAlignment.Center;
				this.txtNhanvien.CaseSensitive = false;
				this.txtNhanvien.MinTypedCharacters = 1;
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0002384C File Offset: 0x00021A4C
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				this.Autocompletenhanvien();
				this.m_dtDoiTuong = THU_VIEN_CHUNG.LaydanhsachDoituongKcb();
				DataBinding.BindDataCombobox(this.cboDoituongKCB, this.m_dtDoiTuong, DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cboKhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.IdKhoaphong]) == globalVariables.MA_KHOA_THIEN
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

		// Token: 0x06000142 RID: 322 RVA: 0x0002393C File Offset: 0x00021B3C
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00023970 File Offset: 0x00021B70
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

		// Token: 0x06000144 RID: 324 RVA: 0x000239D5 File Offset: 0x00021BD5
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000239E0 File Offset: 0x00021BE0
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

		// Token: 0x06000146 RID: 326 RVA: 0x00023AB0 File Offset: 0x00021CB0
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			try
			{
				this._dtData = BAOCAO_NGOAITRU.BaoCaoThongkeSoluongBenhNhanTheoBacsy(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), new int?(Utility.Int32Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.txtNhanvien.MyID, -1)), new int?(Utility.Int32Dbnull(this.cboKhoaPhong.SelectedValue, -1)), Utility.sDbnull(this.cboKhoa.SelectedValue, "KKB"));
				THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_soluongbenhnhantheobacsy.XML");
				Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._dtData, true, true, "1=1", "");
				if (this._dtData.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
				}
				else
				{
					Utility.UpdateLogotoDatatable(ref this._dtData);
					string val = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2}, Bác sỹ: {3}", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(Utility.Int32Dbnull(this.txtNhanvien.txtMyID) > 0) ? Utility.sDbnull(this.txtNhanvien.Text) : "Tất cả"
					});
					string text = "baocao_soluongbenhnhan_theobacsy";
					ReportDocument report = Utility.GetReport(text, ref this.tieude, ref this.reportname);
					if (report != null)
					{
						string val2 = globalVariables.gv_strTenNhanvien;
						if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
						{
							val2 = globalVariables.UserName;
						}
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, this._dtData.Rows.Count > 0);
						report.SetDataSource(this._dtData);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = text;
						report.SetParameterValue("StaffName", val2);
						report.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
						report.SetParameterValue("BranchName", globalVariables.Branch_Name);
						report.SetParameterValue("Address", globalVariables.Branch_Address);
						report.SetParameterValue("Phone", globalVariables.Branch_Phone);
						report.SetParameterValue("FromDateToDate", val);
						report.SetParameterValue("sTitleReport", this.tieude);
						report.SetParameterValue("sMoneybyLetter", new MoneyByLetter().sMoneyToLetter(this.tong_tien.ToString()));
						report.SetParameterValue("sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						report.SetParameterValue("BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x040001AC RID: 428
		public DataTable _dtData = new DataTable();

		// Token: 0x040001AD RID: 429
		private bool m_blnhasLoaded = false;

		// Token: 0x040001AE RID: 430
		private string tieude = "";

		// Token: 0x040001AF RID: 431
		private string reportname = "";

		// Token: 0x040001B0 RID: 432
		private decimal tong_tien = 0m;

		// Token: 0x040001B1 RID: 433
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040001B2 RID: 434
		private DataTable m_dtDoiTuong = new DataTable();

		// Token: 0x040001B3 RID: 435
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
