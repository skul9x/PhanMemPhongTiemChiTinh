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
using Janus.Windows.UI.Dock;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x0200005A RID: 90
	public partial class frm_thongke_danhsachbenhnhanh_phongchucnang : Form
	{
		// Token: 0x060005CE RID: 1486 RVA: 0x000C49A0 File Offset: 0x000C2BA0
		public frm_thongke_danhsachbenhnhanh_phongchucnang(string sthamso)
		{
			this.Args = sthamso;
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.txtdichvu._OnEnterMe += this.txtdichvu__OnEnterMe;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x000C4A0B File Offset: 0x000C2C0B
		private void txtdichvu__OnEnterMe()
		{
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x000C4A0E File Offset: 0x000C2C0E
		private void AddServiceDetail()
		{
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000C4A40 File Offset: 0x000C2C40
		private void frm_thongke_danhsachbenhnhanh_sieuam_Load(object sender, EventArgs e)
		{
			try
			{
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cboKhoa, dataTable, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in dataTable.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Any<DataRow>())
				{
					this.cboKhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
				this.dtFromDate.Value = (this.dtToDate.Value = (this.dtNgayInPhieu.Value = DateTime.Now));
				this.baocaO_TIEUDE1.TIEUDE = "";
				string text = this.Args.Substring(0, 2);
				string mabaocao;
				if (text != null)
				{
					if (text == "SA")
					{
						mabaocao = "baocao_thongkedanhsach_sieuam";
						goto IL_16E;
					}
					if (text == "XQ")
					{
						mabaocao = "baocao_thongkedanhsach_xquang";
						goto IL_16E;
					}
					if (text == "DT")
					{
						mabaocao = "baocao_thongkedanhsach_dientim";
						goto IL_16E;
					}
					if (text == "NS")
					{
						mabaocao = "baocao_thongkedanhsach_noisoi";
						goto IL_16E;
					}
					if (text == "PTTT")
					{
						mabaocao = "baocao_thongkedanhsach_pttt";
						goto IL_16E;
					}
				}
				mabaocao = "baocao_thongkedanhsach_noisoi";
				IL_16E:
				Utility.GetReport(mabaocao, ref this.tieude, ref this.reportname);
				this.baocaO_TIEUDE1.TIEUDE = this.tieude;
				this.LoaddanhmucCLS();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x000C4C18 File Offset: 0x000C2E18
		private void LoaddanhmucCLS()
		{
			DataTable dataTable = null;
			if (this.raddmucall.Checked)
			{
				dataTable = new Select().From(VDmucDichvuclsChitiet.Schema).ExecuteDataSet().Tables[0];
			}
			if (this.radChuathuchien.Checked)
			{
				dataTable = new Select().From(VDmucDichvuclsChitiet.Schema).Where(VDmucDichvuclsChitiet.Columns.TrangThai).IsEqualTo(0).ExecuteDataSet().Tables[0];
			}
			if (this.radDathuchien.Checked)
			{
				dataTable = new Select().From(VDmucDichvuclsChitiet.Schema).Where(VDmucDichvuclsChitiet.Columns.TrangThai).IsEqualTo(1).ExecuteDataSet().Tables[0];
			}
			this.txtdichvu.Init(dataTable, new List<string>
			{
				VDmucDichvuclsChitiet.Columns.IdChitietdichvu,
				VDmucDichvuclsChitiet.Columns.MaChitietdichvu,
				VDmucDichvuclsChitiet.Columns.TenChitietdichvu
			});
			this.txtdichvu.SetId(-1);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x000C4D38 File Offset: 0x000C2F38
		private void cmdInPhieu_Click(object sender, EventArgs e)
		{
			int value = -1;
			if (this.radTatca.Checked)
			{
				value = -1;
			}
			if (this.radDathuchien.Checked)
			{
				value = 1;
			}
			if (this.radChuathuchien.Checked)
			{
				value = 0;
			}
			DataTable dataTable = SPs.BaocaoThongkedanhsachThuchienchucnang(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), Utility.sDbnull(this.cboKhoa.SelectedValue, "KKB"), this.Args, new int?(Utility.Int32Dbnull(this.txtdichvu.MyID, -1)), new int?(value)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdResult, dataTable, false, false, "", "");
			THU_VIEN_CHUNG.CreateXML(dataTable, "baocao_thongkedanhsach_chucnang.XML");
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không có dữ liệu để báo cáo!");
			}
			else
			{
				Utility.UpdateLogotoDatatable(ref dataTable);
				string text = this.Args.Substring(0, 2);
				string text2;
				if (text != null)
				{
					if (text == "SA")
					{
						text2 = "baocao_thongkedanhsach_sieuam";
						goto IL_1B5;
					}
					if (text == "XQ")
					{
						text2 = "baocao_thongkedanhsach_xquang";
						goto IL_1B5;
					}
					if (text == "DT")
					{
						text2 = "baocao_thongkedanhsach_dientim";
						goto IL_1B5;
					}
					if (text == "NS")
					{
						text2 = "baocao_thongkedanhsach_noisoi";
						goto IL_1B5;
					}
					if (text == "PT")
					{
						text2 = "baocao_thongkedanhsach_pttt";
						goto IL_1B5;
					}
				}
				text2 = "baocao_thongkedanhsach_noisoi";
				IL_1B5:
				string val = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Khoa KCB :{3}", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
					(this.cboKhoa.SelectedIndex > 0) ? Utility.sDbnull(this.cboKhoa.Text) : "Tất cả"
				});
				ReportDocument report = Utility.GetReport(text2, ref this.tieude, ref this.reportname);
				if (report != null)
				{
					string val2 = globalVariables.gv_strTenNhanvien;
					if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
					{
						val2 = globalVariables.UserName;
					}
					try
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, dataTable.Rows.Count > 0);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = text2;
						report.SetParameterValue("StaffName", val2);
						report.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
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
					finally
					{
						Utility.FreeMemory(report);
					}
				}
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x000C5154 File Offset: 0x000C3354
		private void radTatca_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x000C5158 File Offset: 0x000C3358
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				int value = -1;
				if (this.radTatca.Checked)
				{
					value = -1;
				}
				if (this.radDathuchien.Checked)
				{
					value = 1;
				}
				if (this.radChuathuchien.Checked)
				{
					value = 0;
				}
				DataTable dataTable = SPs.BaocaoThongkedanhsachThuchienchucnang(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), Utility.sDbnull(this.cboKhoa.SelectedValue, "KKB"), this.Args, new int?(Utility.Int32Dbnull(this.txtdichvu.MyID, -1)), new int?(value)).GetDataSet().Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					Utility.SetDataSourceForDataGridEx(this.grdResult, dataTable, false, true, "1=1", "");
					DataTable dataTable2 = new DataTable();
					C1XLBook c1XLBook = new C1XLBook();
					XLSheet xlsheet = c1XLBook.Sheets[0];
					string text = this.Args.Substring(0, 2);
					string text2;
					string pathExcel;
					int num2;
					int num3;
					string value2;
					string text3;
					string path;
					switch (text)
					{
					case "SA":
						text2 = "baocao_thongkedanhsach_sieuam";
						pathExcel = Utility.GetPathExcel(text2);
						c1XLBook = new C1XLBook();
						c1XLBook.Load(pathExcel);
						c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
						xlsheet = c1XLBook.Sheets[0];
						dataTable2 = dataTable;
						num2 = 7;
						num3 = 0;
						value2 = string.Format("Từ ngày {0} đến ngày {1}. Đối tượng: {2}", this.dtFromDate.Value.ToString("dd/MM/yyyy"), this.dtToDate.Value.ToString("dd/MM/yyyy"), this.cboDoituongKCB.Text);
						xlsheet[3, num3].SetValue(Convert.ToString(value2), HamDungChung.styleStringCenter(c1XLBook));
						for (int i = 0; i < dataTable2.Rows.Count; i++)
						{
							xlsheet[num2, num3].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num2, num3 + 1].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 2].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nam"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 3].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nu"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 4].SetValue(Convert.ToString(dataTable2.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 5].SetValue(Convert.ToString(dataTable2.Rows[i]["IsBHYT"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 6].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benh"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 7].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_khoaphong"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 8].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 9].SetValue(Convert.ToString(dataTable2.Rows[i]["ket_qua"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 10].SetValue(Convert.ToString(dataTable2.Rows[i]["nguoi_thuchien"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 11].SetValue(Convert.ToString(dataTable2.Rows[i]["ghi_chu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 12].SetValue(Convert.ToString(dataTable2.Rows[i]["so_luong"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 13].SetValue(Convert.ToString(dataTable2.Rows[i]["so_benh_an"]), HamDungChung.styleStringLeft(c1XLBook));
							num2++;
						}
						text3 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
						path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
						if (!Directory.Exists(path))
						{
							Directory.CreateDirectory(path);
						}
						c1XLBook.Save(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						}));
						Process.Start(new ProcessStartInfo(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						})));
						goto IL_2A07;
					case "CH":
						text2 = "baocao_thongkedanhsach_sieuam";
						pathExcel = Utility.GetPathExcel(text2);
						c1XLBook = new C1XLBook();
						c1XLBook.Load(pathExcel);
						c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
						xlsheet = c1XLBook.Sheets[0];
						dataTable2 = dataTable;
						num2 = 7;
						num3 = 0;
						value2 = string.Format("Từ ngày {0} đến ngày {1}. Đối tượng: {2}", this.dtFromDate.Value.ToString("dd/MM/yyyy"), this.dtToDate.Value.ToString("dd/MM/yyyy"), this.cboDoituongKCB.Text);
						xlsheet[3, num3].SetValue(Convert.ToString(value2), HamDungChung.styleStringCenter(c1XLBook));
						for (int i = 0; i < dataTable2.Rows.Count; i++)
						{
							xlsheet[num2, num3].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num2, num3 + 1].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 2].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nam"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 3].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nu"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 4].SetValue(Convert.ToString(dataTable2.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 5].SetValue(Convert.ToString(dataTable2.Rows[i]["IsBHYT"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 6].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benh"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 7].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_khoaphong"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 8].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 9].SetValue(Convert.ToString(dataTable2.Rows[i]["ket_qua"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 10].SetValue(Convert.ToString(dataTable2.Rows[i]["nguoi_thuchien"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 11].SetValue(Convert.ToString(dataTable2.Rows[i]["ghi_chu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 12].SetValue(Convert.ToString(dataTable2.Rows[i]["so_luong"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 13].SetValue(Convert.ToString(dataTable2.Rows[i]["so_benh_an"]), HamDungChung.styleStringLeft(c1XLBook));
							num2++;
						}
						text3 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
						path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
						if (!Directory.Exists(path))
						{
							Directory.CreateDirectory(path);
						}
						c1XLBook.Save(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						}));
						Process.Start(new ProcessStartInfo(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						})));
						goto IL_2A07;
					case "XQ":
						text2 = "baocao_thongkedanhsach_xquang";
						pathExcel = Utility.GetPathExcel(text2);
						c1XLBook = new C1XLBook();
						c1XLBook.Load(pathExcel);
						c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
						xlsheet = c1XLBook.Sheets[0];
						dataTable2 = dataTable;
						num2 = 7;
						num3 = 0;
						value2 = string.Format("Từ ngày {0} đến ngày {1}. Đối tượng: {2}", this.dtFromDate.Value.ToString("dd/MM/yyyy"), this.dtToDate.Value.ToString("dd/MM/yyyy"), this.cboDoituongKCB.Text);
						xlsheet[3, num3].SetValue(Convert.ToString(value2), HamDungChung.styleStringCenter(c1XLBook));
						for (int i = 0; i < dataTable2.Rows.Count; i++)
						{
							xlsheet[num2, num3].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num2, num3 + 1].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 2].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nam"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 3].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nu"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 4].SetValue(Convert.ToString(dataTable2.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 5].SetValue(Convert.ToString(dataTable2.Rows[i]["IsBHYT"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 6].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benh"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 7].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_khoaphong"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 8].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 9].SetValue(Convert.ToString(dataTable2.Rows[i]["ket_qua"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 10].SetValue(Convert.ToString(dataTable2.Rows[i]["nguoi_thuchien"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 11].SetValue(Convert.ToString(dataTable2.Rows[i]["Co_13_18"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 12].SetValue(Convert.ToString(dataTable2.Rows[i]["Co_18_24"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 13].SetValue(Convert.ToString(dataTable2.Rows[i]["Co_24_30"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 14].SetValue(Convert.ToString(dataTable2.Rows[i]["Co_30_40"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 15].SetValue(Convert.ToString(dataTable2.Rows[i]["so_luong"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 16].SetValue(Convert.ToString(dataTable2.Rows[i]["so_benh_an"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 17].SetValue(Convert.ToString(dataTable2.Rows[i]["ghi_chu"]), HamDungChung.styleStringLeft(c1XLBook));
							num2++;
						}
						text3 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
						path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
						if (!Directory.Exists(path))
						{
							Directory.CreateDirectory(path);
						}
						c1XLBook.Save(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						}));
						Process.Start(new ProcessStartInfo(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						})));
						goto IL_2A07;
					case "DT":
						text2 = "baocao_thongkedanhsach_dientim";
						pathExcel = Utility.GetPathExcel(text2);
						c1XLBook.Load(pathExcel);
						c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
						xlsheet = c1XLBook.Sheets[0];
						dataTable2 = dataTable;
						num2 = 7;
						num3 = 0;
						value2 = string.Format("Từ ngày {0} đến ngày {1}. Đối tượng: {2}", this.dtFromDate.Value.ToString("dd/MM/yyyy"), this.dtToDate.Value.ToString("dd/MM/yyyy"), this.cboDoituongKCB.Text);
						xlsheet[3, num3].SetValue(Convert.ToString(value2), HamDungChung.styleStringCenter(c1XLBook));
						for (int i = 0; i < dataTable2.Rows.Count; i++)
						{
							xlsheet[num2, num3].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num2, num3 + 1].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 2].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nam"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 3].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nu"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 4].SetValue(Convert.ToString(dataTable2.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 5].SetValue(Convert.ToString(dataTable2.Rows[i]["IsBHYT"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 6].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benh"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 7].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_khoaphong"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 8].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 9].SetValue(Convert.ToString(dataTable2.Rows[i]["ket_qua"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 10].SetValue(Convert.ToString(dataTable2.Rows[i]["nguoi_thuchien"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 11].SetValue(Convert.ToString(dataTable2.Rows[i]["ghi_chu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 12].SetValue(Convert.ToString(dataTable2.Rows[i]["so_luong"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 13].SetValue(Convert.ToString(dataTable2.Rows[i]["so_benh_an"]), HamDungChung.styleStringLeft(c1XLBook));
							num2++;
						}
						text3 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
						path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
						if (!Directory.Exists(path))
						{
							Directory.CreateDirectory(path);
						}
						c1XLBook.Save(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						}));
						Process.Start(new ProcessStartInfo(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						})));
						goto IL_2A07;
					case "NS":
						text2 = "baocao_thongkedanhsach_noisoi";
						pathExcel = Utility.GetPathExcel(text2);
						c1XLBook.Load(pathExcel);
						c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
						xlsheet = c1XLBook.Sheets[0];
						dataTable2 = dataTable;
						num2 = 7;
						num3 = 0;
						value2 = string.Format("Từ ngày {0} đến ngày {1}. Đối tượng: {2}", this.dtFromDate.Value.ToString("dd/MM/yyyy"), this.dtToDate.Value.ToString("dd/MM/yyyy"), this.cboDoituongKCB.Text);
						xlsheet[3, num3].SetValue(Convert.ToString(value2), HamDungChung.styleStringCenter(c1XLBook));
						for (int i = 0; i < dataTable2.Rows.Count; i++)
						{
							xlsheet[num2, num3].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num2, num3 + 1].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 2].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nam"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 3].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nu"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 4].SetValue(Convert.ToString(dataTable2.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 5].SetValue(Convert.ToString(dataTable2.Rows[i]["IsBHYT"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 6].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benh"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 7].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_khoaphong"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 8].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 9].SetValue(Convert.ToString(dataTable2.Rows[i]["ket_qua"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 10].SetValue(Convert.ToString(dataTable2.Rows[i]["nguoi_thuchien"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 11].SetValue(Convert.ToString(dataTable2.Rows[i]["ghi_chu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 12].SetValue(Convert.ToString(dataTable2.Rows[i]["so_luong"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 13].SetValue(Convert.ToString(dataTable2.Rows[i]["so_benh_an"]), HamDungChung.styleStringLeft(c1XLBook));
							num2++;
						}
						text3 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
						path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
						if (!Directory.Exists(path))
						{
							Directory.CreateDirectory(path);
						}
						c1XLBook.Save(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						}));
						Process.Start(new ProcessStartInfo(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						})));
						goto IL_2A07;
					case "PT":
						text2 = "baocao_thongkedanhsach_pttt";
						pathExcel = Utility.GetPathExcel(text2);
						c1XLBook = new C1XLBook();
						c1XLBook.Load(pathExcel);
						c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
						xlsheet = c1XLBook.Sheets[0];
						dataTable2 = dataTable;
						num2 = 7;
						num3 = 0;
						value2 = string.Format("Từ ngày {0} đến ngày {1}. Đối tượng: {2}", this.dtFromDate.Value.ToString("dd/MM/yyyy"), this.dtToDate.Value.ToString("dd/MM/yyyy"), this.cboDoituongKCB.Text);
						xlsheet[3, num3].SetValue(Convert.ToString(value2), HamDungChung.styleStringCenter(c1XLBook));
						for (int i = 0; i < dataTable2.Rows.Count; i++)
						{
							xlsheet[num2, num3].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num2, num3 + 1].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 2].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nam"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 3].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 4].SetValue(Convert.ToString(dataTable2.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 5].SetValue(Convert.ToString(dataTable2.Rows[i]["IsBHYT"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 6].SetValue(Convert.ToString(dataTable2.Rows[i]["chandoan_sobo"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 7].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benh"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 8].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 9].SetValue(Convert.ToString(dataTable2.Rows[i]["phuongphap_vocam"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 10].SetValue(Convert.ToString(dataTable2.Rows[i]["ngay_thuchien"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 11].SetValue(Convert.ToString(dataTable2.Rows[i]["loai_phauthuat"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 12].SetValue(Convert.ToString(dataTable2.Rows[i]["nguoi_thuchien"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 13].SetValue(Convert.ToString(dataTable2.Rows[i]["bacsy_gayme"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 14].SetValue(Convert.ToString(dataTable2.Rows[i]["ghi_chu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 15].SetValue(Convert.ToString(dataTable2.Rows[i]["so_luong"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 16].SetValue(Convert.ToString(dataTable2.Rows[i]["so_benh_an"]), HamDungChung.styleStringLeft(c1XLBook));
							num2++;
						}
						text3 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
						path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
						if (!Directory.Exists(path))
						{
							Directory.CreateDirectory(path);
						}
						c1XLBook.Save(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						}));
						Process.Start(new ProcessStartInfo(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						})));
						goto IL_2A07;
					case "TT":
						text2 = "baocao_thongkedanhsach_tt";
						pathExcel = Utility.GetPathExcel(text2);
						c1XLBook = new C1XLBook();
						c1XLBook.Load(pathExcel);
						c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
						xlsheet = c1XLBook.Sheets[0];
						dataTable2 = dataTable;
						num2 = 7;
						num3 = 0;
						value2 = string.Format("Từ ngày {0} đến ngày {1}. Đối tượng: {2}", this.dtFromDate.Value.ToString("dd/MM/yyyy"), this.dtToDate.Value.ToString("dd/MM/yyyy"), this.cboDoituongKCB.Text);
						xlsheet[3, num3].SetValue(Convert.ToString(value2), HamDungChung.styleStringCenter(c1XLBook));
						for (int i = 0; i < dataTable2.Rows.Count; i++)
						{
							xlsheet[num2, num3].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num2, num3 + 1].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 2].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nam"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 3].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nu"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 4].SetValue(Convert.ToString(dataTable2.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 5].SetValue(Convert.ToString(dataTable2.Rows[i]["IsBHYT"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 6].SetValue(Convert.ToString(dataTable2.Rows[i]["chandoan_sobo"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 7].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benh"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num2, num3 + 8].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 9].SetValue(Convert.ToString(dataTable2.Rows[i]["phuongphap_vocam"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 10].SetValue(Convert.ToString(dataTable2.Rows[i]["ngay_thuchien"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 11].SetValue(Convert.ToString(dataTable2.Rows[i]["loai_phauthuat"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 12].SetValue(Convert.ToString(dataTable2.Rows[i]["nguoi_thuchien"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 13].SetValue(Convert.ToString(dataTable2.Rows[i]["bacsy_gayme"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 14].SetValue(Convert.ToString(dataTable2.Rows[i]["ghi_chu"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 15].SetValue(Convert.ToString(dataTable2.Rows[i]["so_luong"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num2, num3 + 16].SetValue(Convert.ToString(dataTable2.Rows[i]["so_benh_an"]), HamDungChung.styleStringLeft(c1XLBook));
							num2++;
						}
						text3 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
						path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
						if (!Directory.Exists(path))
						{
							Directory.CreateDirectory(path);
						}
						c1XLBook.Save(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						}));
						Process.Start(new ProcessStartInfo(string.Concat(new string[]
						{
							AppDomain.CurrentDomain.BaseDirectory,
							"\\TemplateExcel\\ExportExcel\\",
							text2,
							text3,
							".xls"
						})));
						goto IL_2A07;
					}
					text2 = "baocao_thongkedanhsach_tt";
					pathExcel = Utility.GetPathExcel(text2);
					c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					xlsheet = c1XLBook.Sheets[0];
					dataTable2 = dataTable;
					num2 = 7;
					num3 = 0;
					value2 = string.Format("Từ ngày {0} đến ngày {1}. Đối tượng: {2}", this.dtFromDate.Value.ToString("dd/MM/yyyy"), this.dtToDate.Value.ToString("dd/MM/yyyy"), this.cboDoituongKCB.Text);
					xlsheet[3, num3].SetValue(Convert.ToString(value2), HamDungChung.styleStringCenter(c1XLBook));
					for (int i = 0; i < dataTable2.Rows.Count; i++)
					{
						xlsheet[num2, num3].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num2, num3 + 1].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 2].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nam"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num2, num3 + 3].SetValue(Convert.ToString(dataTable2.Rows[i]["nam_sinh_nu"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num2, num3 + 4].SetValue(Convert.ToString(dataTable2.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 5].SetValue(Convert.ToString(dataTable2.Rows[i]["IsBHYT"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 6].SetValue(Convert.ToString(dataTable2.Rows[i]["chandoan_sobo"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 7].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_benh"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num2, num3 + 8].SetValue(Convert.ToString(dataTable2.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 9].SetValue(Convert.ToString(dataTable2.Rows[i]["phuongphap_vocam"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 10].SetValue(Convert.ToString(dataTable2.Rows[i]["ngay_thuchien"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 11].SetValue(Convert.ToString(dataTable2.Rows[i]["loai_phauthuat"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 12].SetValue(Convert.ToString(dataTable2.Rows[i]["nguoi_thuchien"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 13].SetValue(Convert.ToString(dataTable2.Rows[i]["bacsy_gayme"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 14].SetValue(Convert.ToString(dataTable2.Rows[i]["ghi_chu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 15].SetValue(Convert.ToString(dataTable2.Rows[i]["so_luong"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num2, num3 + 16].SetValue(Convert.ToString(dataTable2.Rows[i]["so_benh_an"]), HamDungChung.styleStringLeft(c1XLBook));
						num2++;
					}
					text3 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(string.Concat(new string[]
					{
						AppDomain.CurrentDomain.BaseDirectory,
						"\\TemplateExcel\\ExportExcel\\",
						text2,
						text3,
						".xls"
					}));
					Process.Start(new ProcessStartInfo(string.Concat(new string[]
					{
						AppDomain.CurrentDomain.BaseDirectory,
						"\\TemplateExcel\\ExportExcel\\",
						text2,
						text3,
						".xls"
					})));
					IL_2A07:;
				}
				else
				{
					Utility.ShowMsg("Không có dữ liệu để báo cáo!");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x000C7BBC File Offset: 0x000C5DBC
		private void raddmucall_CheckedChanged(object sender, EventArgs e)
		{
			this.LoaddanhmucCLS();
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x000C7BC6 File Offset: 0x000C5DC6
		private void raddmuctruoc_CheckedChanged(object sender, EventArgs e)
		{
			this.LoaddanhmucCLS();
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x000C7BD0 File Offset: 0x000C5DD0
		private void raddmucsau_CheckedChanged(object sender, EventArgs e)
		{
			this.LoaddanhmucCLS();
		}

		// Token: 0x04000A66 RID: 2662
		private readonly string Args = "ALL";

		// Token: 0x04000A67 RID: 2663
		private string reportname = "";

		// Token: 0x04000A68 RID: 2664
		private string tieude = "";
	}
}
