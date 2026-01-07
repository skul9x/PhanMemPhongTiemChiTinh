using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI.Tab;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;
using VNS.Libs.AppUI;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls
{
	// Token: 0x02000044 RID: 68
	public class BHYT_05A : UserControl
	{
		// Token: 0x060003FE RID: 1022 RVA: 0x0007F9FB File Offset: 0x0007DBFB
		public BHYT_05A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0007FA24 File Offset: 0x0007DC24
		private void InitEvents()
		{
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdPreview.Click += this.cmdPreview_Click;
			this.cmdExcel.Click += this.cmdExcel_Click;
			this.dtpFromDate.ValueChanged += this.dtpFromDate_ValueChanged;
			this.dtpToDate.ValueChanged += this.dtpToDate_ValueChanged;
			base.KeyDown += this.BHYT_05A_KeyDown;
			base.Load += this.BHYT_05A_Load;
			this.optChitiet.CheckedChanged += this.optChitiet_CheckedChanged;
			this.optTonghop.CheckedChanged += this.optTonghop_CheckedChanged;
			this.txtTinhthanh._OnSelectionChanged += this.txtTinhthanh__OnSelectionChanged;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0007FB30 File Offset: 0x0007DD30
		private void txtTinhthanh__OnSelectionChanged()
		{
			this.AutocompleteKCBBD();
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0007FB3A File Offset: 0x0007DD3A
		private void BHYT_05A_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0007FB3D File Offset: 0x0007DD3D
		private void optTonghop_CheckedChanged(object sender, EventArgs e)
		{
			this.tabGrid.SelectedTab = this.tabTH;
			this.ModifyCommands();
			this.baocaO_TIEUDE1.Init("BHYT_05A_TH");
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0007FB6A File Offset: 0x0007DD6A
		private void optChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.tabGrid.SelectedTab = this.tabCt;
			this.ModifyCommands();
			this.baocaO_TIEUDE1.Init("BHYT_05A_CT");
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0007FB98 File Offset: 0x0007DD98
		public void Init()
		{
			this.log = LogManager.GetCurrentClassLogger();
			this.AutocompleteDmuc();
			this.dtpNgayIn.Value = globalVariables.SysDate;
			this.dtpFromDate.Value = globalVariables.SysDate;
			this.dtpToDate.Value = globalVariables.SysDate;
			this.baocaO_TIEUDE1.Init("BHYT_05A_TH");
			DataBinding.BindDataCombox(this.cboNhom, THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOMBHYT", true), DmucChung.Columns.Ma, DmucChung.Columns.Ten);
			if (this.cboNhom.DataSource != null && this.cboNhom.Items.Count > 0)
			{
				this.cboNhom.SelectedIndex = 0;
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0007FCEC File Offset: 0x0007DEEC
		private void AutocompleteKCBBD()
		{
			DataTable dataTable = null;
			try
			{
				DataRow[] array = globalVariables.gv_dtDmucNoiKCBBD.Select(DmucNoiKCBBD.MaDiachinhColumn.ColumnName + "='" + Utility.DoTrim(this.txtTPCode.Text) + "'");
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
							string[] array2 = text.ToLower().Split(new char[]
							{
								' '
							});
							string text3 = "";
							foreach (string text4 in array2)
							{
								if (text4.Trim() != "")
								{
									text3 = text3 + text4 + " ";
								}
							}
							text2 += text3;
							foreach (string text4 in array2)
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
					p[DmucNoiKCBBD.IdKcbbdColumn.ColumnName].ToString(),
					"#",
					p[DmucNoiKCBBD.MaKcbbdColumn.ColumnName].ToString(),
					"@",
					p[DmucNoiKCBBD.TenKcbbdColumn.ColumnName].ToString(),
					"@",
					p["shortcut"].ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtKCBBD.AutoCompleteList = autoCompleteList;
				this.txtKCBBD.TextAlign = HorizontalAlignment.Center;
				this.txtKCBBD.CaseSensitive = false;
				this.txtKCBBD.MinTypedCharacters = 1;
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x000800A0 File Offset: 0x0007E2A0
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
				select string.Concat(new string[]
				{
					p[DmucDiachinh.MaDiachinhColumn.ColumnName].ToString(),
					"#",
					p[DmucDiachinh.MaDiachinhColumn.ColumnName].ToString(),
					"@",
					p[DmucDiachinh.TenDiachinhColumn.ColumnName].ToString(),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtTinhthanh.AutoCompleteList = autoCompleteList;
				this.txtTinhthanh.TextAlign = HorizontalAlignment.Center;
				this.txtTinhthanh.CaseSensitive = false;
				this.txtTinhthanh.MinTypedCharacters = 1;
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x000803B4 File Offset: 0x0007E5B4
		private void BHYT_05A_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x000803E0 File Offset: 0x0007E5E0
		private void cmdExcel_Click(object sender, EventArgs e)
		{
			this.gridEXExporter1.GridEX = (this.optTonghop.Checked ? this.grdListTH : this.grdListCT);
			if (this.gridEXExporter1.GridEX.RowCount <= 0)
			{
				Utility.ShowMsg("Không có dữ liệu", "Thông báo");
			}
			else
			{
				this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
				this.saveFileDialog1.FileName = "BaoCaoBHYT-05A.xls";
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

		// Token: 0x06000409 RID: 1033 RVA: 0x000804DC File Offset: 0x0007E6DC
		private void cmdPreview_Click(object sender, EventArgs e)
		{
			this.PrintReport(true);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x000804E7 File Offset: 0x0007E6E7
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.PrintReport(false);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x000804F4 File Offset: 0x0007E6F4
		private void PrintChitiet(bool view)
		{
			if (this.m_dataCT != null)
			{
				if (this.m_dataCT.Rows.Count > 0 && this.m_dataCT.Columns.Count > 0)
				{
					string text = "";
					string path = "";
					ReportDocument report = Utility.GetReport("BHYT_05A_CT", ref text, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview("BÁO CÁO BHYT 05A CHI TIẾT", report, true, true);
						Utility.UpdateLogotoDatatable(ref this.m_dataCT);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = "BHYT_05A_CT";
						report.SetDataSource(this.m_dataCT);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "TIEUDE", Utility.DoTrim(this.baocaO_TIEUDE1.TIEUDE));
						Utility.SetParameterValue(report, "DATETIME", "Từ ngày: " + this.dtpFromDate.Value.ToString("dd/MM/yyyy") + " đến ngày: " + this.dtpToDate.Value.ToString("dd/MM/yyyy"));
						Utility.SetParameterValue(report, "sTONGTIEN", this.ChuyenDoiSoThanhChu());
						Utility.SetParameterValue(report, "NGAYIN", Utility.FormatDateTimeWithThanhPho(this.dtpNgayIn.Value));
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
					}
				}
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000806CC File Offset: 0x0007E8CC
		private void PrintTonghop(bool view)
		{
			try
			{
				this.prgBar.Visible = true;
				if (this.m_dataTH != null)
				{
					if (this.m_dataTH.Rows.Count > 0 && this.m_dataTH.Columns.Count > 0)
					{
						string text = "";
						string path = "";
						ReportDocument report = Utility.GetReport("BHYT_05A_TH", ref text, ref path);
						if (report != null)
						{
							frmPrintPreview frmPrintPreview = new frmPrintPreview("BÁO CÁO BHYT 05A TỔNG HỢP", report, true, true);
							if (this.m_dataTH.Rows.Count > 0)
							{
								Utility.UpdateLogotoDatatable(ref this.m_dataTH);
								frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
								frmPrintPreview.mv_sReportCode = "BHYT_05A_TH";
								report.SetDataSource(this.m_dataTH);
								Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
								Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
								Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
								Utility.SetParameterValue(report, "TIEUDE", Utility.DoTrim(this.baocaO_TIEUDE1.TIEUDE));
								Utility.SetParameterValue(report, "DateTime", "Từ ngày: " + this.dtpFromDate.Value.ToShortDateString() + " đến ngày: " + this.dtpToDate.Value.ToShortDateString());
								Utility.SetParameterValue(report, "sTongTien", new MoneyByLetter().sMoneyToLetter(Utility.DecimaltoDbnull(this.m_dataTH.Compute("SUM(CONGTIEN)", "1=1"), 0).ToString()));
								Utility.SetParameterValue(report, "NgayIn", Utility.FormatDateTimeWithThanhPho(this.dtpNgayIn.Value));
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

		// Token: 0x0600040D RID: 1037 RVA: 0x00080948 File Offset: 0x0007EB48
		private void PrintReport(bool view)
		{
			this.tabGrid.SelectedTab = (this.optTonghop.Checked ? this.tabTH : this.tabCt);
			if (this.optTonghop.Checked)
			{
				this.PrintTonghop(view);
			}
			else
			{
				this.PrintChitiet(view);
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x000809A4 File Offset: 0x0007EBA4
		private string ChuyenDoiSoThanhChu()
		{
			decimal d = 0m;
			foreach (object obj in this.m_dataCT.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				d += Utility.DecimaltoDbnull(dataRow["BHCT"], 0);
			}
			return new MoneyByLetter().sMoneyToLetter(d.ToString());
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00080A48 File Offset: 0x0007EC48
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			if (this.optTonghop.Checked)
			{
				this.LoadTH();
			}
			else
			{
				this.LoadCT();
			}
			this.ModifyCommands();
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00080A80 File Offset: 0x0007EC80
		private void LoadTH()
		{
			try
			{
				this.m_dataTH = new BAOCAO_BHYT().BHYT_05A_TH(new DateTime?(this.dtpFromDate.Value), new DateTime?(this.dtpToDate.Value), "BHYT", this.cboNhom.SelectedValue.ToString(), new int?(Utility.Int32Dbnull(this.cboTuyen.SelectedValue, -1)), this.txtTPCode.Text, new int?(-1));
				THU_VIEN_CHUNG.CreateXML(this.m_dataTH, "BHYT05A_TH.xml");
				this.m_dataTH.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdListTH, this.m_dataTH, true, true, "1=1", "");
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00080B5C File Offset: 0x0007ED5C
		private void LoadCT()
		{
			try
			{
				this.m_dataCT = new BAOCAO_BHYT().BHYT_05A_CT(new DateTime?(this.dtpFromDate.Value.Date), new DateTime?(this.dtpToDate.Value.Date), "BHYT", new int?(-1), new int?(Utility.Int32Dbnull(this.cboTuyen.SelectedValue, -1)), Utility.sDbnull(this.txtKCBBDCode.Text, -1), Utility.sDbnull(this.txtTPCode.Text, -1));
				this.ProcessData();
				if (!this.m_dataCT.Columns.Contains("IsDungTuyen"))
				{
					this.m_dataCT.Columns.Add("IsDungTuyen", typeof(string));
				}
				THU_VIEN_CHUNG.CreateXML(this.m_dataCT, "BHYT05A_CT.xml");
				foreach (object obj in this.m_dataCT.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = dataRow["dung_tuyen"].ToString();
					if (text == null)
					{
						goto IL_162;
					}
					if (!(text == "0"))
					{
						if (!(text == "1"))
						{
							goto IL_162;
						}
						dataRow["IsDungTuyen"] = "Đúng tuyến";
					}
					else
					{
						dataRow["IsDungTuyen"] = "Trái tuyến";
					}
					continue;
					IL_162:
					dataRow["IsDungTuyen"] = "Khác";
				}
				this.m_dataCT.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdListCT, this.m_dataCT, true, true, "1=1", "");
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00080D7C File Offset: 0x0007EF7C
		private void ProcessData()
		{
			if (!this.m_dataCT.Columns.Contains("NamQT"))
			{
				this.m_dataCT.Columns.Add("NamQT", typeof(string), this.dtpToDate.Value.Year.ToString());
			}
			if (!this.m_dataCT.Columns.Contains("ThangQT"))
			{
				this.m_dataCT.Columns.Add("ThangQT", typeof(string), this.dtpToDate.Value.Month.ToString());
			}
			if (!this.m_dataCT.Columns.Contains("LoaiKCB"))
			{
				this.m_dataCT.Columns.Add("LoaiKCB", typeof(string));
			}
			if (!this.m_dataCT.Columns.Contains("NoiTT"))
			{
				this.m_dataCT.Columns.Add("NoiTT", typeof(string));
			}
			if (!this.m_dataCT.Columns.Contains("DoiTuong"))
			{
				this.m_dataCT.Columns.Add("DoiTuong", typeof(string));
			}
			string gv_strNoicapBHYT = globalVariables.gv_strNoicapBHYT;
			string gv_strNoiDKKCBBD = globalVariables.gv_strNoiDKKCBBD;
			foreach (object obj in this.m_dataCT.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (Utility.DoTrim(dataRow[KcbLuotkham.Columns.MatheBhyt].ToString()) != "")
				{
					if (dataRow[KcbLuotkham.Columns.NoiDongtrusoKcbbd].ToString() == gv_strNoicapBHYT)
					{
						if (dataRow[KcbLuotkham.Columns.MaKcbbd].ToString() == gv_strNoiDKKCBBD)
						{
							dataRow["DoiTuong"] = "A. BỆNH NHÂN ĐĂNG KÝ KCB BAN ĐẦU TẠI CƠ SỞ KCB";
						}
						else
						{
							dataRow["DoiTuong"] = "B. BỆNH NHÂN NỘI TỈNH KHÔNG KCB BAN ĐẦU TẠI CƠ SỞ KCB";
						}
					}
					else
					{
						dataRow["DoiTuong"] = "C. BỆNH NHÂN NGOẠI TỈNH ĐIỀU TRỊ TẠI CƠ SỞ KCB";
					}
				}
				else
				{
					dataRow["DoiTuong"] = "D. BỆNH NHÂN KHÁC";
				}
				if (string.IsNullOrEmpty(Utility.DoTrim(dataRow["ten_nhom_bhyt"].ToString())))
				{
					dataRow["ten_nhom_bhyt"] = "Dịch vụ";
				}
				dataRow["NoiTT"] = "CSKCB";
				dataRow["LoaiKCB"] = "Ngoại";
				UIAction.SetValue4Prg(this.prgBar, 1);
			}
			this.m_dataCT.AcceptChanges();
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00081080 File Offset: 0x0007F280
		private void ModifyCommands()
		{
			this.cmdPrint.Enabled = (this.optTonghop.Checked ? (this.m_dataTH != null && this.m_dataTH.Rows.Count > 0) : (this.m_dataCT != null && this.m_dataCT.Rows.Count > 0));
			this.cmdPreview.Enabled = this.cmdPrint.Enabled;
			this.cmdExcel.Enabled = this.cmdPrint.Enabled;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00081118 File Offset: 0x0007F318
		private void dtpFromDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpToDate.Value = this.dtpFromDate.Value;
			}
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00081164 File Offset: 0x0007F364
		private void dtpToDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpFromDate.Value = this.dtpToDate.Value;
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000811AD File Offset: 0x0007F3AD
		private void tabGrid_SelectedTabChanged(object sender, TabEventArgs e)
		{
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x000811B0 File Offset: 0x0007F3B0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x000811E8 File Offset: 0x0007F3E8
		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(BHYT_05A));
			UIComboBoxItem uicomboBoxItem = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem2 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem3 = new UIComboBoxItem();
			GridEXLayout gridEXLayout = new GridEXLayout();
			GridEXLayout gridEXLayout2 = new GridEXLayout();
			this.pnlHeader = new Panel();
			this.baocaO_TIEUDE1 = new BAOCAO_TIEUDE();
			this.pnlSearch = new Panel();
			this.label6 = new Label();
			this.txtKCBBD = new AutoCompleteTextbox();
			this.txtKCBBDCode = new TextBox();
			this.txtTinhthanh = new AutoCompleteTextbox();
			this.txtTPCode = new TextBox();
			this.label9 = new Label();
			this.label8 = new Label();
			this.cboTuyen = new UIComboBox();
			this.cboNhom = new ComboBox();
			this.label4 = new Label();
			this.groupBox1 = new GroupBox();
			this.optChitiet = new RadioButton();
			this.optTonghop = new RadioButton();
			this.cmdSearch = new UIButton();
			this.label3 = new Label();
			this.dtpToDate = new CalendarCombo();
			this.lbFromDate = new Label();
			this.dtpFromDate = new CalendarCombo();
			this.label5 = new Label();
			this.dtpNgayIn = new CalendarCombo();
			this.pnlfunctions = new Panel();
			this.prgBar = new ProgressBar();
			this.cmdExcel = new UIButton();
			this.cmdPrint = new UIButton();
			this.cmdPreview = new UIButton();
			this.pnlMain = new Panel();
			this.tabGrid = new UITab();
			this.tabTH = new UITabPage();
			this.grdListTH = new GridEX();
			this.tabCt = new UITabPage();
			this.grdListCT = new GridEX();
			this.saveFileDialog1 = new SaveFileDialog();
			this.gridEXExporter1 = new GridEXExporter(this.components);
			this.pnlHeader.SuspendLayout();
			this.pnlSearch.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.pnlfunctions.SuspendLayout();
			this.pnlMain.SuspendLayout();
			((ISupportInitialize)this.tabGrid).BeginInit();
			this.tabGrid.SuspendLayout();
			this.tabTH.SuspendLayout();
			((ISupportInitialize)this.grdListTH).BeginInit();
			this.tabCt.SuspendLayout();
			((ISupportInitialize)this.grdListCT).BeginInit();
			base.SuspendLayout();
			this.pnlHeader.Controls.Add(this.baocaO_TIEUDE1);
			this.pnlHeader.Dock = DockStyle.Top;
			this.pnlHeader.Location = new Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new Size(992, 31);
			this.pnlHeader.TabIndex = 5;
			this.baocaO_TIEUDE1.Dock = DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "BHYT05ATH";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "";
			this.baocaO_TIEUDE1.PicImg = (Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new Size(992, 31);
			this.baocaO_TIEUDE1.TabIndex = 2;
			this.baocaO_TIEUDE1.TIEUDE = "DANH SÁCH CHI PHÍ KHÁM CHỮA BỆNH ĐA TUYẾN NỘI TỈNH";
			this.baocaO_TIEUDE1.TitleFont = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.pnlSearch.Controls.Add(this.label6);
			this.pnlSearch.Controls.Add(this.txtKCBBD);
			this.pnlSearch.Controls.Add(this.txtTinhthanh);
			this.pnlSearch.Controls.Add(this.label9);
			this.pnlSearch.Controls.Add(this.label8);
			this.pnlSearch.Controls.Add(this.cboTuyen);
			this.pnlSearch.Controls.Add(this.cboNhom);
			this.pnlSearch.Controls.Add(this.label4);
			this.pnlSearch.Controls.Add(this.groupBox1);
			this.pnlSearch.Controls.Add(this.cmdSearch);
			this.pnlSearch.Controls.Add(this.label3);
			this.pnlSearch.Controls.Add(this.dtpToDate);
			this.pnlSearch.Controls.Add(this.lbFromDate);
			this.pnlSearch.Controls.Add(this.dtpFromDate);
			this.pnlSearch.Dock = DockStyle.Top;
			this.pnlSearch.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlSearch.Location = new Point(0, 31);
			this.pnlSearch.Name = "pnlSearch";
			this.pnlSearch.Size = new Size(992, 87);
			this.pnlSearch.TabIndex = 9;
			this.label6.AutoSize = true;
			this.label6.Location = new Point(397, 49);
			this.label6.Name = "label6";
			this.label6.Size = new Size(72, 15);
			this.label6.TabIndex = 61;
			this.label6.Text = "Nơi KCBBĐ";
			this.txtKCBBD._backcolor = Color.FromArgb(192, 255, 255);
			this.txtKCBBD._Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtKCBBD.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtKCBBD.AutoCompleteList");
			this.txtKCBBD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKCBBD.CaseSensitive = false;
			this.txtKCBBD.CompareNoID = true;
			this.txtKCBBD.DefaultCode = "-1";
			this.txtKCBBD.DefaultID = "-1";
			this.txtKCBBD.Drug_ID = null;
			this.txtKCBBD.ExtraWidth = 200;
			this.txtKCBBD.FillValueAfterSelect = false;
			this.txtKCBBD.Location = new Point(475, 46);
			this.txtKCBBD.MaxHeight = 289;
			this.txtKCBBD.MinTypedCharacters = 2;
			this.txtKCBBD.MyCode = "-1";
			this.txtKCBBD.MyID = "-1";
			this.txtKCBBD.Name = "txtKCBBD";
			this.txtKCBBD.RaiseEvent = false;
			this.txtKCBBD.RaiseEventEnter = false;
			this.txtKCBBD.RaiseEventEnterWhenEmpty = false;
			this.txtKCBBD.SelectedIndex = -1;
			this.txtKCBBD.Size = new Size(368, 21);
			this.txtKCBBD.splitChar = '@';
			this.txtKCBBD.splitCharIDAndCode = '#';
			this.txtKCBBD.TabIndex = 5;
			this.txtKCBBD.TabStop = false;
			this.txtKCBBD.TakeCode = false;
			this.txtKCBBD.txtMyCode = this.txtKCBBDCode;
			this.txtKCBBD.txtMyCode_Edit = null;
			this.txtKCBBD.txtMyID = null;
			this.txtKCBBD.txtMyID_Edit = null;
			this.txtKCBBD.txtMyName = null;
			this.txtKCBBD.txtMyName_Edit = null;
			this.txtKCBBD.txtNext = null;
			this.txtKCBBDCode.Location = new Point(260, 13);
			this.txtKCBBDCode.Name = "txtKCBBDCode";
			this.txtKCBBDCode.Size = new Size(49, 21);
			this.txtKCBBDCode.TabIndex = 63;
			this.txtKCBBDCode.Text = "-1";
			this.txtTinhthanh._backcolor = Color.FromArgb(192, 255, 255);
			this.txtTinhthanh._Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtTinhthanh.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtTinhthanh.AutoCompleteList");
			this.txtTinhthanh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTinhthanh.CaseSensitive = false;
			this.txtTinhthanh.CompareNoID = true;
			this.txtTinhthanh.DefaultCode = "-1";
			this.txtTinhthanh.DefaultID = "-1";
			this.txtTinhthanh.Drug_ID = null;
			this.txtTinhthanh.ExtraWidth = 200;
			this.txtTinhthanh.FillValueAfterSelect = false;
			this.txtTinhthanh.Location = new Point(475, 18);
			this.txtTinhthanh.MaxHeight = 289;
			this.txtTinhthanh.MinTypedCharacters = 2;
			this.txtTinhthanh.MyCode = "-1";
			this.txtTinhthanh.MyID = "-1";
			this.txtTinhthanh.Name = "txtTinhthanh";
			this.txtTinhthanh.RaiseEvent = true;
			this.txtTinhthanh.RaiseEventEnter = false;
			this.txtTinhthanh.RaiseEventEnterWhenEmpty = false;
			this.txtTinhthanh.SelectedIndex = -1;
			this.txtTinhthanh.Size = new Size(185, 21);
			this.txtTinhthanh.splitChar = '@';
			this.txtTinhthanh.splitCharIDAndCode = '#';
			this.txtTinhthanh.TabIndex = 4;
			this.txtTinhthanh.TabStop = false;
			this.txtTinhthanh.TakeCode = false;
			this.txtTinhthanh.txtMyCode = this.txtTPCode;
			this.txtTinhthanh.txtMyCode_Edit = null;
			this.txtTinhthanh.txtMyID = null;
			this.txtTinhthanh.txtMyID_Edit = null;
			this.txtTinhthanh.txtMyName = null;
			this.txtTinhthanh.txtMyName_Edit = null;
			this.txtTinhthanh.txtNext = null;
			this.txtTPCode.Location = new Point(205, 13);
			this.txtTPCode.Name = "txtTPCode";
			this.txtTPCode.Size = new Size(49, 21);
			this.txtTPCode.TabIndex = 62;
			this.txtTPCode.Text = "-1";
			this.label9.AutoSize = true;
			this.label9.Location = new Point(429, 19);
			this.label9.Name = "label9";
			this.label9.Size = new Size(31, 15);
			this.label9.TabIndex = 58;
			this.label9.Text = "Tỉnh";
			this.label8.AutoSize = true;
			this.label8.Location = new Point(220, 54);
			this.label8.Name = "label8";
			this.label8.Size = new Size(40, 15);
			this.label8.TabIndex = 57;
			this.label8.Text = "Tuyến";
			this.cboTuyen.ComboStyle = Janus.Windows.EditControls.ComboStyle.DropDownList;
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Trái tuyến";
			uicomboBoxItem.Value = 0;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Đúng tuyến";
			uicomboBoxItem2.Value = 1;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Tất cả";
			uicomboBoxItem3.Value = -1;
			this.cboTuyen.Items.AddRange(new UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboTuyen.Location = new Point(266, 49);
			this.cboTuyen.Name = "cboTuyen";
			this.cboTuyen.Size = new Size(125, 21);
			this.cboTuyen.TabIndex = 3;
			this.cboNhom.FormattingEnabled = true;
			this.cboNhom.Location = new Point(87, 49);
			this.cboNhom.Name = "cboNhom";
			this.cboNhom.Size = new Size(133, 23);
			this.cboNhom.TabIndex = 2;
			this.label4.AutoSize = true;
			this.label4.ForeColor = Color.RoyalBlue;
			this.label4.Location = new Point(40, 52);
			this.label4.Name = "label4";
			this.label4.Size = new Size(41, 15);
			this.label4.TabIndex = 53;
			this.label4.Text = "Nhóm";
			this.groupBox1.Controls.Add(this.txtKCBBDCode);
			this.groupBox1.Controls.Add(this.optChitiet);
			this.groupBox1.Controls.Add(this.txtTPCode);
			this.groupBox1.Controls.Add(this.optTonghop);
			this.groupBox1.Location = new Point(666, 5);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new Size(177, 38);
			this.groupBox1.TabIndex = 10;
			this.groupBox1.TabStop = false;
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
			this.cmdSearch.Image = (Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new Size(0, 0);
			this.cmdSearch.Location = new Point(849, 8);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new Size(140, 65);
			this.cmdSearch.TabIndex = 6;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.label3.Location = new Point(226, 17);
			this.label3.Name = "label3";
			this.label3.Size = new Size(34, 23);
			this.label3.TabIndex = 45;
			this.label3.Text = "đến";
			this.label3.TextAlign = ContentAlignment.MiddleRight;
			this.dtpToDate.CustomFormat = "dd/MM/yyyy";
			this.dtpToDate.DateFormat = DateFormat.Custom;
			this.dtpToDate.DropDownCalendar.Name = "";
			this.dtpToDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpToDate.Location = new Point(266, 17);
			this.dtpToDate.Name = "dtpToDate";
			this.dtpToDate.ShowUpDown = true;
			this.dtpToDate.Size = new Size(124, 21);
			this.dtpToDate.TabIndex = 1;
			this.dtpToDate.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.lbFromDate.Location = new Point(9, 17);
			this.lbFromDate.Name = "lbFromDate";
			this.lbFromDate.Size = new Size(72, 23);
			this.lbFromDate.TabIndex = 44;
			this.lbFromDate.Text = "Từ ngày";
			this.lbFromDate.TextAlign = ContentAlignment.MiddleRight;
			this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtpFromDate.DateFormat = DateFormat.Custom;
			this.dtpFromDate.DropDownCalendar.FirstDayOfWeek = CalendarDayOfWeek.Sunday;
			this.dtpFromDate.DropDownCalendar.Name = "";
			this.dtpFromDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpFromDate.Location = new Point(87, 17);
			this.dtpFromDate.Name = "dtpFromDate";
			this.dtpFromDate.ShowUpDown = true;
			this.dtpFromDate.Size = new Size(133, 21);
			this.dtpFromDate.TabIndex = 0;
			this.dtpFromDate.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.label5.ForeColor = Color.Black;
			this.label5.Location = new Point(6, 23);
			this.label5.Name = "label5";
			this.label5.Size = new Size(101, 23);
			this.label5.TabIndex = 50;
			this.label5.Text = "Ngày in:";
			this.label5.TextAlign = ContentAlignment.MiddleRight;
			this.dtpNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayIn.DateFormat = DateFormat.Custom;
			this.dtpNgayIn.DropDownCalendar.Name = "";
			this.dtpNgayIn.ForeColor = Color.Black;
			this.dtpNgayIn.Location = new Point(113, 22);
			this.dtpNgayIn.Name = "dtpNgayIn";
			this.dtpNgayIn.ShowUpDown = true;
			this.dtpNgayIn.Size = new Size(126, 21);
			this.dtpNgayIn.TabIndex = 49;
			this.dtpNgayIn.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.pnlfunctions.Controls.Add(this.prgBar);
			this.pnlfunctions.Controls.Add(this.cmdExcel);
			this.pnlfunctions.Controls.Add(this.cmdPrint);
			this.pnlfunctions.Controls.Add(this.cmdPreview);
			this.pnlfunctions.Controls.Add(this.dtpNgayIn);
			this.pnlfunctions.Controls.Add(this.label5);
			this.pnlfunctions.Dock = DockStyle.Bottom;
			this.pnlfunctions.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlfunctions.Location = new Point(0, 490);
			this.pnlfunctions.Name = "pnlfunctions";
			this.pnlfunctions.Size = new Size(992, 55);
			this.pnlfunctions.TabIndex = 10;
			this.prgBar.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.prgBar.Location = new Point(9, 40);
			this.prgBar.Name = "prgBar";
			this.prgBar.Size = new Size(434, 10);
			this.prgBar.TabIndex = 18;
			this.prgBar.Visible = false;
			this.cmdExcel.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdExcel.Enabled = false;
			this.cmdExcel.Image = (Image)componentResourceManager.GetObject("cmdExcel.Image");
			this.cmdExcel.ImageSize = new Size(24, 24);
			this.cmdExcel.Location = new Point(837, 7);
			this.cmdExcel.Name = "cmdExcel";
			this.cmdExcel.Size = new Size(140, 39);
			this.cmdExcel.TabIndex = 17;
			this.cmdExcel.Text = "Excel";
			this.cmdPrint.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPrint.Enabled = false;
			this.cmdPrint.Image = (Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new Size(24, 24);
			this.cmdPrint.Location = new Point(532, 7);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new Size(140, 39);
			this.cmdPrint.TabIndex = 13;
			this.cmdPrint.Text = "In";
			this.cmdPreview.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPreview.Enabled = false;
			this.cmdPreview.Image = (Image)componentResourceManager.GetObject("cmdPreview.Image");
			this.cmdPreview.ImageSize = new Size(24, 24);
			this.cmdPreview.Location = new Point(679, 7);
			this.cmdPreview.Name = "cmdPreview";
			this.cmdPreview.Size = new Size(152, 39);
			this.cmdPreview.TabIndex = 12;
			this.cmdPreview.Text = "Xem trước khi in";
			this.pnlMain.Controls.Add(this.tabGrid);
			this.pnlMain.Dock = DockStyle.Fill;
			this.pnlMain.Location = new Point(0, 118);
			this.pnlMain.Name = "pnlMain";
			this.pnlMain.Size = new Size(992, 372);
			this.pnlMain.TabIndex = 276;
			this.tabGrid.Dock = DockStyle.Fill;
			this.tabGrid.Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.tabGrid.Location = new Point(0, 0);
			this.tabGrid.Name = "tabGrid";
			this.tabGrid.Size = new Size(992, 372);
			this.tabGrid.TabIndex = 276;
			this.tabGrid.TabPages.AddRange(new UITabPage[]
			{
				this.tabTH,
				this.tabCt
			});
			this.tabGrid.VisualStyle = TabVisualStyle.Normal;
			this.tabGrid.SelectedTabChanged += this.tabGrid_SelectedTabChanged;
			this.tabTH.Controls.Add(this.grdListTH);
			this.tabTH.Location = new Point(1, 23);
			this.tabTH.Name = "tabTH";
			this.tabTH.Size = new Size(988, 346);
			this.tabTH.TabStop = true;
			this.tabTH.Text = "Báo cáo 05A tổng hợp";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdListTH_DesignTimeLayout.LayoutString");
			this.grdListTH.DesignTimeLayout = gridEXLayout;
			this.grdListTH.Dock = DockStyle.Fill;
			this.grdListTH.Font = new Font("Arial", 9f);
			this.grdListTH.GroupByBoxVisible = false;
			this.grdListTH.Location = new Point(0, 0);
			this.grdListTH.Name = "grdListTH";
			this.grdListTH.Size = new Size(988, 346);
			this.grdListTH.TabIndex = 274;
			this.grdListTH.TotalRow = InheritableBoolean.True;
			this.grdListTH.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdListTH.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabCt.Controls.Add(this.grdListCT);
			this.tabCt.Location = new Point(1, 23);
			this.tabCt.Name = "tabCt";
			this.tabCt.Size = new Size(988, 346);
			this.tabCt.TabStop = true;
			this.tabCt.Text = "Báo cáo 05A chi tiết";
			this.grdListCT.DefaultFilterRowComparison = FilterConditionOperator.Contains;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdListCT_DesignTimeLayout.LayoutString");
			this.grdListCT.DesignTimeLayout = gridEXLayout2;
			this.grdListCT.Dock = DockStyle.Fill;
			this.grdListCT.DynamicFiltering = true;
			this.grdListCT.FilterMode = FilterMode.Automatic;
			this.grdListCT.FilterRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdListCT.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grdListCT.FocusCellDisplayMode = FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdListCT.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.grdListCT.GroupByBoxVisible = false;
			this.grdListCT.GroupRowFormatStyle.BackColorGradient = Color.FromArgb(255, 224, 192);
			this.grdListCT.GroupRowFormatStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
			this.grdListCT.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grdListCT.GroupRowFormatStyle.ForeColor = Color.FromArgb(0, 0, 64);
			this.grdListCT.GroupTotalRowFormatStyle.BackColor = Color.FromArgb(192, 255, 192);
			this.grdListCT.GroupTotalRowFormatStyle.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
			this.grdListCT.GroupTotals = GroupTotals.Always;
			this.grdListCT.HideSelection = HideSelection.Highlight;
			this.grdListCT.Location = new Point(0, 0);
			this.grdListCT.Name = "grdListCT";
			this.grdListCT.RecordNavigator = true;
			this.grdListCT.Size = new Size(988, 346);
			this.grdListCT.TabIndex = 276;
			this.grdListCT.TotalRow = InheritableBoolean.True;
			this.grdListCT.TotalRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdListCT.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdListCT.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.pnlMain);
			base.Controls.Add(this.pnlfunctions);
			base.Controls.Add(this.pnlSearch);
			base.Controls.Add(this.pnlHeader);
			this.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = "BHYT_05A";
			base.Size = new Size(992, 545);
			this.pnlHeader.ResumeLayout(false);
			this.pnlSearch.ResumeLayout(false);
			this.pnlSearch.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.pnlfunctions.ResumeLayout(false);
			this.pnlfunctions.PerformLayout();
			this.pnlMain.ResumeLayout(false);
			((ISupportInitialize)this.tabGrid).EndInit();
			this.tabGrid.ResumeLayout(false);
			this.tabTH.ResumeLayout(false);
			((ISupportInitialize)this.grdListTH).EndInit();
			this.tabCt.ResumeLayout(false);
			((ISupportInitialize)this.grdListCT).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000716 RID: 1814
		private DataTable m_dataTH;

		// Token: 0x04000717 RID: 1815
		private DataTable m_dataCT;

		// Token: 0x04000718 RID: 1816
		private Logger log;

		// Token: 0x04000719 RID: 1817
		private IContainer components = null;

		// Token: 0x0400071A RID: 1818
		private Panel pnlHeader;

		// Token: 0x0400071B RID: 1819
		private Panel pnlSearch;

		// Token: 0x0400071C RID: 1820
		private Label label4;

		// Token: 0x0400071D RID: 1821
		private Label label5;

		// Token: 0x0400071E RID: 1822
		private CalendarCombo dtpNgayIn;

		// Token: 0x0400071F RID: 1823
		private GroupBox groupBox1;

		// Token: 0x04000720 RID: 1824
		private RadioButton optChitiet;

		// Token: 0x04000721 RID: 1825
		private RadioButton optTonghop;

		// Token: 0x04000722 RID: 1826
		private UIButton cmdSearch;

		// Token: 0x04000723 RID: 1827
		private Label label3;

		// Token: 0x04000724 RID: 1828
		private Label lbFromDate;

		// Token: 0x04000725 RID: 1829
		private Panel pnlfunctions;

		// Token: 0x04000726 RID: 1830
		private ProgressBar prgBar;

		// Token: 0x04000727 RID: 1831
		private UIButton cmdExcel;

		// Token: 0x04000728 RID: 1832
		private UIButton cmdPrint;

		// Token: 0x04000729 RID: 1833
		private UIButton cmdPreview;

		// Token: 0x0400072A RID: 1834
		private Label label9;

		// Token: 0x0400072B RID: 1835
		private Label label8;

		// Token: 0x0400072C RID: 1836
		private Panel pnlMain;

		// Token: 0x0400072D RID: 1837
		private SaveFileDialog saveFileDialog1;

		// Token: 0x0400072E RID: 1838
		private GridEXExporter gridEXExporter1;

		// Token: 0x0400072F RID: 1839
		private UITab tabGrid;

		// Token: 0x04000730 RID: 1840
		private UITabPage tabTH;

		// Token: 0x04000731 RID: 1841
		private GridEX grdListTH;

		// Token: 0x04000732 RID: 1842
		private UITabPage tabCt;

		// Token: 0x04000733 RID: 1843
		private GridEX grdListCT;

		// Token: 0x04000734 RID: 1844
		private Label label6;

		// Token: 0x04000735 RID: 1845
		private TextBox txtKCBBDCode;

		// Token: 0x04000736 RID: 1846
		private TextBox txtTPCode;

		// Token: 0x04000737 RID: 1847
		public ComboBox cboNhom;

		// Token: 0x04000738 RID: 1848
		public CalendarCombo dtpToDate;

		// Token: 0x04000739 RID: 1849
		public CalendarCombo dtpFromDate;

		// Token: 0x0400073A RID: 1850
		public UIComboBox cboTuyen;

		// Token: 0x0400073B RID: 1851
		public AutoCompleteTextbox txtKCBBD;

		// Token: 0x0400073C RID: 1852
		public AutoCompleteTextbox txtTinhthanh;

		// Token: 0x0400073D RID: 1853
		private BAOCAO_TIEUDE baocaO_TIEUDE1;
	}
}
