using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using C1.C1Excel;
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
	// Token: 0x0200001E RID: 30
	public partial class frm_tonghopkhamchuabenh : Form
	{
		// Token: 0x060001AA RID: 426 RVA: 0x000325C4 File Offset: 0x000307C4
		public frm_tonghopkhamchuabenh(string Arg)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.sThamSo = Arg;
			List<string> list = Arg.Split(new char[]
			{
				';'
			}).ToList<string>();
			foreach (string text in list)
			{
				this.kieukham = this.kieukham + "," + text.Split(new char[]
				{
					'-'
				})[1];
			}
			this.cmdExit.Click += this.cmdExit_Click;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00032724 File Offset: 0x00030924
		public frm_tonghopkhamchuabenh()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.sThamSo = "ALL";
			this.cmdExit.Click += this.cmdExit_Click;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000327FC File Offset: 0x000309FC
		private void Initevents()
		{
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_tonghopkhamchuabenh_Load;
			base.KeyDown += this.frm_tonghopkhamchuabenh_KeyDown;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00032878 File Offset: 0x00030A78
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000328FC File Offset: 0x00030AFC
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
				select string.Concat(new object[]
				{
					p[DmucNhanvien.Columns.IdNhanvien],
					"#",
					Utility.sDbnull(p[DmucNhanvien.Columns.UserName], ""),
					"@",
					p.Field(DmucNhanvien.Columns.TenNhanvien),
					"@",
					p.Field("shortcut")
				});
				autoCompleteList = source.ToList<string>();
				this.txtNhanvien.AutoCompleteList = autoCompleteList;
				this.txtNhanvien.TextAlign = HorizontalAlignment.Center;
				this.txtNhanvien.CaseSensitive = false;
				this.txtNhanvien.MinTypedCharacters = 1;
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00032BF0 File Offset: 0x00030DF0
		private void frm_tonghopkhamchuabenh_Load(object sender, EventArgs e)
		{
			try
			{
				this.Autocompletenhanvien();
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cbokhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Count<DataRow>() > 0)
				{
					this.cbokhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi load chức năng!" + ex.Message);
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00032CDC File Offset: 0x00030EDC
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this._reportTable = BAOCAO_NGOAITRU.BaoCaoThongkeKhamChuaBenh(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), Utility.Int32Dbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.Int32Dbnull(this.chkLoaitimkiem.Checked, 0), Utility.Int32Dbnull(this.cboNTNT.SelectedValue, -1), Utility.Int32Dbnull(this.txtNhanvien.MyID, -100), this.kieukham);
			THU_VIEN_CHUNG.CreateXML(this._reportTable, "baocao_thongke_thutienchitiet.XML");
			if (this._reportTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdChitiet.DataSource = null;
			}
			else
			{
				Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._reportTable, true, true, "", "");
				string pVal = globalVariables.gv_strTenNhanvien;
				if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
				{
					pVal = globalVariables.UserName;
				}
				string pVal2 = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} -Thu ngân viên :{3} -  Trạng thái:{4} ", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoituongKCB.SelectedIndex > 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
					(Utility.Int32Dbnull(this.txtNhanvien.MyID, -100) > 0) ? Utility.sDbnull(this.txtNhanvien.Text) : "Tất cả",
					(this.cboGT.SelectedIndex > 0) ? Utility.sDbnull(this.cboNTNT.Text) : "Tất cả"
				});
				string text;
				if (this.radChitiet.Checked)
				{
					text = "baocao_thongke_thutienchitiet";
				}
				else
				{
					text = "baocao_thongke_thutientonghop";
				}
				ReportDocument report = Utility.GetReport(text, ref this.tieude, ref this.reportname);
				if (report != null)
				{
					try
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
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
					catch (Exception ex)
					{
						Utility.ShowMsg("Lỗi:" + ex.Message);
					}
					finally
					{
						Utility.FreeMemory(report);
					}
				}
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00033098 File Offset: 0x00031298
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				this._reportTable = BAOCAO_NGOAITRU.BaoCaoThongkeKhamChuaBenh(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), Utility.Int32Dbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.Int32Dbnull(this.chkLoaitimkiem.Checked, 0), Utility.Int32Dbnull(this.cboGT.SelectedValue, -1), Utility.Int32Dbnull(this.txtNhanvien.MyID, -100), this.kieukham);
				if (this._reportTable.Rows.Count > 0)
				{
					Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._reportTable, true, true, "1=1", "");
					string pathExcel = Utility.GetPathExcel("baocao_thongke_thutienchitiet");
					C1XLBook c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					XLSheet xlsheet = c1XLBook.Sheets[0];
					DataTable reportTable = this._reportTable;
					int num = 6;
					int num2 = 0;
					string value = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} -Thu ngân viên :{3} -  Trạng thái:{4} ", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex > 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(Utility.Int32Dbnull(this.txtNhanvien.MyID, -100) > 0) ? Utility.sDbnull(this.txtNhanvien.Text) : "Tất cả",
						(this.cboGT.SelectedIndex > 0) ? Utility.sDbnull(this.cboNTNT.Text) : "Tất cả"
					});
					xlsheet[4, num2].SetValue(Convert.ToString(value), HamDungChung.styleStringCenter(c1XLBook));
					for (int i = 0; i < reportTable.Rows.Count; i++)
					{
						xlsheet[num, num2].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToString(reportTable.Rows[i]["ma_luotkham"]), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(reportTable.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToString(reportTable.Rows[i]["nam_sinh"]), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToString(reportTable.Rows[i]["gioi_tinh"]), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToString(reportTable.Rows[i]["mathe_bhyt"]), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToString(reportTable.Rows[i]["ptram_bhyt"]), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToDecimal(reportTable.Rows[i]["TienKham"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToDecimal(reportTable.Rows[i]["TienCLS"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToDecimal(reportTable.Rows[i]["TienThuoc"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 10].SetValue(Convert.ToDecimal(reportTable.Rows[i]["Tien_giuong"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(reportTable.Rows[i]["TongChiPhi"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 12].SetValue(Convert.ToDecimal(reportTable.Rows[i]["phu_thu"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 13].SetValue(Convert.ToDecimal(reportTable.Rows[i]["tongcong"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 14].SetValue(Convert.ToDecimal(reportTable.Rows[i]["bhyt_chitra"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 15].SetValue(Convert.ToDecimal(reportTable.Rows[i]["bnhan_chitra"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 16].SetValue(Convert.ToDecimal(reportTable.Rows[i]["bnhan_tutra"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						num++;
					}
					string str = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\baocao_thongke_thutienchitiet" + str + ".xls");
					Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\baocao_thongke_thutienchitiet" + str + ".xls"));
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0003372C File Offset: 0x0003192C
		private void frm_tonghopkhamchuabenh_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060001B3 RID: 435 RVA: 0x00033791 File Offset: 0x00031991
		private void grdChitiet_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00033794 File Offset: 0x00031994
		private void cmdPrint_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00033797 File Offset: 0x00031997
		private void cmdExportToExcel_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x040002BF RID: 703
		private readonly string sThamSo = "";

		// Token: 0x040002C0 RID: 704
		public DataTable _reportTable = new DataTable();

		// Token: 0x040002C1 RID: 705
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040002C2 RID: 706
		private string reportname = "";

		// Token: 0x040002C3 RID: 707
		private string tieude = "";

		// Token: 0x040002C4 RID: 708
		private string kieukham = "ALL";
	}
}
