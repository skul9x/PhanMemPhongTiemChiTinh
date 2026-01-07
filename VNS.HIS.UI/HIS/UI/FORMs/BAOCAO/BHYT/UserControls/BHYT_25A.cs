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

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls
{
	// Token: 0x02000048 RID: 72
	public class BHYT_25A : UserControl
	{
		// Token: 0x0600047C RID: 1148 RVA: 0x00090661 File Offset: 0x0008E861
		public BHYT_25A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00090688 File Offset: 0x0008E888
		private void InitEvents()
		{
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdPreview.Click += this.cmdPreview_Click;
			this.cmdExcel.Click += this.cmdExcel_Click;
			this.dtpFromDate.ValueChanged += this.dtpFromDate_ValueChanged;
			this.dtpToDate.ValueChanged += this.dtpToDate_ValueChanged;
			base.KeyDown += this.BHYT_25A_KeyDown;
			base.Load += this.BHYT_25A_Load;
			this.optChitiet.CheckedChanged += this.optChitiet_CheckedChanged;
			this.optTonghop.CheckedChanged += this.optTonghop_CheckedChanged;
			this.txtTinhthanh._OnSelectionChanged += this.txtTinhthanh__OnSelectionChanged;
			this.optMau1.CheckedChanged += this.optMau1_CheckedChanged;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x000907AC File Offset: 0x0008E9AC
		private void optMau1_CheckedChanged(object sender, EventArgs e)
		{
			if (this.optMau2.Checked)
			{
				this.baocaO_TIEUDE1.Init("BHYT_25A_CT_MAU2");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("BHYT_25A_CT_MAU1");
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x000907F0 File Offset: 0x0008E9F0
		private void txtTinhthanh__OnSelectionChanged()
		{
			this.AutocompleteKCBBD();
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x000907FA File Offset: 0x0008E9FA
		private void BHYT_25A_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00090800 File Offset: 0x0008EA00
		private void optTonghop_CheckedChanged(object sender, EventArgs e)
		{
			this.tabGrid.SelectedTab = this.tabTH;
			this.grbMau.Visible = this.optChitiet.Checked;
			this.ModifyCommands();
			this.baocaO_TIEUDE1.Init("BHYT_25A_TH");
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00090850 File Offset: 0x0008EA50
		private void optChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.tabGrid.SelectedTab = this.tabCt;
			this.grbMau.Visible = this.optChitiet.Checked;
			this.ModifyCommands();
			if (this.optMau2.Checked)
			{
				this.baocaO_TIEUDE1.Init("BHYT_25A_CT_MAU2");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("BHYT_25A_CT_MAU1");
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x000908C4 File Offset: 0x0008EAC4
		public void Init()
		{
			this.log = LogManager.GetCurrentClassLogger();
			this.AutocompleteDmuc();
			this.dtpNgayIn.Value = globalVariables.SysDate;
			this.dtpFromDate.Value = globalVariables.SysDate;
			this.dtpToDate.Value = globalVariables.SysDate;
			this.txtNhomBHYT.Init();
			if (this.cboTuyen.Items.Count > 0)
			{
				this.cboTuyen.SelectedIndex = 0;
			}
			if (this.cboKieuBaoCao.Items.Count > 0)
			{
				this.cboKieuBaoCao.SelectedIndex = 0;
			}
			this.baocaO_TIEUDE1.Init("BHYT_25A_TH");
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00090A18 File Offset: 0x0008EC18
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

		// Token: 0x06000485 RID: 1157 RVA: 0x00090DCC File Offset: 0x0008EFCC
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

		// Token: 0x06000486 RID: 1158 RVA: 0x000910E0 File Offset: 0x0008F2E0
		private void BHYT_25A_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0009110C File Offset: 0x0008F30C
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
				this.saveFileDialog1.FileName = "BaoCaoBHYT-79a.xls";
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

		// Token: 0x06000488 RID: 1160 RVA: 0x00091208 File Offset: 0x0008F408
		private void cmdPreview_Click(object sender, EventArgs e)
		{
			this.PrintReport(true);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00091213 File Offset: 0x0008F413
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.PrintReport(false);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00091220 File Offset: 0x0008F420
		private void PrintChitiet(bool view)
		{
			if (this.m_dataCT != null)
			{
				if (this.m_dataCT.Rows.Count > 0 && this.m_dataCT.Columns.Count > 0)
				{
					if (this.optMau2.Checked)
					{
						this.INMAU2(view);
					}
					else
					{
						this.INMAU1(view);
					}
				}
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00091294 File Offset: 0x0008F494
		private void INMAU1(bool view)
		{
			if (this.m_dataCT != null)
			{
				if (this.m_dataCT.Rows.Count > 0 && this.m_dataCT.Columns.Count > 0)
				{
					string text = "";
					string path = "";
					ReportDocument report = Utility.GetReport("BHYT_25A_CT_MAU1", ref text, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview("BÁO CÁO DANH SÁCH ĐỀ NGHỊ THANH TOÁN CHI PHÍ KCB NGOẠI TRÚ", report, false, true);
						Utility.UpdateLogotoDatatable(ref this.m_dataCT);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = "BHYT_25A_CT_MAU1";
						report.SetDataSource(this.m_dataCT);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Telephone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "TITLE", Utility.DoTrim(this.baocaO_TIEUDE1.TIEUDE));
						Utility.SetParameterValue(report, "sCondition", "Từ ngày: " + this.dtpFromDate.Value.ToString("dd/MM/yyyy") + " đến ngày " + this.dtpToDate.Value.ToString("dd/MM/yyyy"));
						Utility.SetParameterValue(report, "TongTien", this.ChuyenDoiSoThanhChu());
						Utility.SetParameterValue(report, "NTN", Utility.FormatDateTimeWithThanhPho(this.dtpNgayIn.Value));
						frmPrintPreview.crptViewer.ReportSource = report;
						if (view)
						{
							frmPrintPreview.ShowDialog();
						}
						else
						{
							report.PrintOptions.PaperSize = PaperSize.PaperLetter;
							report.PrintOptions.PaperOrientation = PaperOrientation.Landscape;
							report.PrintToPrinter(1, false, 1, 1);
						}
					}
				}
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0009147C File Offset: 0x0008F67C
		private void INMAU2(bool view)
		{
			if (this.m_dataCT != null)
			{
				if (this.m_dataCT.Rows.Count > 0 && this.m_dataCT.Columns.Count > 0)
				{
					string text = "";
					string path = "";
					ReportDocument report = Utility.GetReport("BHYT_25A_CT_MAU2", ref text, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview("BÁO CÁO DANH SÁCH ĐỀ NGHỊ THANH TOÁN CHI PHÍ KCB NGOẠI TRÚ", report, false, true);
						Utility.UpdateLogotoDatatable(ref this.m_dataCT);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = "BHYT_25A_CT_MAU2";
						report.SetDataSource(this.m_dataCT);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Telephone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "TITLE", Utility.DoTrim(this.baocaO_TIEUDE1.TIEUDE));
						Utility.SetParameterValue(report, "sCondition", "Từ ngày: " + this.dtpFromDate.Value.ToString("dd/MM/yyyy") + " đến ngày " + this.dtpToDate.Value.ToString("dd/MM/yyyy"));
						Utility.SetParameterValue(report, "TongTien", this.ChuyenDoiSoThanhChu());
						Utility.SetParameterValue(report, "NTN", Utility.FormatDateTimeWithThanhPho(this.dtpNgayIn.Value));
						frmPrintPreview.crptViewer.ReportSource = report;
						if (view)
						{
							frmPrintPreview.ShowDialog();
						}
						else
						{
							report.PrintOptions.PaperSize = PaperSize.PaperLetter;
							report.PrintOptions.PaperOrientation = PaperOrientation.Landscape;
							report.PrintToPrinter(1, false, 1, 1);
						}
					}
				}
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00091664 File Offset: 0x0008F864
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
						ReportDocument report = Utility.GetReport("BHYT_25A_TH", ref text, ref path);
						if (report != null)
						{
							frmPrintPreview frmPrintPreview = new frmPrintPreview("BÁO CÁO 25a TỔNG HỢP", report, true, true);
							frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
							frmPrintPreview.mv_sReportCode = "BHYT_25A_TH";
							Utility.UpdateLogotoDatatable(ref this.m_dataTH);
							report.SetDataSource(this.m_dataTH);
							Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
							Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
							Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
							Utility.SetParameterValue(report, "TIEUDE", Utility.DoTrim(this.baocaO_TIEUDE1.TIEUDE));
							Utility.SetParameterValue(report, "DataTime", "Từ ngày: " + this.dtpFromDate.Value.ToShortDateString() + " đến ngày: " + this.dtpToDate.Value.ToShortDateString());
							Utility.SetParameterValue(report, "sTongTien", new MoneyByLetter().sMoneyToLetter(Utility.DecimaltoDbnull(this.m_dataTH.Compute("SUM(BHCT)", "1=1"), 0).ToString()));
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

		// Token: 0x0600048E RID: 1166 RVA: 0x000918B4 File Offset: 0x0008FAB4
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

		// Token: 0x0600048F RID: 1167 RVA: 0x00091910 File Offset: 0x0008FB10
		private string ChuyenDoiSoThanhChu()
		{
			decimal d = 0m;
			foreach (object obj in this.m_dataCT.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (this.radBHCT.Checked)
				{
					d += Utility.DecimaltoDbnull(dataRow["BHCT"], 0);
				}
				else
				{
					d += Utility.DecimaltoDbnull(dataRow["TONGCONG"], 0);
				}
			}
			return new MoneyByLetter().sMoneyToLetter(d.ToString());
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x000919EC File Offset: 0x0008FBEC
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

		// Token: 0x06000491 RID: 1169 RVA: 0x00091A24 File Offset: 0x0008FC24
		private void LoadTH()
		{
			try
			{
				this.m_dataTH = new BAOCAO_BHYT().BHYT_25A_TH(new DateTime?(this.dtpFromDate.Value.Date), new DateTime?(this.dtpToDate.Value.Date), "BHYT", new int?(Utility.Int32Dbnull(this.cboTuyen.SelectedValue, -1)));
				if (!this.m_dataTH.Columns.Contains("HOvaTEN"))
				{
					this.m_dataTH.Columns.Add("HOvaTEN", typeof(string));
				}
				if (!this.m_dataTH.Columns.Contains("sTuyen"))
				{
					this.m_dataTH.Columns.Add("sTuyen", typeof(string));
				}
				THU_VIEN_CHUNG.CreateXML(this.m_dataTH, "BHYT25A_TH.xml");
				foreach (object obj in this.m_dataTH.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = dataRow["DOITUONG"].ToString();
					if (text == null)
					{
						goto IL_261;
					}
					if (!(text == "A"))
					{
						if (!(text == "B"))
						{
							if (!(text == "C"))
							{
								goto IL_261;
							}
							dataRow["HOvaTEN"] = globalVariables.GvStrTendoituongNgoaitinh;
							if (dataRow["dung_tuyen"].ToString() == "1")
							{
								dataRow["sTuyen"] = "Đúng tuyến";
							}
							else
							{
								dataRow["sTuyen"] = "Trái tuyến";
							}
						}
						else
						{
							dataRow["HOvaTEN"] = globalVariables.GvStrTendoituongNoitinhKhongKcbbd;
							if (dataRow["dung_tuyen"].ToString() == "1")
							{
								dataRow["sTuyen"] = "Đúng tuyến";
							}
							else
							{
								dataRow["sTuyen"] = "Trái tuyến";
							}
						}
					}
					else
					{
						dataRow["HOvaTEN"] = globalVariables.GvStrTendoituongNoiTinhKcbbd;
						if (dataRow["dung_tuyen"].ToString() == "1")
						{
							dataRow["sTuyen"] = "Đúng tuyến";
						}
						else
						{
							dataRow["sTuyen"] = "Trái tuyến";
						}
					}
					continue;
					IL_261:
					dataRow["HOvaTEN"] = "D.BỆNH NHÂN DỊCH VỤ";
					dataRow["sTuyen"] = "Tất cả";
				}
				Utility.SetDataSourceForDataGridEx(this.grdListTH, this.m_dataTH, true, true, "1=1", "");
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00091D48 File Offset: 0x0008FF48
		private void LoadCT()
		{
			try
			{
				this.m_dataCT = new BAOCAO_BHYT().BHYT_25A_CT(new DateTime?(this.dtpFromDate.Value), new DateTime?(this.dtpToDate.Value), "BHYT", new int?(-1), new int?(Utility.Int32Dbnull(this.cboTuyen.SelectedIndex - 1, -1)), (this.cboKieuBaoCao.SelectedIndex == 0) ? "25a" : "25d", globalVariables.gv_strNoiDKKCBBD, new int?(-1));
				this.UpdateDataAlterLoad();
				if (!this.m_dataCT.Columns.Contains("IsDungTuyen"))
				{
					this.m_dataCT.Columns.Add("IsDungTuyen", typeof(string));
				}
				THU_VIEN_CHUNG.CreateXML(this.m_dataCT, "BHYT25A_CT.xml");
				foreach (object obj in this.m_dataCT.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = dataRow["dung_tuyen"].ToString();
					if (text == null)
					{
						goto IL_150;
					}
					if (!(text == "0"))
					{
						if (!(text == "1"))
						{
							goto IL_150;
						}
						dataRow["IsDungTuyen"] = "Đúng tuyến";
					}
					else
					{
						dataRow["IsDungTuyen"] = "Trái tuyến";
					}
					continue;
					IL_150:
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

		// Token: 0x06000493 RID: 1171 RVA: 0x00091F54 File Offset: 0x00090154
		private void UpdateDataAlterLoad()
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
			foreach (object obj in this.m_dataCT.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow[DmucDoituongkcb.Columns.IdLoaidoituongKcb].ToString() == "0")
				{
					if (dataRow[KcbLuotkham.Columns.MaNoicapBhyt].ToString() == globalVariables.gv_strNoicapBHYT)
					{
						if (dataRow[KcbLuotkham.Columns.MaKcbbd].ToString() == globalVariables.gv_strNoiDKKCBBD)
						{
							dataRow["DoiTuong"] = globalVariables.GvStrTendoituongNoiTinhKcbbd;
						}
						else
						{
							dataRow["DoiTuong"] = globalVariables.GvStrTendoituongNoitinhKhongKcbbd;
						}
					}
					else
					{
						dataRow["DoiTuong"] = globalVariables.GvStrTendoituongNgoaitinh;
					}
				}
				else
				{
					dataRow["DoiTuong"] = "D. BỆNH NHÂN DỊCH VỤ";
				}
				if (string.IsNullOrEmpty(dataRow["ten_nhombhyt"].ToString()))
				{
					dataRow["ten_nhombhyt"] = "Dịch vụ";
				}
				dataRow["NoiTT"] = "CSKCB";
				dataRow["LoaiKCB"] = "Ngoại";
			}
			this.m_dataCT.AcceptChanges();
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0009223C File Offset: 0x0009043C
		private void ModifyCommands()
		{
			this.cmdPrint.Enabled = (this.optTonghop.Checked ? (this.m_dataTH != null && this.m_dataTH.Rows.Count > 0) : (this.m_dataCT != null && this.m_dataCT.Rows.Count > 0));
			this.cmdPreview.Enabled = this.cmdPrint.Enabled;
			this.cmdExcel.Enabled = this.cmdPrint.Enabled;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x000922D4 File Offset: 0x000904D4
		private void dtpFromDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpToDate.Value = this.dtpFromDate.Value;
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00092320 File Offset: 0x00090520
		private void dtpToDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpFromDate.Value = this.dtpToDate.Value;
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00092369 File Offset: 0x00090569
		private void txtKCBBD_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0009236C File Offset: 0x0009056C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000923A4 File Offset: 0x000905A4
		private void InitializeComponent()
		{
			this.components = new Container();
			GridEXLayout gridEXLayout = new GridEXLayout();
			GridEXLayout gridEXLayout2 = new GridEXLayout();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(BHYT_25A));
			this.pnlHeader = new Panel();
			this.pnlSearch = new Panel();
			this.grbMau = new GroupBox();
			this.textBox1 = new TextBox();
			this.optMau2 = new RadioButton();
			this.textBox2 = new TextBox();
			this.optMau1 = new RadioButton();
			this.cboTuyen = new ComboBox();
			this.cboKieuBaoCao = new ComboBox();
			this.label7 = new Label();
			this.label6 = new Label();
			this.txtKCBBD = new AutoCompleteTextbox();
			this.txtKCBBDCode = new TextBox();
			this.txtTinhthanh = new AutoCompleteTextbox();
			this.txtTPCode = new TextBox();
			this.label9 = new Label();
			this.label8 = new Label();
			this.label4 = new Label();
			this.groupBox1 = new GroupBox();
			this.optChitiet = new RadioButton();
			this.optTonghop = new RadioButton();
			this.cmdSearch = new UIButton();
			this.label3 = new Label();
			this.dtpToDate = new CalendarCombo();
			this.lbFromDate = new Label();
			this.dtpFromDate = new CalendarCombo();
			this.pnlfunctions = new Panel();
			this.radTongTien = new UIRadioButton();
			this.radBHCT = new UIRadioButton();
			this.prgBar = new ProgressBar();
			this.cmdExcel = new UIButton();
			this.cmdPrint = new UIButton();
			this.cmdPreview = new UIButton();
			this.dtpNgayIn = new CalendarCombo();
			this.label5 = new Label();
			this.pnlMain = new Panel();
			this.tabGrid = new UITab();
			this.grdListTH = new GridEX();
			this.grdListCT = new GridEX();
			this.saveFileDialog1 = new SaveFileDialog();
			this.gridEXExporter1 = new GridEXExporter(this.components);
			this.tabTH = new UITabPage();
			this.tabCt = new UITabPage();
			this.baocaO_TIEUDE1 = new BAOCAO_TIEUDE();
			this.txtNhomBHYT = new AutoCompleteTextbox_Danhmucchung();
			this.pnlHeader.SuspendLayout();
			this.pnlSearch.SuspendLayout();
			this.grbMau.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.pnlfunctions.SuspendLayout();
			this.pnlMain.SuspendLayout();
			((ISupportInitialize)this.tabGrid).BeginInit();
			this.tabGrid.SuspendLayout();
			((ISupportInitialize)this.grdListTH).BeginInit();
			((ISupportInitialize)this.grdListCT).BeginInit();
			this.tabTH.SuspendLayout();
			this.tabCt.SuspendLayout();
			base.SuspendLayout();
			this.pnlHeader.Controls.Add(this.baocaO_TIEUDE1);
			this.pnlHeader.Dock = DockStyle.Top;
			this.pnlHeader.Location = new Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new Size(1024, 37);
			this.pnlHeader.TabIndex = 6;
			this.pnlSearch.Controls.Add(this.txtNhomBHYT);
			this.pnlSearch.Controls.Add(this.grbMau);
			this.pnlSearch.Controls.Add(this.cboTuyen);
			this.pnlSearch.Controls.Add(this.cboKieuBaoCao);
			this.pnlSearch.Controls.Add(this.label7);
			this.pnlSearch.Controls.Add(this.label6);
			this.pnlSearch.Controls.Add(this.txtKCBBD);
			this.pnlSearch.Controls.Add(this.txtTinhthanh);
			this.pnlSearch.Controls.Add(this.label9);
			this.pnlSearch.Controls.Add(this.label8);
			this.pnlSearch.Controls.Add(this.label4);
			this.pnlSearch.Controls.Add(this.groupBox1);
			this.pnlSearch.Controls.Add(this.cmdSearch);
			this.pnlSearch.Controls.Add(this.label3);
			this.pnlSearch.Controls.Add(this.dtpToDate);
			this.pnlSearch.Controls.Add(this.lbFromDate);
			this.pnlSearch.Controls.Add(this.dtpFromDate);
			this.pnlSearch.Dock = DockStyle.Top;
			this.pnlSearch.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlSearch.Location = new Point(0, 37);
			this.pnlSearch.Name = "pnlSearch";
			this.pnlSearch.Size = new Size(1024, 88);
			this.pnlSearch.TabIndex = 10;
			this.grbMau.Controls.Add(this.textBox1);
			this.grbMau.Controls.Add(this.optMau2);
			this.grbMau.Controls.Add(this.textBox2);
			this.grbMau.Controls.Add(this.optMau1);
			this.grbMau.Location = new Point(753, 43);
			this.grbMau.Name = "grbMau";
			this.grbMau.Size = new Size(151, 38);
			this.grbMau.TabIndex = 280;
			this.grbMau.TabStop = false;
			this.textBox1.Location = new Point(260, 13);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new Size(49, 21);
			this.textBox1.TabIndex = 63;
			this.textBox1.Text = "-1";
			this.optMau2.AutoSize = true;
			this.optMau2.Location = new Point(88, 13);
			this.optMau2.Name = "optMau2";
			this.optMau2.Size = new Size(58, 19);
			this.optMau2.TabIndex = 1;
			this.optMau2.Text = "Mẫu 2";
			this.optMau2.UseVisualStyleBackColor = true;
			this.textBox2.Location = new Point(205, 13);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new Size(49, 21);
			this.textBox2.TabIndex = 62;
			this.textBox2.Text = "-1";
			this.optMau1.AutoSize = true;
			this.optMau1.Checked = true;
			this.optMau1.Location = new Point(24, 12);
			this.optMau1.Name = "optMau1";
			this.optMau1.Size = new Size(58, 19);
			this.optMau1.TabIndex = 0;
			this.optMau1.TabStop = true;
			this.optMau1.Text = "Mẫu 1";
			this.optMau1.UseVisualStyleBackColor = true;
			this.cboTuyen.FormattingEnabled = true;
			this.cboTuyen.Items.AddRange(new object[]
			{
				"Tất cả",
				"Trái tuyến",
				"Đúng tuyến"
			});
			this.cboTuyen.Location = new Point(241, 55);
			this.cboTuyen.Name = "cboTuyen";
			this.cboTuyen.Size = new Size(124, 23);
			this.cboTuyen.TabIndex = 5;
			this.cboKieuBaoCao.FormattingEnabled = true;
			this.cboKieuBaoCao.Items.AddRange(new object[]
			{
				"25a",
				"25d"
			});
			this.cboKieuBaoCao.Location = new Point(456, 55);
			this.cboKieuBaoCao.Name = "cboKieuBaoCao";
			this.cboKieuBaoCao.Size = new Size(133, 23);
			this.cboKieuBaoCao.TabIndex = 6;
			this.label7.AutoSize = true;
			this.label7.Location = new Point(371, 59);
			this.label7.Name = "label7";
			this.label7.Size = new Size(79, 15);
			this.label7.TabIndex = 276;
			this.label7.Text = "Kiểu báo cáo";
			this.label6.AutoSize = true;
			this.label6.Location = new Point(607, 25);
			this.label6.Name = "label6";
			this.label6.Size = new Size(72, 15);
			this.label6.TabIndex = 61;
			this.label6.Text = "Nơi KCBBĐ";
			this.txtKCBBD._backcolor = Color.FromArgb(192, 255, 255);
			this.txtKCBBD._Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtKCBBD.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.txtKCBBD.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtKCBBD.AutoCompleteList");
			this.txtKCBBD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKCBBD.CaseSensitive = false;
			this.txtKCBBD.CompareNoID = true;
			this.txtKCBBD.DefaultCode = "-1";
			this.txtKCBBD.DefaultID = "-1";
			this.txtKCBBD.Drug_ID = null;
			this.txtKCBBD.ExtraWidth = 200;
			this.txtKCBBD.FillValueAfterSelect = false;
			this.txtKCBBD.Location = new Point(690, 21);
			this.txtKCBBD.MaxHeight = 289;
			this.txtKCBBD.MinTypedCharacters = 2;
			this.txtKCBBD.MyCode = "-1";
			this.txtKCBBD.MyID = "-1";
			this.txtKCBBD.Name = "txtKCBBD";
			this.txtKCBBD.RaiseEvent = false;
			this.txtKCBBD.RaiseEventEnter = false;
			this.txtKCBBD.RaiseEventEnterWhenEmpty = false;
			this.txtKCBBD.SelectedIndex = -1;
			this.txtKCBBD.Size = new Size(214, 21);
			this.txtKCBBD.splitChar = '@';
			this.txtKCBBD.splitCharIDAndCode = '#';
			this.txtKCBBD.TabIndex = 3;
			this.txtKCBBD.TakeCode = false;
			this.txtKCBBD.txtMyCode = this.txtKCBBDCode;
			this.txtKCBBD.txtMyCode_Edit = null;
			this.txtKCBBD.txtMyID = null;
			this.txtKCBBD.txtMyID_Edit = null;
			this.txtKCBBD.txtMyName = null;
			this.txtKCBBD.txtMyName_Edit = null;
			this.txtKCBBD.txtNext = null;
			this.txtKCBBD.TextChanged += this.txtKCBBD_TextChanged;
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
			this.txtTinhthanh.Location = new Point(456, 21);
			this.txtTinhthanh.MaxHeight = 289;
			this.txtTinhthanh.MinTypedCharacters = 2;
			this.txtTinhthanh.MyCode = "-1";
			this.txtTinhthanh.MyID = "-1";
			this.txtTinhthanh.Name = "txtTinhthanh";
			this.txtTinhthanh.RaiseEvent = true;
			this.txtTinhthanh.RaiseEventEnter = false;
			this.txtTinhthanh.RaiseEventEnterWhenEmpty = false;
			this.txtTinhthanh.SelectedIndex = -1;
			this.txtTinhthanh.Size = new Size(133, 21);
			this.txtTinhthanh.splitChar = '@';
			this.txtTinhthanh.splitCharIDAndCode = '#';
			this.txtTinhthanh.TabIndex = 2;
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
			this.label9.Location = new Point(385, 23);
			this.label9.Name = "label9";
			this.label9.Size = new Size(68, 15);
			this.label9.TabIndex = 58;
			this.label9.Text = "Tỉnh/T.Phố:";
			this.label8.AutoSize = true;
			this.label8.Location = new Point(195, 59);
			this.label8.Name = "label8";
			this.label8.Size = new Size(40, 15);
			this.label8.TabIndex = 57;
			this.label8.Text = "Tuyến";
			this.label4.AutoSize = true;
			this.label4.ForeColor = Color.RoyalBlue;
			this.label4.Location = new Point(15, 59);
			this.label4.Name = "label4";
			this.label4.Size = new Size(41, 15);
			this.label4.TabIndex = 53;
			this.label4.Text = "Nhóm";
			this.groupBox1.Controls.Add(this.txtKCBBDCode);
			this.groupBox1.Controls.Add(this.optChitiet);
			this.groupBox1.Controls.Add(this.txtTPCode);
			this.groupBox1.Controls.Add(this.optTonghop);
			this.groupBox1.Location = new Point(595, 43);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new Size(152, 38);
			this.groupBox1.TabIndex = 10;
			this.groupBox1.TabStop = false;
			this.optChitiet.AutoSize = true;
			this.optChitiet.Location = new Point(83, 12);
			this.optChitiet.Name = "optChitiet";
			this.optChitiet.Size = new Size(63, 19);
			this.optChitiet.TabIndex = 1;
			this.optChitiet.Text = "Chi tiết";
			this.optChitiet.UseVisualStyleBackColor = true;
			this.optTonghop.AutoSize = true;
			this.optTonghop.Checked = true;
			this.optTonghop.Location = new Point(6, 12);
			this.optTonghop.Name = "optTonghop";
			this.optTonghop.Size = new Size(78, 19);
			this.optTonghop.TabIndex = 0;
			this.optTonghop.TabStop = true;
			this.optTonghop.Text = "Tổng hợp";
			this.optTonghop.UseVisualStyleBackColor = true;
			this.cmdSearch.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdSearch.Image = (Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new Size(0, 0);
			this.cmdSearch.Location = new Point(910, 21);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new Size(111, 57);
			this.cmdSearch.TabIndex = 5;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.label3.Location = new Point(201, 21);
			this.label3.Name = "label3";
			this.label3.Size = new Size(34, 23);
			this.label3.TabIndex = 45;
			this.label3.Text = "đến";
			this.label3.TextAlign = ContentAlignment.MiddleRight;
			this.dtpToDate.CustomFormat = "dd/MM/yyyy";
			this.dtpToDate.DateFormat = DateFormat.Custom;
			this.dtpToDate.DropDownCalendar.Name = "";
			this.dtpToDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpToDate.Location = new Point(241, 21);
			this.dtpToDate.Name = "dtpToDate";
			this.dtpToDate.ShowUpDown = true;
			this.dtpToDate.Size = new Size(124, 21);
			this.dtpToDate.TabIndex = 1;
			this.dtpToDate.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.lbFromDate.Location = new Point(2, 21);
			this.lbFromDate.Name = "lbFromDate";
			this.lbFromDate.Size = new Size(54, 23);
			this.lbFromDate.TabIndex = 44;
			this.lbFromDate.Text = "Từ ngày";
			this.lbFromDate.TextAlign = ContentAlignment.MiddleRight;
			this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtpFromDate.DateFormat = DateFormat.Custom;
			this.dtpFromDate.DropDownCalendar.FirstDayOfWeek = CalendarDayOfWeek.Sunday;
			this.dtpFromDate.DropDownCalendar.Name = "";
			this.dtpFromDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpFromDate.Location = new Point(62, 21);
			this.dtpFromDate.Name = "dtpFromDate";
			this.dtpFromDate.ShowUpDown = true;
			this.dtpFromDate.Size = new Size(133, 21);
			this.dtpFromDate.TabIndex = 0;
			this.dtpFromDate.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.pnlfunctions.Controls.Add(this.radTongTien);
			this.pnlfunctions.Controls.Add(this.radBHCT);
			this.pnlfunctions.Controls.Add(this.prgBar);
			this.pnlfunctions.Controls.Add(this.cmdExcel);
			this.pnlfunctions.Controls.Add(this.cmdPrint);
			this.pnlfunctions.Controls.Add(this.cmdPreview);
			this.pnlfunctions.Controls.Add(this.dtpNgayIn);
			this.pnlfunctions.Controls.Add(this.label5);
			this.pnlfunctions.Dock = DockStyle.Bottom;
			this.pnlfunctions.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlfunctions.Location = new Point(0, 713);
			this.pnlfunctions.Name = "pnlfunctions";
			this.pnlfunctions.Size = new Size(1024, 55);
			this.pnlfunctions.TabIndex = 11;
			this.radTongTien.ForeColor = Color.Black;
			this.radTongTien.Location = new Point(446, 15);
			this.radTongTien.Name = "radTongTien";
			this.radTongTien.Size = new Size(105, 23);
			this.radTongTien.TabIndex = 284;
			this.radTongTien.Text = "&In tổng tiền ";
			this.radTongTien.ToolTipText = "In tổng tiền bằng chữ của tổng tiền";
			this.radBHCT.Checked = true;
			this.radBHCT.ForeColor = Color.Black;
			this.radBHCT.Location = new Point(253, 16);
			this.radBHCT.Name = "radBHCT";
			this.radBHCT.Size = new Size(187, 23);
			this.radBHCT.TabIndex = 283;
			this.radBHCT.TabStop = true;
			this.radBHCT.Text = "&In tổng tiền Bảo hiểm chi trả";
			this.radBHCT.ToolTipText = "In tổng tiền bằng chữ  Bảo hiểm chi trả của danh sách bệnh nhân trên lưới";
			this.prgBar.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.prgBar.Location = new Point(9, 34);
			this.prgBar.Name = "prgBar";
			this.prgBar.Size = new Size(466, 16);
			this.prgBar.TabIndex = 18;
			this.prgBar.Visible = false;
			this.cmdExcel.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdExcel.Enabled = false;
			this.cmdExcel.Image = (Image)componentResourceManager.GetObject("cmdExcel.Image");
			this.cmdExcel.ImageSize = new Size(24, 24);
			this.cmdExcel.Location = new Point(869, 7);
			this.cmdExcel.Name = "cmdExcel";
			this.cmdExcel.Size = new Size(140, 39);
			this.cmdExcel.TabIndex = 17;
			this.cmdExcel.Text = "Excel";
			this.cmdPrint.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPrint.Enabled = false;
			this.cmdPrint.Image = (Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new Size(24, 24);
			this.cmdPrint.Location = new Point(564, 7);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new Size(140, 39);
			this.cmdPrint.TabIndex = 13;
			this.cmdPrint.Text = "In";
			this.cmdPreview.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPreview.Enabled = false;
			this.cmdPreview.Image = (Image)componentResourceManager.GetObject("cmdPreview.Image");
			this.cmdPreview.ImageSize = new Size(24, 24);
			this.cmdPreview.Location = new Point(711, 7);
			this.cmdPreview.Name = "cmdPreview";
			this.cmdPreview.Size = new Size(152, 39);
			this.cmdPreview.TabIndex = 12;
			this.cmdPreview.Text = "Xem trước khi in";
			this.dtpNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayIn.DateFormat = DateFormat.Custom;
			this.dtpNgayIn.DropDownCalendar.Name = "";
			this.dtpNgayIn.ForeColor = Color.Black;
			this.dtpNgayIn.Location = new Point(117, 15);
			this.dtpNgayIn.Name = "dtpNgayIn";
			this.dtpNgayIn.ShowUpDown = true;
			this.dtpNgayIn.Size = new Size(126, 21);
			this.dtpNgayIn.TabIndex = 49;
			this.dtpNgayIn.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.label5.ForeColor = Color.Black;
			this.label5.Location = new Point(10, 16);
			this.label5.Name = "label5";
			this.label5.Size = new Size(101, 23);
			this.label5.TabIndex = 50;
			this.label5.Text = "Ngày in:";
			this.label5.TextAlign = ContentAlignment.MiddleRight;
			this.pnlMain.Controls.Add(this.tabGrid);
			this.pnlMain.Dock = DockStyle.Fill;
			this.pnlMain.Location = new Point(0, 125);
			this.pnlMain.Name = "pnlMain";
			this.pnlMain.Size = new Size(1024, 588);
			this.pnlMain.TabIndex = 277;
			this.tabGrid.Dock = DockStyle.Fill;
			this.tabGrid.Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.tabGrid.Location = new Point(0, 0);
			this.tabGrid.Name = "tabGrid";
			this.tabGrid.Size = new Size(1024, 588);
			this.tabGrid.TabIndex = 276;
			this.tabGrid.TabPages.AddRange(new UITabPage[]
			{
				this.tabTH,
				this.tabCt
			});
			this.tabGrid.VisualStyle = TabVisualStyle.Normal;
			this.grdListTH.AllowEdit = InheritableBoolean.False;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdListTH_DesignTimeLayout.LayoutString");
			this.grdListTH.DesignTimeLayout = gridEXLayout;
			this.grdListTH.Dock = DockStyle.Fill;
			this.grdListTH.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.grdListTH.GroupByBoxVisible = false;
			this.grdListTH.GroupRowFormatStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
			this.grdListTH.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grdListTH.GroupRowFormatStyle.ForeColor = Color.FromArgb(0, 0, 64);
			this.grdListTH.Location = new Point(0, 0);
			this.grdListTH.Name = "grdListTH";
			this.grdListTH.Size = new Size(1020, 562);
			this.grdListTH.TabIndex = 271;
			this.grdListTH.TotalRow = InheritableBoolean.True;
			this.grdListTH.TotalRowFormatStyle.BackColor = Color.FromArgb(255, 192, 192);
			this.grdListTH.TotalRowFormatStyle.Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Bold);
			this.grdListTH.TotalRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grdListTH.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdListTH.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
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
			this.grdListCT.GroupRowFormatStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
			this.grdListCT.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grdListCT.GroupRowFormatStyle.ForeColor = Color.FromArgb(0, 0, 64);
			this.grdListCT.GroupTotalRowFormatStyle.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
			this.grdListCT.GroupTotals = GroupTotals.Always;
			this.grdListCT.HideSelection = HideSelection.Highlight;
			this.grdListCT.Location = new Point(0, 0);
			this.grdListCT.Name = "grdListCT";
			this.grdListCT.RecordNavigator = true;
			this.grdListCT.Size = new Size(1020, 562);
			this.grdListCT.TabIndex = 272;
			this.grdListCT.TotalRow = InheritableBoolean.True;
			this.grdListCT.TotalRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdListCT.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdListCT.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
			this.tabTH.Controls.Add(this.grdListTH);
			this.tabTH.Location = new Point(1, 23);
			this.tabTH.Name = "tabTH";
			this.tabTH.Size = new Size(1020, 562);
			this.tabTH.TabStop = true;
			this.tabTH.Text = "Báo cáo 25A tổng hợp";
			this.tabCt.Controls.Add(this.grdListCT);
			this.tabCt.Location = new Point(1, 23);
			this.tabCt.Name = "tabCt";
			this.tabCt.Size = new Size(1020, 562);
			this.tabCt.TabStop = true;
			this.tabCt.Text = "Báo cáo 25A chi tiết";
			this.baocaO_TIEUDE1.Dock = DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "BHYT25ATH";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "";
			this.baocaO_TIEUDE1.PicImg = (Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new Size(1024, 34);
			this.baocaO_TIEUDE1.TabIndex = 1;
			this.baocaO_TIEUDE1.TIEUDE = "DANH SÁCH ĐỀ NGHỊ THANH TOÁN CHI PHÍ KCB NGOẠI TRÚ";
			this.baocaO_TIEUDE1.TitleFont = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtNhomBHYT._backcolor = Color.FromArgb(192, 255, 255);
			this.txtNhomBHYT._Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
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
			this.txtNhomBHYT.Location = new Point(62, 56);
			this.txtNhomBHYT.MaxHeight = 300;
			this.txtNhomBHYT.MinTypedCharacters = 2;
			this.txtNhomBHYT.MyCode = "-1";
			this.txtNhomBHYT.MyID = "-1";
			this.txtNhomBHYT.Name = "txtNhomBHYT";
			this.txtNhomBHYT.RaiseEvent = false;
			this.txtNhomBHYT.RaiseEventEnter = false;
			this.txtNhomBHYT.RaiseEventEnterWhenEmpty = false;
			this.txtNhomBHYT.SelectedIndex = -1;
			this.txtNhomBHYT.Size = new Size(133, 21);
			this.txtNhomBHYT.splitChar = '@';
			this.txtNhomBHYT.splitCharIDAndCode = '#';
			this.txtNhomBHYT.TabIndex = 4;
			this.txtNhomBHYT.TakeCode = false;
			this.txtNhomBHYT.txtMyCode = null;
			this.txtNhomBHYT.txtMyCode_Edit = null;
			this.txtNhomBHYT.txtMyID = null;
			this.txtNhomBHYT.txtMyID_Edit = null;
			this.txtNhomBHYT.txtMyName = null;
			this.txtNhomBHYT.txtMyName_Edit = null;
			this.txtNhomBHYT.txtNext = null;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.pnlMain);
			base.Controls.Add(this.pnlfunctions);
			base.Controls.Add(this.pnlSearch);
			base.Controls.Add(this.pnlHeader);
			this.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = "BHYT_25A";
			base.Size = new Size(1024, 768);
			this.pnlHeader.ResumeLayout(false);
			this.pnlSearch.ResumeLayout(false);
			this.pnlSearch.PerformLayout();
			this.grbMau.ResumeLayout(false);
			this.grbMau.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.pnlfunctions.ResumeLayout(false);
			this.pnlfunctions.PerformLayout();
			this.pnlMain.ResumeLayout(false);
			((ISupportInitialize)this.tabGrid).EndInit();
			this.tabGrid.ResumeLayout(false);
			((ISupportInitialize)this.grdListTH).EndInit();
			((ISupportInitialize)this.grdListCT).EndInit();
			this.tabTH.ResumeLayout(false);
			this.tabCt.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040007D1 RID: 2001
		private DataTable m_dataTH;

		// Token: 0x040007D2 RID: 2002
		private DataTable m_dataCT;

		// Token: 0x040007D3 RID: 2003
		private Logger log;

		// Token: 0x040007D4 RID: 2004
		private IContainer components = null;

		// Token: 0x040007D5 RID: 2005
		private Panel pnlHeader;

		// Token: 0x040007D6 RID: 2006
		private Panel pnlSearch;

		// Token: 0x040007D7 RID: 2007
		private Label label6;

		// Token: 0x040007D8 RID: 2008
		public AutoCompleteTextbox txtKCBBD;

		// Token: 0x040007D9 RID: 2009
		private TextBox txtKCBBDCode;

		// Token: 0x040007DA RID: 2010
		public AutoCompleteTextbox txtTinhthanh;

		// Token: 0x040007DB RID: 2011
		private TextBox txtTPCode;

		// Token: 0x040007DC RID: 2012
		private Label label9;

		// Token: 0x040007DD RID: 2013
		private Label label8;

		// Token: 0x040007DE RID: 2014
		private Label label4;

		// Token: 0x040007DF RID: 2015
		private GroupBox groupBox1;

		// Token: 0x040007E0 RID: 2016
		private RadioButton optChitiet;

		// Token: 0x040007E1 RID: 2017
		private RadioButton optTonghop;

		// Token: 0x040007E2 RID: 2018
		private UIButton cmdSearch;

		// Token: 0x040007E3 RID: 2019
		private Label label3;

		// Token: 0x040007E4 RID: 2020
		public CalendarCombo dtpToDate;

		// Token: 0x040007E5 RID: 2021
		private Label lbFromDate;

		// Token: 0x040007E6 RID: 2022
		public CalendarCombo dtpFromDate;

		// Token: 0x040007E7 RID: 2023
		private Panel pnlfunctions;

		// Token: 0x040007E8 RID: 2024
		private ProgressBar prgBar;

		// Token: 0x040007E9 RID: 2025
		private UIButton cmdExcel;

		// Token: 0x040007EA RID: 2026
		private UIButton cmdPrint;

		// Token: 0x040007EB RID: 2027
		private UIButton cmdPreview;

		// Token: 0x040007EC RID: 2028
		private CalendarCombo dtpNgayIn;

		// Token: 0x040007ED RID: 2029
		private Label label5;

		// Token: 0x040007EE RID: 2030
		private Panel pnlMain;

		// Token: 0x040007EF RID: 2031
		private UITab tabGrid;

		// Token: 0x040007F0 RID: 2032
		private UITabPage tabTH;

		// Token: 0x040007F1 RID: 2033
		private UITabPage tabCt;

		// Token: 0x040007F2 RID: 2034
		private SaveFileDialog saveFileDialog1;

		// Token: 0x040007F3 RID: 2035
		private GridEXExporter gridEXExporter1;

		// Token: 0x040007F4 RID: 2036
		private GridEX grdListCT;

		// Token: 0x040007F5 RID: 2037
		private GridEX grdListTH;

		// Token: 0x040007F6 RID: 2038
		public ComboBox cboTuyen;

		// Token: 0x040007F7 RID: 2039
		public ComboBox cboKieuBaoCao;

		// Token: 0x040007F8 RID: 2040
		private Label label7;

		// Token: 0x040007F9 RID: 2041
		private GroupBox grbMau;

		// Token: 0x040007FA RID: 2042
		private TextBox textBox1;

		// Token: 0x040007FB RID: 2043
		private RadioButton optMau2;

		// Token: 0x040007FC RID: 2044
		private TextBox textBox2;

		// Token: 0x040007FD RID: 2045
		private RadioButton optMau1;

		// Token: 0x040007FE RID: 2046
		private UIRadioButton radTongTien;

		// Token: 0x040007FF RID: 2047
		private UIRadioButton radBHCT;

		// Token: 0x04000800 RID: 2048
		private BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000801 RID: 2049
		private AutoCompleteTextbox_Danhmucchung txtNhomBHYT;
	}
}
