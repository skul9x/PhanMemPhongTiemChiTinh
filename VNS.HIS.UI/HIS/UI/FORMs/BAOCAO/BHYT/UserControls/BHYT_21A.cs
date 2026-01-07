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
using CrystalDecisions.Shared;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;
using VNS.Libs.AppUI;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls
{
	// Token: 0x02000047 RID: 71
	public class BHYT_21A : UserControl
	{
		// Token: 0x06000458 RID: 1112 RVA: 0x0008AFBB File Offset: 0x000891BB
		public BHYT_21A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0008AFE4 File Offset: 0x000891E4
		private void InitEvents()
		{
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdPreview.Click += this.cmdPreview_Click;
			this.cmdExcel.Click += this.cmdExcel_Click;
			this.dtpFromDate.ValueChanged += this.dtpFromDate_ValueChanged;
			this.dtpToDate.ValueChanged += this.dtpToDate_ValueChanged;
			base.KeyDown += this.BHYT_21A_KeyDown;
			base.Load += this.BHYT_21A_Load;
			this.optChitiet.CheckedChanged += this.optChitiet_CheckedChanged;
			this.optTonghop.CheckedChanged += this.optTonghop_CheckedChanged;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0008B0D8 File Offset: 0x000892D8
		private void BHYT_21A_Load(object sender, EventArgs e)
		{
			this.radChonNgay.Checked = true;
			this.radChonNgay.Focus();
			this.dtpFromDate.Value = (this.dtpToDate.Value = (this.dtpNam.Value = globalVariables.SysDate));
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0008B12E File Offset: 0x0008932E
		private void optTonghop_CheckedChanged(object sender, EventArgs e)
		{
			this.ModifyCommands();
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0008B138 File Offset: 0x00089338
		private void optChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.ModifyCommands();
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0008B144 File Offset: 0x00089344
		public void Init()
		{
			this.log = LogManager.GetCurrentClassLogger();
			this.AutocompleteDmuc();
			this.dtpNgayIn.Value = globalVariables.SysDate;
			this.dtpFromDate.Value = globalVariables.SysDate;
			this.dtpToDate.Value = globalVariables.SysDate;
			this.baocaO_TIEUDE1.Init("BHYT_21A");
			this.AutocompleteKcbbd();
			DataBinding.BindData(this.cboObjectType, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(new List<string>
			{
				"DV",
				"BHYT"
			}), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb);
			this.txtNhomBHYT.Init();
			if (this.cboObjectType.DataSource != null && this.cboObjectType.Items.Count > 0)
			{
				this.cboObjectType.SelectedIndex = 0;
			}
			if (this.cboTuyen.Items.Count > 0)
			{
				this.cboTuyen.SelectedIndex = 0;
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0008B35C File Offset: 0x0008955C
		private void AutocompleteKcbbd()
		{
			DataTable dataTable = null;
			try
			{
				DataRow[] array = globalVariables.gv_dtDmucNoiKCBBD.Select(string.Concat(new string[]
				{
					DmucNoiKCBBD.MaKcbbdColumn.ColumnName,
					"='",
					Utility.DoTrim(this.txtTPCode.Text),
					"' OR ",
					Utility.DoTrim(this.txtTPCode.Text),
					"= '-1'"
				}));
				if (array.Length <= 0)
				{
					this.txtTinhthanh.AutoCompleteList = null;
				}
				else
				{
					dataTable = array.CopyToDataTable<DataRow>();
					if (dataTable != null)
					{
						if (!dataTable.Columns.Contains("ShortCut"))
						{
							dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
						}
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							string text = dataRow[DmucNoiKCBBD.TenKcbbdColumn.ColumnName].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucNoiKCBBD.TenKcbbdColumn.ColumnName].ToString().Trim());
							string text2 = dataRow[DmucNoiKCBBD.MaKcbbdColumn.ColumnName].ToString().Trim();
							string[] source = text.ToLower().Split(new char[]
							{
								' '
							});
							string str = (from word in source
							where word.Trim() != ""
							select word).Aggregate("", (string current, string word) => current + word + " ");
							text2 += str;
							text2 = (from word in source
							where word.Trim() != ""
							select word).Aggregate(text2, (string current, string word) => current + word.Substring(0, 1));
							dataRow["ShortCut"] = text2;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source2 = from p in dataTable.AsEnumerable()
				select string.Concat(new object[]
				{
					p[DmucNoiKCBBD.IdKcbbdColumn.ColumnName],
					"#",
					p[DmucNoiKCBBD.MaKcbbdColumn.ColumnName],
					"@",
					p[DmucNoiKCBBD.TenKcbbdColumn.ColumnName],
					"@",
					p["shortcut"]
				});
				autoCompleteList = source2.ToList<string>();
				this.txtKCBBD.AutoCompleteList = autoCompleteList;
				this.txtKCBBD.TextAlign = HorizontalAlignment.Center;
				this.txtKCBBD.CaseSensitive = false;
				this.txtKCBBD.MinTypedCharacters = 1;
			}
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0008B73C File Offset: 0x0008993C
		private void AutocompleteDmuc()
		{
			DataTable dataTable = null;
			try
			{
				dataTable = new Select(new string[]
				{
					DmucDiachinh.Columns.TenDiachinh,
					DmucDiachinh.Columns.MaDiachinh
				}).From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.LoaiDiachinh).IsEqualTo(0).ExecuteDataSet().Tables[0];
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucDiachinh.TenDiachinhColumn.ColumnName].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucDiachinh.TenDiachinhColumn.ColumnName].ToString().Trim());
						string text2 = dataRow[DmucDiachinh.MaDiachinhColumn.ColumnName].ToString().Trim();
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
					p[DmucDiachinh.MaDiachinhColumn.ColumnName],
					"#",
					p[DmucDiachinh.MaDiachinhColumn.ColumnName],
					"@",
					p[DmucDiachinh.TenDiachinhColumn.ColumnName],
					"@",
					p.Field("shortcut")
				});
				autoCompleteList = source.ToList<string>();
				this.txtTinhthanh.AutoCompleteList = autoCompleteList;
				this.txtTinhthanh.TextAlign = HorizontalAlignment.Center;
				this.txtTinhthanh.CaseSensitive = false;
				this.txtTinhthanh.MinTypedCharacters = 1;
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0008BA50 File Offset: 0x00089C50
		private void BHYT_21A_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0008BA7C File Offset: 0x00089C7C
		private void cmdExcel_Click(object sender, EventArgs e)
		{
			try
			{
				string text = "BHYT_21A_EXCEL";
				string pathExcel = Utility.GetPathExcel(text);
				C1XLBook c1XLBook = new C1XLBook();
				c1XLBook.Load(pathExcel);
				c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
				XLSheet xlsheet = c1XLBook.Sheets[0];
				DataTable dataTH = this.m_dataTH;
				int num = 6;
				int num2 = 0;
				string value = string.Format("Từ ngày {0} đến ngày {1}. Tuyến {2}", this.dtpFromDate.Value.ToString("dd/MM/yyyy"), this.dtpToDate.Value.ToString("dd/MM/yyyy"), this.cboTuyen.Text);
				xlsheet[3, num2].SetValue(Convert.ToString(value), HamDungChung.styleStringCenter(c1XLBook));
				int num3 = 1;
				if (this.chktuyen.Checked)
				{
					for (int i = 0; i < dataTH.Rows.Count; i++)
					{
						if (i == 0)
						{
							xlsheet[num, num2].SetValue(Convert.ToString(dataTH.Rows[i]["DoiTuong"]), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num++;
							xlsheet[num, num2].SetValue(string.Format("{0}.{1}", num3, Convert.ToString(dataTH.Rows[i]["Ten_nhombaocao_dichvu"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num3++;
							num++;
						}
						else
						{
							if (dataTH.Rows[i]["DoiTuong"].ToString() != dataTH.Rows[i - 1]["DoiTuong"].ToString())
							{
								xlsheet[num, num2].SetValue(Convert.ToString(dataTH.Rows[i]["DoiTuong"]), HamDungChung.styleStringLeft_Bold(c1XLBook));
								num++;
								num3 = 1;
								xlsheet[num, num2].SetValue(string.Format("{0}.{1}", num3, Convert.ToString(dataTH.Rows[i]["Ten_nhombaocao_dichvu"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
								num3++;
								num++;
							}
							if (dataTH.Rows[i]["DoiTuong"].ToString() == dataTH.Rows[i - 1]["DoiTuong"].ToString() && dataTH.Rows[i]["Ten_nhombaocao_dichvu"].ToString() != dataTH.Rows[i - 1]["Ten_nhombaocao_dichvu"].ToString())
							{
								xlsheet[num, num2].SetValue(string.Format("{0}.{1}", num3, Convert.ToString(dataTH.Rows[i]["Ten_nhombaocao_dichvu"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
								num3++;
								num++;
							}
						}
						xlsheet[num, num2].SetValue(Convert.ToString(dataTH.Rows[i]["ma_QD"]), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToString(dataTH.Rows[i]["ma_chitiet_bhyt"]), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(dataTH.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToInt32(dataTH.Rows[i]["tyle_tt"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToDecimal(dataTH.Rows[i]["SO_LUONG"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToDecimal(dataTH.Rows[i]["soluong_nt"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToDecimal(dataTH.Rows[i]["DON_GIA"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToDecimal(dataTH.Rows[i]["thanh_tien"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToDecimal(dataTH.Rows[i]["thanh_tien_bh"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						num++;
					}
				}
				else
				{
					for (int i = 0; i < dataTH.Rows.Count; i++)
					{
						if (i == 0)
						{
							xlsheet[num, num2].SetValue(string.Format("{0}.{1}", num3, Convert.ToString(dataTH.Rows[i]["Ten_nhombaocao_dichvu"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num3++;
							num++;
						}
						else if (dataTH.Rows[i]["Ten_nhombaocao_dichvu"].ToString() != dataTH.Rows[i - 1]["Ten_nhombaocao_dichvu"].ToString())
						{
							xlsheet[num, num2].SetValue(string.Format("{0}.{1}", num3, Convert.ToString(dataTH.Rows[i]["Ten_nhombaocao_dichvu"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num3++;
							num++;
						}
						xlsheet[num, num2].SetValue(Convert.ToString(dataTH.Rows[i]["ma_QD"]), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToString(dataTH.Rows[i]["ma_chitiet_bhyt"]), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(dataTH.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToInt32(dataTH.Rows[i]["tyle_tt"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToDecimal(dataTH.Rows[i]["SO_LUONG"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToDecimal(dataTH.Rows[i]["soluong_nt"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToDecimal(dataTH.Rows[i]["DON_GIA"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToDecimal(dataTH.Rows[i]["thanh_tien"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToDecimal(dataTH.Rows[i]["thanh_tien_bh"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						num++;
					}
				}
				xlsheet[num, num2 + 4].SetValue(Convert.ToDecimal(dataTH.Compute("Sum(SO_LUONG)", "1=1")), HamDungChung.styleNumber(c1XLBook));
				xlsheet[num, num2 + 5].SetValue(Convert.ToDecimal(dataTH.Compute("Sum(soluong_nt)", "1=1")), HamDungChung.styleNumber(c1XLBook));
				xlsheet[num, num2 + 7].SetValue(Convert.ToDecimal(dataTH.Compute("Sum(thanh_tien)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 8].SetValue(Convert.ToDecimal(dataTH.Compute("Sum(thanh_tien_bh)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				string value2 = string.Format("Ngày {0} tháng {1} năm {2}", this.dtpNgayIn.Value.Day, this.dtpNgayIn.Value.Month, this.dtpNgayIn.Value.Year);
				xlsheet[num + 2, 5].SetValue(value2, HamDungChung.styleStringCenter_UnBorder(c1XLBook));
				xlsheet[num + 3, 1].SetValue("NGƯỜI LẬP BẢNG", HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num + 3, 4].SetValue("PHÒNG TÀI CHÍNH KẾ TOÁN", HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num + 3, 5].SetValue("GIÁM ĐỐC BỆNH VIỆN", HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				string text2 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
				string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				c1XLBook.Save(string.Concat(new string[]
				{
					AppDomain.CurrentDomain.BaseDirectory,
					"\\TemplateExcel\\ExportExcel\\",
					text,
					text2,
					".xls"
				}));
				Process.Start(new ProcessStartInfo(string.Concat(new string[]
				{
					AppDomain.CurrentDomain.BaseDirectory,
					"\\TemplateExcel\\ExportExcel\\",
					text,
					text2,
					".xls"
				})));
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0008C5B0 File Offset: 0x0008A7B0
		private void cmdPreview_Click(object sender, EventArgs e)
		{
			this.PrintReport(true);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0008C5BB File Offset: 0x0008A7BB
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.PrintReport(false);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0008C5C8 File Offset: 0x0008A7C8
		private void PrintReport(bool view)
		{
			try
			{
				this.prgBar.Visible = true;
				if (this.m_dataTH != null)
				{
					string text;
					if (this.chktuyen.Checked)
					{
						text = "BHYT_21A_PHANTUYEN";
					}
					else
					{
						text = "BHYT_21A";
					}
					if (this.m_dataTH.Rows.Count > 0 && this.m_dataTH.Columns.Count > 0)
					{
						string text2 = "";
						string path = "";
						ReportDocument report = Utility.GetReport(text, ref text2, ref path);
						if (report != null)
						{
							frmPrintPreview frmPrintPreview = new frmPrintPreview(Utility.DoTrim(this.baocaO_TIEUDE1.TIEUDE), report, true, true);
							if (this.m_dataTH.Rows.Count > 0)
							{
								Utility.UpdateLogotoDatatable(ref this.m_dataTH);
								THU_VIEN_CHUNG.CreateXML(this.m_dataTH, string.Format("{0}.xml", text));
								report.SetDataSource(this.m_dataTH);
								frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
								frmPrintPreview.mv_sReportCode = text;
								Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
								Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
								Utility.SetParameterValue(report, "ReportCondition", this.GetReportCondition());
								Utility.SetParameterValue(report, "NTN", Utility.FormatDateTimeWithThanhPho(this.dtpNgayIn.Value));
								Utility.SetParameterValue(report, "sBangChu", new MoneyByLetter().sMoneyToLetter(this.SumOfTotal(this.m_dataTH)));
								Utility.SetParameterValue(report, "sTitleReport", this.baocaO_TIEUDE1.TIEUDE);
								frmPrintPreview.crptViewer.ReportSource = report;
								if (view)
								{
									frmPrintPreview.ShowDialog();
								}
								else
								{
									report.PrintOptions.PaperSize = PaperSize.PaperA4;
									report.PrintOptions.PaperOrientation = PaperOrientation.Landscape;
									report.PrintToPrinter(1, false, 1, 1);
								}
								this.prgBar.Visible = false;
							}
						}
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh in bao cao : (0)", argument);
				this.prgBar.Visible = false;
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0008C824 File Offset: 0x0008AA24
		private string GetReportCondition()
		{
			string text = "";
			string text2 = text;
			text = string.Concat(new string[]
			{
				text2,
				"Từ ngày ",
				this.dtpFromDate.Value.ToString("dd/MM/yyyy"),
				" đến ngày ",
				this.dtpToDate.Value.ToString("dd/MM/yyyy")
			});
			return text + (("Nhóm BHYT: " + this.txtNhomBHYT.myCode == "-1") ? "Tất cả" : (this.txtNhomBHYT.Text + "; Tuyến: " + this.cboTuyen.Text + " ;"));
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0008C8F0 File Offset: 0x0008AAF0
		private string SumOfTotal(DataTable dataTable)
		{
			return Utility.sDbnull(dataTable.Compute("SUM(THANH_TIEN)", "1=1"));
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0008C917 File Offset: 0x0008AB17
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.LoadTh();
			this.ModifyCommands();
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0008C928 File Offset: 0x0008AB28
		private void ProcessData()
		{
			try
			{
				Utility.ResetProgressBar(this.prgBar, this.m_dataTH.Rows.Count, true);
				if (!this.m_dataTH.Columns.Contains("LoaiKCB"))
				{
					this.m_dataTH.Columns.Add("LoaiKCB", typeof(string));
				}
				if (!this.m_dataTH.Columns.Contains("NoiTT"))
				{
					this.m_dataTH.Columns.Add("NoiTT", typeof(string));
				}
				if (!this.m_dataTH.Columns.Contains("DoiTuong"))
				{
					this.m_dataTH.Columns.Add("DoiTuong", typeof(string));
				}
				if (!this.m_dataTH.Columns.Contains("Tuyen"))
				{
					this.m_dataTH.Columns.Add("Tuyen", typeof(int));
				}
				foreach (object obj in this.m_dataTH.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["dung_tuyen"].ToString() == "1")
					{
						dataRow["ten_dung_tuyen"] = "I. Đúng Tuyến";
					}
					else if (dataRow["dung_tuyen"].ToString() == "0")
					{
						dataRow["ten_dung_tuyen"] = "II. Trái Tuyến";
					}
					else
					{
						dataRow["ten_dung_tuyen"] = "III. Dịch Vụ";
					}
					if (dataRow[KcbLuotkham.Columns.MaNoicapBhyt].ToString() == globalVariables.gv_strNoicapBHYT)
					{
						if (dataRow[KcbLuotkham.Columns.MaKcbbd].ToString() == globalVariables.gv_strNoiDKKCBBD)
						{
							dataRow["DoiTuong"] = globalVariables.GvStrTendoituongNoiTinhKcbbd;
							dataRow["Tuyen"] = 1;
						}
						else
						{
							dataRow["DoiTuong"] = globalVariables.GvStrTendoituongNoitinhKhongKcbbd;
							dataRow["Tuyen"] = 2;
						}
					}
					else
					{
						dataRow["DoiTuong"] = globalVariables.GvStrTendoituongNgoaitinh;
						dataRow["Tuyen"] = 3;
					}
					if (string.IsNullOrEmpty(dataRow["ten_nhombhyt"].ToString()))
					{
						dataRow["ten_nhombhyt"] = "Dịch vụ";
						dataRow["Tuyen"] = 0;
					}
					dataRow["NoiTT"] = "CSKCB";
					dataRow["LoaiKCB"] = "Ngoại";
					UIAction.SetValue4Prg(this.prgBar, 1);
				}
				this.m_dataTH.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0008CC8C File Offset: 0x0008AE8C
		private void LoadTh()
		{
			try
			{
				if (this.chktuyen.Checked)
				{
					this.m_dataTH = new BAOCAO_BHYT().BHYT_21A_PHANTUYEN(new DateTime?(this.dtpFromDate.Value), new DateTime?(this.dtpToDate.Value), "BHYT", new int?(-1), this.txtNhomBHYT.myCode, new int?(Utility.Int32Dbnull(this.cboTuyen.SelectedIndex - 1, -1)), Utility.sDbnull(globalVariables.gv_strNoiDKKCBBD, "01"), globalVariables.gv_strNoicapBHYT, Utility.sDbnull(this.txtKCBBDCode.Text, -1), this.chkKhacMa.Checked ? "KHAC" : "BANG");
					THU_VIEN_CHUNG.CreateXML(this.m_dataTH, "BHYT21A.xml");
					Utility.SetDataSourceForDataGridEx(this.grdListPhanTuyen, this.m_dataTH, true, true, "1=1", "");
					this.grdExcel.DataSource = this.m_dataTH;
				}
				else
				{
					this.m_dataTH = new BAOCAO_BHYT().BHYT_21A(new DateTime?(this.dtpFromDate.Value), new DateTime?(this.dtpToDate.Value), "BHYT", new int?(-1), this.txtNhomBHYT.myCode, new int?(Utility.Int32Dbnull(this.cboTuyen.SelectedIndex - 1, -1)), Utility.sDbnull(globalVariables.gv_strNoiDKKCBBD, "01"), globalVariables.gv_strNoicapBHYT, Utility.sDbnull(this.txtKCBBDCode.Text, -1), this.chkKhacMa.Checked ? "KHAC" : "BANG");
					THU_VIEN_CHUNG.CreateXML(this.m_dataTH, "BHYT21A.xml");
					Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dataTH, true, true, "1=1", "");
					this.grdExcel.DataSource = this.m_dataTH;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0008CEC0 File Offset: 0x0008B0C0
		private void ModifyCommands()
		{
			this.cmdPrint.Enabled = (this.m_dataTH != null && this.m_dataTH.Rows.Count > 0);
			this.cmdPreview.Enabled = this.cmdPrint.Enabled;
			this.cmdExcel.Enabled = this.cmdPrint.Enabled;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0008CF28 File Offset: 0x0008B128
		private void dtpFromDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpToDate.Value = this.dtpFromDate.Value;
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0008CF74 File Offset: 0x0008B174
		private void dtpToDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpFromDate.Value = this.dtpToDate.Value;
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0008CFC0 File Offset: 0x0008B1C0
		private void radChonQuy_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radChonQuy.Checked)
			{
				DateTime value = default(DateTime);
				DateTime value2 = default(DateTime);
				string text = Utility.sDbnull(this.cboQuy.SelectedValue);
				if (text != null)
				{
					if (text == "1")
					{
						value = new DateTime(this.dtpNam.Value.Year, 1, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 3, 31);
						goto IL_1C5;
					}
					if (text == "2")
					{
						value = new DateTime(this.dtpNam.Value.Year, 4, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 6, 30);
						goto IL_1C5;
					}
					if (text == "3")
					{
						value = new DateTime(this.dtpNam.Value.Year, 7, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 9, 30);
						goto IL_1C5;
					}
					if (text == "4")
					{
						value = new DateTime(this.dtpNam.Value.Year, 10, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
						goto IL_1C5;
					}
				}
				value = new DateTime(this.dtpNam.Value.Year, 1, 1);
				value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				IL_1C5:
				this.dtpFromDate.Value = value;
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0008D1B0 File Offset: 0x0008B3B0
		private void radChonThang_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radChonThang.Checked)
			{
				this.cboThang.SelectedIndex = 0;
				object selectedValue = this.cboThang.SelectedValue;
				DateTime value = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(selectedValue), 1);
				this.dtpFromDate.Value = value;
				DateTime value2 = value.AddMonths(1).AddDays(-1.0);
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0008D244 File Offset: 0x0008B444
		private void radChonNam_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radChonNam.Checked)
			{
				DateTime value = this.dtpNam.Value;
				DateTime value2 = new DateTime(this.dtpNam.Value.Year, 1, 1);
				this.dtpFromDate.Value = value2;
				DateTime value3 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				this.dtpToDate.Value = value3;
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0008D2CC File Offset: 0x0008B4CC
		private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.radChonThang.Checked)
			{
				object selectedValue = this.cboThang.SelectedValue;
				DateTime value = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(selectedValue), 1);
				this.dtpFromDate.Value = value;
				DateTime value2 = value.AddMonths(1).AddDays(-1.0);
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0008D354 File Offset: 0x0008B554
		private void cboQuy_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.radChonQuy.Checked)
			{
				DateTime value = default(DateTime);
				DateTime value2 = default(DateTime);
				string text = Utility.sDbnull(this.cboQuy.SelectedValue);
				if (text != null)
				{
					if (text == "1")
					{
						value = new DateTime(this.dtpNam.Value.Year, 1, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 3, 31);
						goto IL_1C5;
					}
					if (text == "2")
					{
						value = new DateTime(this.dtpNam.Value.Year, 4, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 6, 30);
						goto IL_1C5;
					}
					if (text == "3")
					{
						value = new DateTime(this.dtpNam.Value.Year, 7, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 9, 30);
						goto IL_1C5;
					}
					if (text == "4")
					{
						value = new DateTime(this.dtpNam.Value.Year, 10, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
						goto IL_1C5;
					}
				}
				value = new DateTime(this.dtpNam.Value.Year, 1, 1);
				value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				IL_1C5:
				this.dtpFromDate.Value = value;
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0008D544 File Offset: 0x0008B744
		private void dtpNam_ValueChanged(object sender, EventArgs e)
		{
			if (this.radChonNam.Checked)
			{
				DateTime value = this.dtpNam.Value;
				DateTime value2 = new DateTime(this.dtpNam.Value.Year, 1, 1);
				this.dtpFromDate.Value = value2;
				DateTime value3 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				this.dtpToDate.Value = value3;
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0008D5CC File Offset: 0x0008B7CC
		private void chktuyen_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chktuyen.Checked)
			{
				this.m_dataTH = null;
				this.grdList.DataSource = (this.grdListPhanTuyen.DataSource = null);
				this.grdList.SendToBack();
				this.grdListPhanTuyen.BringToFront();
			}
			else
			{
				this.m_dataTH = null;
				this.grdList.DataSource = (this.grdListPhanTuyen.DataSource = null);
				this.grdListPhanTuyen.SendToBack();
				this.grdList.BringToFront();
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0008D668 File Offset: 0x0008B868
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0008D6A0 File Offset: 0x0008B8A0
		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(BHYT_21A));
			UIComboBoxItem uicomboBoxItem = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem2 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem3 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem4 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem5 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem6 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem7 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem8 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem9 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem10 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem11 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem12 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem13 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem14 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem15 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem16 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem17 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem18 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem19 = new UIComboBoxItem();
			GridEXLayout gridEXLayout = new GridEXLayout();
			GridEXLayout gridEXLayout2 = new GridEXLayout();
			GridEXLayout gridEXLayout3 = new GridEXLayout();
			this.pnlHeader = new Panel();
			this.baocaO_TIEUDE1 = new BAOCAO_TIEUDE();
			this.pnlSearch = new Panel();
			this.chktuyen = new UICheckBox();
			this.radChonNgay = new UIRadioButton();
			this.cboQuy = new UIComboBox();
			this.radChonNam = new UIRadioButton();
			this.radChonQuy = new UIRadioButton();
			this.radChonThang = new UIRadioButton();
			this.dtpNam = new CalendarCombo();
			this.cboThang = new UIComboBox();
			this.cboTuyen = new UIComboBox();
			this.cboObjectType = new UIComboBox();
			this.txtNhomBHYT = new AutoCompleteTextbox_Danhmucchung();
			this.txtKCBBDCode = new TextBox();
			this.label1 = new Label();
			this.txtTPCode = new TextBox();
			this.chkKhacMa = new UICheckBox();
			this.txtKCBBD = new AutoCompleteTextbox();
			this.txtTinhthanh = new AutoCompleteTextbox();
			this.label9 = new Label();
			this.label8 = new Label();
			this.label4 = new Label();
			this.groupBox1 = new GroupBox();
			this.optChitiet = new RadioButton();
			this.optTonghop = new RadioButton();
			this.cmdSearch = new UIButton();
			this.label3 = new Label();
			this.dtpToDate = new CalendarCombo();
			this.dtpFromDate = new CalendarCombo();
			this.pnlfunctions = new Panel();
			this.uiGroupBox1 = new UIGroupBox();
			this.radTheo3360 = new RadioButton();
			this.radTheo20AHD = new RadioButton();
			this.prgBar = new ProgressBar();
			this.cmdExcel = new UIButton();
			this.cmdPrint = new UIButton();
			this.cmdPreview = new UIButton();
			this.dtpNgayIn = new CalendarCombo();
			this.label5 = new Label();
			this.grdList = new GridEX();
			this.saveFileDialog1 = new SaveFileDialog();
			this.gridEXExporter1 = new GridEXExporter(this.components);
			this.grdExcel = new GridEX();
			this.grdListPhanTuyen = new GridEX();
			this.pnlHeader.SuspendLayout();
			this.pnlSearch.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.pnlfunctions.SuspendLayout();
			((ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((ISupportInitialize)this.grdList).BeginInit();
			((ISupportInitialize)this.grdExcel).BeginInit();
			((ISupportInitialize)this.grdListPhanTuyen).BeginInit();
			base.SuspendLayout();
			this.pnlHeader.Controls.Add(this.baocaO_TIEUDE1);
			this.pnlHeader.Dock = DockStyle.Top;
			this.pnlHeader.Location = new Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new Size(1024, 48);
			this.pnlHeader.TabIndex = 6;
			this.baocaO_TIEUDE1.Dock = DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "BHYT21A";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "";
			this.baocaO_TIEUDE1.PicImg = (Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new Size(1024, 43);
			this.baocaO_TIEUDE1.TabIndex = 4;
			this.baocaO_TIEUDE1.TIEUDE = "THỐNG KÊ TÌNH HÌNH SỬ DỤNG DỊCH VỤ KĨ THUẬT";
			this.baocaO_TIEUDE1.TitleFont = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.pnlSearch.Controls.Add(this.chktuyen);
			this.pnlSearch.Controls.Add(this.radChonNgay);
			this.pnlSearch.Controls.Add(this.cboQuy);
			this.pnlSearch.Controls.Add(this.radChonNam);
			this.pnlSearch.Controls.Add(this.radChonQuy);
			this.pnlSearch.Controls.Add(this.radChonThang);
			this.pnlSearch.Controls.Add(this.dtpNam);
			this.pnlSearch.Controls.Add(this.cboThang);
			this.pnlSearch.Controls.Add(this.cboTuyen);
			this.pnlSearch.Controls.Add(this.cboObjectType);
			this.pnlSearch.Controls.Add(this.txtNhomBHYT);
			this.pnlSearch.Controls.Add(this.txtKCBBDCode);
			this.pnlSearch.Controls.Add(this.label1);
			this.pnlSearch.Controls.Add(this.txtTPCode);
			this.pnlSearch.Controls.Add(this.chkKhacMa);
			this.pnlSearch.Controls.Add(this.txtKCBBD);
			this.pnlSearch.Controls.Add(this.txtTinhthanh);
			this.pnlSearch.Controls.Add(this.label9);
			this.pnlSearch.Controls.Add(this.label8);
			this.pnlSearch.Controls.Add(this.label4);
			this.pnlSearch.Controls.Add(this.groupBox1);
			this.pnlSearch.Controls.Add(this.cmdSearch);
			this.pnlSearch.Controls.Add(this.label3);
			this.pnlSearch.Controls.Add(this.dtpToDate);
			this.pnlSearch.Controls.Add(this.dtpFromDate);
			this.pnlSearch.Dock = DockStyle.Top;
			this.pnlSearch.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlSearch.Location = new Point(0, 48);
			this.pnlSearch.Name = "pnlSearch";
			this.pnlSearch.Size = new Size(1024, 81);
			this.pnlSearch.TabIndex = 10;
			this.chktuyen.Checked = true;
			this.chktuyen.CheckState = CheckState.Checked;
			this.chktuyen.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chktuyen.ForeColor = Color.Black;
			this.chktuyen.Location = new Point(612, 15);
			this.chktuyen.Name = "chktuyen";
			this.chktuyen.Size = new Size(251, 23);
			this.chktuyen.TabIndex = 299;
			this.chktuyen.TabStop = false;
			this.chktuyen.Text = "Phân tuyến";
			this.chktuyen.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.chktuyen.CheckedChanged += this.chktuyen_CheckedChanged;
			this.radChonNgay.Checked = true;
			this.radChonNgay.Location = new Point(3, 42);
			this.radChonNgay.Name = "radChonNgay";
			this.radChonNgay.Size = new Size(82, 23);
			this.radChonNgay.TabIndex = 298;
			this.radChonNgay.TabStop = true;
			this.radChonNgay.Text = "Chọn ngày ";
			this.radChonNgay.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.cboQuy.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Quý 1";
			uicomboBoxItem.Value = 1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Quý 2";
			uicomboBoxItem2.Value = 2;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Quý 3";
			uicomboBoxItem3.Value = 3;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Quý 4";
			uicomboBoxItem4.Value = 4;
			this.cboQuy.Items.AddRange(new UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4
			});
			this.cboQuy.Location = new Point(268, 18);
			this.cboQuy.Name = "cboQuy";
			this.cboQuy.Size = new Size(101, 21);
			this.cboQuy.TabIndex = 293;
			this.cboQuy.Text = "Chọn Quý";
			this.cboQuy.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.cboQuy.SelectedIndexChanged += this.cboQuy_SelectedIndexChanged;
			this.radChonNam.Location = new Point(373, 18);
			this.radChonNam.Name = "radChonNam";
			this.radChonNam.Size = new Size(82, 23);
			this.radChonNam.TabIndex = 297;
			this.radChonNam.Text = "Chọn Năm";
			this.radChonNam.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.radChonNam.CheckedChanged += this.radChonNam_CheckedChanged;
			this.radChonQuy.Location = new Point(194, 18);
			this.radChonQuy.Name = "radChonQuy";
			this.radChonQuy.Size = new Size(82, 23);
			this.radChonQuy.TabIndex = 296;
			this.radChonQuy.Text = "Chọn Quý";
			this.radChonQuy.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.radChonQuy.CheckedChanged += this.radChonQuy_CheckedChanged;
			this.radChonThang.Location = new Point(3, 18);
			this.radChonThang.Name = "radChonThang";
			this.radChonThang.Size = new Size(82, 23);
			this.radChonThang.TabIndex = 295;
			this.radChonThang.Text = "Chọn tháng";
			this.radChonThang.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.radChonThang.CheckedChanged += this.radChonThang_CheckedChanged;
			this.dtpNam.CustomFormat = "yyyy ";
			this.dtpNam.DateFormat = DateFormat.Custom;
			this.dtpNam.DropDownCalendar.Name = "";
			this.dtpNam.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNam.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtpNam.Location = new Point(461, 18);
			this.dtpNam.Name = "dtpNam";
			this.dtpNam.ShowUpDown = true;
			this.dtpNam.Size = new Size(75, 21);
			this.dtpNam.TabIndex = 294;
			this.dtpNam.UseCompatibleTextRendering = true;
			this.dtpNam.Value = new DateTime(2014, 1, 1, 0, 0, 0, 0);
			this.dtpNam.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNam.ValueChanged += this.dtpNam_ValueChanged;
			this.cboThang.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Tháng 1";
			uicomboBoxItem5.Value = "1";
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Tháng 2";
			uicomboBoxItem6.Value = "2";
			uicomboBoxItem7.FormatStyle.Alpha = 0;
			uicomboBoxItem7.IsSeparator = false;
			uicomboBoxItem7.Text = "Tháng 3";
			uicomboBoxItem7.Value = "3";
			uicomboBoxItem8.FormatStyle.Alpha = 0;
			uicomboBoxItem8.IsSeparator = false;
			uicomboBoxItem8.Text = "Tháng 4";
			uicomboBoxItem8.Value = "4";
			uicomboBoxItem9.FormatStyle.Alpha = 0;
			uicomboBoxItem9.IsSeparator = false;
			uicomboBoxItem9.Text = "Tháng 5";
			uicomboBoxItem9.Value = "5";
			uicomboBoxItem10.FormatStyle.Alpha = 0;
			uicomboBoxItem10.IsSeparator = false;
			uicomboBoxItem10.Text = "Tháng 6";
			uicomboBoxItem10.Value = "6";
			uicomboBoxItem11.FormatStyle.Alpha = 0;
			uicomboBoxItem11.IsSeparator = false;
			uicomboBoxItem11.Text = "Tháng 7";
			uicomboBoxItem11.Value = "7";
			uicomboBoxItem12.FormatStyle.Alpha = 0;
			uicomboBoxItem12.IsSeparator = false;
			uicomboBoxItem12.Text = "Tháng 8";
			uicomboBoxItem12.Value = "8";
			uicomboBoxItem13.FormatStyle.Alpha = 0;
			uicomboBoxItem13.IsSeparator = false;
			uicomboBoxItem13.Text = "Tháng 9";
			uicomboBoxItem13.Value = "9";
			uicomboBoxItem14.FormatStyle.Alpha = 0;
			uicomboBoxItem14.IsSeparator = false;
			uicomboBoxItem14.Text = "Tháng 10";
			uicomboBoxItem14.Value = "10";
			uicomboBoxItem15.FormatStyle.Alpha = 0;
			uicomboBoxItem15.IsSeparator = false;
			uicomboBoxItem15.Text = "Tháng 11";
			uicomboBoxItem15.Value = "11";
			uicomboBoxItem16.FormatStyle.Alpha = 0;
			uicomboBoxItem16.IsSeparator = false;
			uicomboBoxItem16.Text = "Tháng 12";
			uicomboBoxItem16.Value = "12";
			this.cboThang.Items.AddRange(new UIComboBoxItem[]
			{
				uicomboBoxItem5,
				uicomboBoxItem6,
				uicomboBoxItem7,
				uicomboBoxItem8,
				uicomboBoxItem9,
				uicomboBoxItem10,
				uicomboBoxItem11,
				uicomboBoxItem12,
				uicomboBoxItem13,
				uicomboBoxItem14,
				uicomboBoxItem15,
				uicomboBoxItem16
			});
			this.cboThang.Location = new Point(86, 18);
			this.cboThang.Name = "cboThang";
			this.cboThang.Size = new Size(100, 21);
			this.cboThang.TabIndex = 292;
			this.cboThang.Text = "Chọn tháng";
			this.cboThang.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.cboThang.SelectedIndexChanged += this.cboThang_SelectedIndexChanged;
			this.cboTuyen.ComboStyle = Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboTuyen.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			uicomboBoxItem17.FormatStyle.Alpha = 0;
			uicomboBoxItem17.IsSeparator = false;
			uicomboBoxItem17.Text = "Tất cả";
			uicomboBoxItem17.Value = -1;
			uicomboBoxItem18.FormatStyle.Alpha = 0;
			uicomboBoxItem18.IsSeparator = false;
			uicomboBoxItem18.Text = "Đúng tuyến";
			uicomboBoxItem18.Value = 1;
			uicomboBoxItem19.FormatStyle.Alpha = 0;
			uicomboBoxItem19.IsSeparator = false;
			uicomboBoxItem19.Text = "Trái tuyến";
			uicomboBoxItem19.Value = 0;
			this.cboTuyen.Items.AddRange(new UIComboBoxItem[]
			{
				uicomboBoxItem17,
				uicomboBoxItem18,
				uicomboBoxItem19
			});
			this.cboTuyen.Location = new Point(869, 39);
			this.cboTuyen.Name = "cboTuyen";
			this.cboTuyen.Size = new Size(10, 21);
			this.cboTuyen.TabIndex = 279;
			this.cboTuyen.TabStop = false;
			this.cboTuyen.Visible = false;
			this.cboTuyen.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.cboObjectType.ComboStyle = Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboObjectType.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.cboObjectType.Location = new Point(875, 44);
			this.cboObjectType.Name = "cboObjectType";
			this.cboObjectType.Size = new Size(10, 21);
			this.cboObjectType.TabIndex = 278;
			this.cboObjectType.TabStop = false;
			this.cboObjectType.Visible = false;
			this.cboObjectType.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.txtNhomBHYT._backcolor = Color.FromArgb(192, 255, 255);
			this.txtNhomBHYT._Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtNhomBHYT._TextAlign = HorizontalAlignment.Left;
			this.txtNhomBHYT.AddValues = true;
			this.txtNhomBHYT.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtNhomBHYT.AutoCompleteList");
			this.txtNhomBHYT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhomBHYT.CaseSensitive = false;
			this.txtNhomBHYT.CompareNoID = true;
			this.txtNhomBHYT.DefaultCode = "-1";
			this.txtNhomBHYT.DefaultID = "-1";
			this.txtNhomBHYT.Drug_ID = null;
			this.txtNhomBHYT.ExtraWidth = 100;
			this.txtNhomBHYT.FillValueAfterSelect = false;
			this.txtNhomBHYT.LOAI_DANHMUC = "NHOMBHYT";
			this.txtNhomBHYT.Location = new Point(872, 43);
			this.txtNhomBHYT.MaxHeight = 300;
			this.txtNhomBHYT.MinTypedCharacters = 2;
			this.txtNhomBHYT.MyCode = "-1";
			this.txtNhomBHYT.MyID = "-1";
			this.txtNhomBHYT.Name = "txtNhomBHYT";
			this.txtNhomBHYT.RaiseEvent = false;
			this.txtNhomBHYT.RaiseEventEnter = false;
			this.txtNhomBHYT.RaiseEventEnterWhenEmpty = false;
			this.txtNhomBHYT.SelectedIndex = -1;
			this.txtNhomBHYT.Size = new Size(10, 21);
			this.txtNhomBHYT.splitChar = '@';
			this.txtNhomBHYT.splitCharIDAndCode = '#';
			this.txtNhomBHYT.TabIndex = 5;
			this.txtNhomBHYT.TakeCode = false;
			this.txtNhomBHYT.txtMyCode = null;
			this.txtNhomBHYT.txtMyCode_Edit = null;
			this.txtNhomBHYT.txtMyID = null;
			this.txtNhomBHYT.txtMyID_Edit = null;
			this.txtNhomBHYT.txtMyName = null;
			this.txtNhomBHYT.txtMyName_Edit = null;
			this.txtNhomBHYT.txtNext = null;
			this.txtNhomBHYT.Visible = false;
			this.txtKCBBDCode.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtKCBBDCode.Location = new Point(869, 43);
			this.txtKCBBDCode.Name = "txtKCBBDCode";
			this.txtKCBBDCode.Size = new Size(10, 21);
			this.txtKCBBDCode.TabIndex = 63;
			this.txtKCBBDCode.Text = "-1";
			this.txtKCBBDCode.Visible = false;
			this.label1.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label1.ForeColor = Color.Black;
			this.label1.Location = new Point(872, 42);
			this.label1.Name = "label1";
			this.label1.Size = new Size(10, 23);
			this.label1.TabIndex = 84;
			this.label1.Text = "Đối tượng:";
			this.label1.TextAlign = ContentAlignment.MiddleRight;
			this.label1.Visible = false;
			this.txtTPCode.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtTPCode.Location = new Point(869, 44);
			this.txtTPCode.Name = "txtTPCode";
			this.txtTPCode.Size = new Size(10, 21);
			this.txtTPCode.TabIndex = 62;
			this.txtTPCode.Text = "-1";
			this.txtTPCode.Visible = false;
			this.chkKhacMa.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkKhacMa.ForeColor = Color.Black;
			this.chkKhacMa.Location = new Point(612, 44);
			this.chkKhacMa.Name = "chkKhacMa";
			this.chkKhacMa.Size = new Size(92, 23);
			this.chkKhacMa.TabIndex = 4;
			this.chkKhacMa.TabStop = false;
			this.chkKhacMa.Text = "Khác KCBBĐ:";
			this.chkKhacMa.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.txtKCBBD._backcolor = Color.FromArgb(192, 255, 255);
			this.txtKCBBD._Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtKCBBD._TextAlign = HorizontalAlignment.Left;
			this.txtKCBBD.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.txtKCBBD.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtKCBBD.AutoCompleteList");
			this.txtKCBBD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKCBBD.CaseSensitive = false;
			this.txtKCBBD.CompareNoID = true;
			this.txtKCBBD.DefaultCode = "-1";
			this.txtKCBBD.DefaultID = "-1";
			this.txtKCBBD.Drug_ID = null;
			this.txtKCBBD.ExtraWidth = 0;
			this.txtKCBBD.FillValueAfterSelect = false;
			this.txtKCBBD.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtKCBBD.Location = new Point(710, 45);
			this.txtKCBBD.MaxHeight = 289;
			this.txtKCBBD.MinTypedCharacters = 2;
			this.txtKCBBD.MyCode = "-1";
			this.txtKCBBD.MyID = "-1";
			this.txtKCBBD.MyText = "";
			this.txtKCBBD.Name = "txtKCBBD";
			this.txtKCBBD.RaiseEvent = false;
			this.txtKCBBD.RaiseEventEnter = false;
			this.txtKCBBD.RaiseEventEnterWhenEmpty = false;
			this.txtKCBBD.SelectedIndex = -1;
			this.txtKCBBD.Size = new Size(153, 21);
			this.txtKCBBD.splitChar = '@';
			this.txtKCBBD.splitCharIDAndCode = '#';
			this.txtKCBBD.TabIndex = 4;
			this.txtKCBBD.TakeCode = false;
			this.txtKCBBD.txtMyCode = this.txtKCBBDCode;
			this.txtKCBBD.txtMyCode_Edit = null;
			this.txtKCBBD.txtMyID = null;
			this.txtKCBBD.txtMyID_Edit = null;
			this.txtKCBBD.txtMyName = null;
			this.txtKCBBD.txtMyName_Edit = null;
			this.txtKCBBD.txtNext = null;
			this.txtTinhthanh._backcolor = Color.FromArgb(192, 255, 255);
			this.txtTinhthanh._Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtTinhthanh._TextAlign = HorizontalAlignment.Left;
			this.txtTinhthanh.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtTinhthanh.AutoCompleteList");
			this.txtTinhthanh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTinhthanh.CaseSensitive = false;
			this.txtTinhthanh.CompareNoID = true;
			this.txtTinhthanh.DefaultCode = "-1";
			this.txtTinhthanh.DefaultID = "-1";
			this.txtTinhthanh.Drug_ID = null;
			this.txtTinhthanh.ExtraWidth = 200;
			this.txtTinhthanh.FillValueAfterSelect = false;
			this.txtTinhthanh.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtTinhthanh.Location = new Point(461, 46);
			this.txtTinhthanh.MaxHeight = 289;
			this.txtTinhthanh.MinTypedCharacters = 2;
			this.txtTinhthanh.MyCode = "-1";
			this.txtTinhthanh.MyID = "-1";
			this.txtTinhthanh.MyText = "";
			this.txtTinhthanh.Name = "txtTinhthanh";
			this.txtTinhthanh.RaiseEvent = true;
			this.txtTinhthanh.RaiseEventEnter = false;
			this.txtTinhthanh.RaiseEventEnterWhenEmpty = false;
			this.txtTinhthanh.SelectedIndex = -1;
			this.txtTinhthanh.Size = new Size(142, 21);
			this.txtTinhthanh.splitChar = '@';
			this.txtTinhthanh.splitCharIDAndCode = '#';
			this.txtTinhthanh.TabIndex = 3;
			this.txtTinhthanh.TakeCode = false;
			this.txtTinhthanh.txtMyCode = this.txtTPCode;
			this.txtTinhthanh.txtMyCode_Edit = null;
			this.txtTinhthanh.txtMyID = null;
			this.txtTinhthanh.txtMyID_Edit = null;
			this.txtTinhthanh.txtMyName = null;
			this.txtTinhthanh.txtMyName_Edit = null;
			this.txtTinhthanh.txtNext = null;
			this.label9.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label9.Location = new Point(379, 45);
			this.label9.Name = "label9";
			this.label9.Size = new Size(76, 23);
			this.label9.TabIndex = 58;
			this.label9.Text = "Tỉnh/T.Phố:";
			this.label9.TextAlign = ContentAlignment.MiddleRight;
			this.label8.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label8.Location = new Point(869, 28);
			this.label8.Name = "label8";
			this.label8.Size = new Size(10, 23);
			this.label8.TabIndex = 57;
			this.label8.Text = "Tuyến:";
			this.label8.TextAlign = ContentAlignment.MiddleRight;
			this.label8.Visible = false;
			this.label4.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label4.ForeColor = Color.RoyalBlue;
			this.label4.Location = new Point(872, 44);
			this.label4.Name = "label4";
			this.label4.Size = new Size(10, 23);
			this.label4.TabIndex = 53;
			this.label4.Text = "Nhóm:";
			this.label4.Visible = false;
			this.groupBox1.Controls.Add(this.optChitiet);
			this.groupBox1.Controls.Add(this.optTonghop);
			this.groupBox1.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.groupBox1.Location = new Point(869, 54);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new Size(10, 10);
			this.groupBox1.TabIndex = 10;
			this.groupBox1.TabStop = false;
			this.groupBox1.Visible = false;
			this.optChitiet.AutoSize = true;
			this.optChitiet.Location = new Point(108, 12);
			this.optChitiet.Name = "optChitiet";
			this.optChitiet.Size = new Size(63, 19);
			this.optChitiet.TabIndex = 1;
			this.optChitiet.Text = "Chi tiết";
			this.optChitiet.UseVisualStyleBackColor = true;
			this.optTonghop.AutoSize = true;
			this.optTonghop.Checked = true;
			this.optTonghop.Location = new Point(24, 12);
			this.optTonghop.Name = "optTonghop";
			this.optTonghop.Size = new Size(78, 19);
			this.optTonghop.TabIndex = 0;
			this.optTonghop.TabStop = true;
			this.optTonghop.Text = "Tổng hợp";
			this.optTonghop.UseVisualStyleBackColor = true;
			this.cmdSearch.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdSearch.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new Size(0, 0);
			this.cmdSearch.Location = new Point(881, 18);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new Size(140, 55);
			this.cmdSearch.TabIndex = 8;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.cmdSearch.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.label3.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label3.Location = new Point(191, 42);
			this.label3.Name = "label3";
			this.label3.Size = new Size(61, 23);
			this.label3.TabIndex = 45;
			this.label3.Text = "đến ngày:";
			this.label3.TextAlign = ContentAlignment.MiddleRight;
			this.dtpToDate.CustomFormat = "dd/MM/yyyy";
			this.dtpToDate.DateFormat = DateFormat.Custom;
			this.dtpToDate.DropDownCalendar.Name = "";
			this.dtpToDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpToDate.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtpToDate.Location = new Point(268, 45);
			this.dtpToDate.Name = "dtpToDate";
			this.dtpToDate.ShowUpDown = true;
			this.dtpToDate.Size = new Size(101, 21);
			this.dtpToDate.TabIndex = 2;
			this.dtpToDate.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.dtpToDate.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtpFromDate.DateFormat = DateFormat.Custom;
			this.dtpFromDate.DropDownCalendar.FirstDayOfWeek = CalendarDayOfWeek.Sunday;
			this.dtpFromDate.DropDownCalendar.Name = "";
			this.dtpFromDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpFromDate.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtpFromDate.Location = new Point(86, 43);
			this.dtpFromDate.Name = "dtpFromDate";
			this.dtpFromDate.ShowUpDown = true;
			this.dtpFromDate.Size = new Size(100, 21);
			this.dtpFromDate.TabIndex = 1;
			this.dtpFromDate.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.dtpFromDate.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.pnlfunctions.Controls.Add(this.uiGroupBox1);
			this.pnlfunctions.Controls.Add(this.prgBar);
			this.pnlfunctions.Controls.Add(this.cmdExcel);
			this.pnlfunctions.Controls.Add(this.cmdPrint);
			this.pnlfunctions.Controls.Add(this.cmdPreview);
			this.pnlfunctions.Controls.Add(this.dtpNgayIn);
			this.pnlfunctions.Controls.Add(this.label5);
			this.pnlfunctions.Dock = DockStyle.Bottom;
			this.pnlfunctions.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlfunctions.Location = new Point(0, 499);
			this.pnlfunctions.Name = "pnlfunctions";
			this.pnlfunctions.Size = new Size(1024, 69);
			this.pnlfunctions.TabIndex = 11;
			this.uiGroupBox1.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.uiGroupBox1.Controls.Add(this.radTheo3360);
			this.uiGroupBox1.Controls.Add(this.radTheo20AHD);
			this.uiGroupBox1.Font = new Font("Arial", 9f);
			this.uiGroupBox1.Location = new Point(481, 10);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new Size(112, 50);
			this.uiGroupBox1.TabIndex = 57;
			this.uiGroupBox1.VisualStyle = PanelVisualStyle.Office2003;
			this.radTheo3360.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.radTheo3360.AutoSize = true;
			this.radTheo3360.Checked = true;
			this.radTheo3360.Location = new Point(8, 11);
			this.radTheo3360.Name = "radTheo3360";
			this.radTheo3360.Size = new Size(53, 19);
			this.radTheo3360.TabIndex = 53;
			this.radTheo3360.TabStop = true;
			this.radTheo3360.Text = "3360";
			this.radTheo3360.UseVisualStyleBackColor = true;
			this.radTheo20AHD.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.radTheo20AHD.AutoSize = true;
			this.radTheo20AHD.Location = new Point(8, 28);
			this.radTheo20AHD.Name = "radTheo20AHD";
			this.radTheo20AHD.Size = new Size(61, 19);
			this.radTheo20AHD.TabIndex = 52;
			this.radTheo20AHD.Text = "21-HD";
			this.radTheo20AHD.UseVisualStyleBackColor = true;
			this.prgBar.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.prgBar.Location = new Point(9, 30);
			this.prgBar.Name = "prgBar";
			this.prgBar.Size = new Size(466, 32);
			this.prgBar.TabIndex = 18;
			this.prgBar.Visible = false;
			this.cmdExcel.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdExcel.Enabled = false;
			this.cmdExcel.Image = (Image)componentResourceManager.GetObject("cmdExcel.Image");
			this.cmdExcel.ImageSize = new Size(24, 24);
			this.cmdExcel.Location = new Point(888, 25);
			this.cmdExcel.Name = "cmdExcel";
			this.cmdExcel.Size = new Size(130, 39);
			this.cmdExcel.TabIndex = 17;
			this.cmdExcel.Text = "Excel";
			this.cmdExcel.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdPrint.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPrint.Enabled = false;
			this.cmdPrint.Image = (Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new Size(24, 24);
			this.cmdPrint.Location = new Point(606, 25);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new Size(130, 39);
			this.cmdPrint.TabIndex = 13;
			this.cmdPrint.Text = "In";
			this.cmdPrint.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdPreview.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPreview.Enabled = false;
			this.cmdPreview.Image = (Image)componentResourceManager.GetObject("cmdPreview.Image");
			this.cmdPreview.ImageSize = new Size(24, 24);
			this.cmdPreview.Location = new Point(747, 25);
			this.cmdPreview.Name = "cmdPreview";
			this.cmdPreview.Size = new Size(130, 39);
			this.cmdPreview.TabIndex = 12;
			this.cmdPreview.Text = "Xem trước khi in";
			this.cmdPreview.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.dtpNgayIn.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.dtpNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayIn.DateFormat = DateFormat.Custom;
			this.dtpNgayIn.DropDownCalendar.Name = "";
			this.dtpNgayIn.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpNgayIn.ForeColor = Color.Black;
			this.dtpNgayIn.Location = new Point(60, 5);
			this.dtpNgayIn.Name = "dtpNgayIn";
			this.dtpNgayIn.ShowUpDown = true;
			this.dtpNgayIn.Size = new Size(126, 21);
			this.dtpNgayIn.TabIndex = 49;
			this.dtpNgayIn.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.dtpNgayIn.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.label5.ForeColor = Color.Black;
			this.label5.Location = new Point(9, 4);
			this.label5.Name = "label5";
			this.label5.Size = new Size(55, 23);
			this.label5.TabIndex = 50;
			this.label5.Text = "Ngày in:";
			this.label5.TextAlign = ContentAlignment.MiddleRight;
			this.grdList.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.AllowDrop = true;
			this.grdList.AlternatingColors = true;
			this.grdList.AutoEdit = true;
			this.grdList.CardColumnHeaderFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grdList.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.grdList.GroupRowFormatStyle.ForeColor = Color.FromArgb(0, 0, 64);
			this.grdList.HeaderFormatStyle.FontBold = Janus.Windows.GridEX.TriState.False;
			this.grdList.Location = new Point(0, 129);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaderContent = RowHeaderContent.RowIndex;
			this.grdList.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new Size(1024, 370);
			this.grdList.TabIndex = 49;
			this.grdList.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdExcel.ColumnAutoResize = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdExcel_DesignTimeLayout.LayoutString");
			this.grdExcel.DesignTimeLayout = gridEXLayout2;
			this.grdExcel.Dock = DockStyle.Bottom;
			this.grdExcel.DynamicFiltering = true;
			this.grdExcel.FilterRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdExcel.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grdExcel.FocusCellDisplayMode = FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdExcel.Font = new Font("Microsoft Sans Serif", 8.25f);
			this.grdExcel.GroupByBoxVisible = false;
			this.grdExcel.GroupMode = GroupMode.Collapsed;
			this.grdExcel.GroupRowFormatStyle.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold);
			this.grdExcel.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grdExcel.GroupTotalRowFormatStyle.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
			this.grdExcel.GroupTotals = GroupTotals.Always;
			this.grdExcel.Location = new Point(0, 393);
			this.grdExcel.Name = "grdExcel";
			this.grdExcel.RecordNavigator = true;
			this.grdExcel.RowHeaderContent = RowHeaderContent.RowIndex;
			this.grdExcel.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdExcel.Size = new Size(1024, 106);
			this.grdExcel.TabIndex = 276;
			this.grdExcel.TabStop = false;
			this.grdExcel.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdExcel.TotalRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdExcel.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdExcel.Visible = false;
			this.grdListPhanTuyen.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListPhanTuyen.AllowDrop = true;
			this.grdListPhanTuyen.AlternatingColors = true;
			this.grdListPhanTuyen.AutoEdit = true;
			this.grdListPhanTuyen.CardColumnHeaderFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grdListPhanTuyen.ColumnAutoResize = true;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdListPhanTuyen_DesignTimeLayout.LayoutString");
			this.grdListPhanTuyen.DesignTimeLayout = gridEXLayout3;
			this.grdListPhanTuyen.Dock = DockStyle.Fill;
			this.grdListPhanTuyen.DynamicFiltering = true;
			this.grdListPhanTuyen.FilterMode = FilterMode.Automatic;
			this.grdListPhanTuyen.FilterRowFormatStyle.BackColor = Color.FromArgb(192, 255, 192);
			this.grdListPhanTuyen.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grdListPhanTuyen.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.grdListPhanTuyen.GroupByBoxVisible = false;
			this.grdListPhanTuyen.GroupRowFormatStyle.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.grdListPhanTuyen.GroupRowFormatStyle.ForeColor = Color.FromArgb(0, 0, 64);
			this.grdListPhanTuyen.GroupTotals = GroupTotals.Always;
			this.grdListPhanTuyen.HeaderFormatStyle.FontBold = Janus.Windows.GridEX.TriState.False;
			this.grdListPhanTuyen.Location = new Point(0, 129);
			this.grdListPhanTuyen.Name = "grdListPhanTuyen";
			this.grdListPhanTuyen.RecordNavigator = true;
			this.grdListPhanTuyen.RowHeaderContent = RowHeaderContent.RowIndex;
			this.grdListPhanTuyen.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListPhanTuyen.Size = new Size(1024, 370);
			this.grdListPhanTuyen.TabIndex = 275;
			this.grdListPhanTuyen.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdListPhanTuyen.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.grdExcel);
			base.Controls.Add(this.grdListPhanTuyen);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.pnlfunctions);
			base.Controls.Add(this.pnlSearch);
			base.Controls.Add(this.pnlHeader);
			base.Name = "BHYT_21A";
			base.Size = new Size(1024, 568);
			this.pnlHeader.ResumeLayout(false);
			this.pnlSearch.ResumeLayout(false);
			this.pnlSearch.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.pnlfunctions.ResumeLayout(false);
			this.pnlfunctions.PerformLayout();
			((ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((ISupportInitialize)this.grdList).EndInit();
			((ISupportInitialize)this.grdExcel).EndInit();
			((ISupportInitialize)this.grdListPhanTuyen).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400079B RID: 1947
		private Logger log;

		// Token: 0x0400079C RID: 1948
		private DataTable m_dataTH;

		// Token: 0x0400079D RID: 1949
		private IContainer components = null;

		// Token: 0x0400079E RID: 1950
		private Panel pnlHeader;

		// Token: 0x0400079F RID: 1951
		private Panel pnlSearch;

		// Token: 0x040007A0 RID: 1952
		public AutoCompleteTextbox txtKCBBD;

		// Token: 0x040007A1 RID: 1953
		private TextBox txtKCBBDCode;

		// Token: 0x040007A2 RID: 1954
		public AutoCompleteTextbox txtTinhthanh;

		// Token: 0x040007A3 RID: 1955
		private TextBox txtTPCode;

		// Token: 0x040007A4 RID: 1956
		private Label label9;

		// Token: 0x040007A5 RID: 1957
		private Label label8;

		// Token: 0x040007A6 RID: 1958
		private Label label4;

		// Token: 0x040007A7 RID: 1959
		private GroupBox groupBox1;

		// Token: 0x040007A8 RID: 1960
		private RadioButton optChitiet;

		// Token: 0x040007A9 RID: 1961
		private RadioButton optTonghop;

		// Token: 0x040007AA RID: 1962
		private UIButton cmdSearch;

		// Token: 0x040007AB RID: 1963
		private Label label3;

		// Token: 0x040007AC RID: 1964
		public CalendarCombo dtpToDate;

		// Token: 0x040007AD RID: 1965
		public CalendarCombo dtpFromDate;

		// Token: 0x040007AE RID: 1966
		private Panel pnlfunctions;

		// Token: 0x040007AF RID: 1967
		private ProgressBar prgBar;

		// Token: 0x040007B0 RID: 1968
		private UIButton cmdExcel;

		// Token: 0x040007B1 RID: 1969
		private UIButton cmdPrint;

		// Token: 0x040007B2 RID: 1970
		private UIButton cmdPreview;

		// Token: 0x040007B3 RID: 1971
		private CalendarCombo dtpNgayIn;

		// Token: 0x040007B4 RID: 1972
		private Label label5;

		// Token: 0x040007B5 RID: 1973
		private GridEX grdList;

		// Token: 0x040007B6 RID: 1974
		private SaveFileDialog saveFileDialog1;

		// Token: 0x040007B7 RID: 1975
		private GridEXExporter gridEXExporter1;

		// Token: 0x040007B8 RID: 1976
		private UICheckBox chkKhacMa;

		// Token: 0x040007B9 RID: 1977
		private Label label1;

		// Token: 0x040007BA RID: 1978
		private BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x040007BB RID: 1979
		private AutoCompleteTextbox_Danhmucchung txtNhomBHYT;

		// Token: 0x040007BC RID: 1980
		private UIComboBox cboObjectType;

		// Token: 0x040007BD RID: 1981
		private UIComboBox cboTuyen;

		// Token: 0x040007BE RID: 1982
		private UIRadioButton radChonNgay;

		// Token: 0x040007BF RID: 1983
		private UIComboBox cboQuy;

		// Token: 0x040007C0 RID: 1984
		private UIRadioButton radChonNam;

		// Token: 0x040007C1 RID: 1985
		private UIRadioButton radChonQuy;

		// Token: 0x040007C2 RID: 1986
		private UIRadioButton radChonThang;

		// Token: 0x040007C3 RID: 1987
		private CalendarCombo dtpNam;

		// Token: 0x040007C4 RID: 1988
		private UIComboBox cboThang;

		// Token: 0x040007C5 RID: 1989
		private UICheckBox chktuyen;

		// Token: 0x040007C6 RID: 1990
		private GridEX grdExcel;

		// Token: 0x040007C7 RID: 1991
		private GridEX grdListPhanTuyen;

		// Token: 0x040007C8 RID: 1992
		private UIGroupBox uiGroupBox1;

		// Token: 0x040007C9 RID: 1993
		private RadioButton radTheo3360;

		// Token: 0x040007CA RID: 1994
		private RadioButton radTheo20AHD;
	}
}
