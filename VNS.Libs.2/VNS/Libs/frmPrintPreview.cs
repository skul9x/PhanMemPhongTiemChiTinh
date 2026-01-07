using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using Microsoft.VisualBasic;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Properties;

namespace VNS.Libs
{
	// Token: 0x0200009F RID: 159
	public partial class frmPrintPreview : Form
	{
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00023760 File Offset: 0x00021960
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00023777 File Offset: 0x00021977
		public string mv_sReportFileName { get; set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00023780 File Offset: 0x00021980
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00023797 File Offset: 0x00021997
		public string mv_sReportCode { get; set; }

		// Token: 0x060006BA RID: 1722 RVA: 0x000237A0 File Offset: 0x000219A0
		public frmPrintPreview(string FormTitle, ReportDocument RptDoc, bool pv_bSetContent, bool pv_bDisplayPrintButton)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.log = LogManager.GetCurrentClassLogger();
			this.Text = FormTitle;
			this.RptDoc = RptDoc;
			this.cmdTrinhKy.Visible = pv_bSetContent;
			this.mv_bSetContent = pv_bSetContent;
			this.crptViewer.ShowRefreshButton = false;
			this.crptViewer.ShowPrintButton = pv_bDisplayPrintButton;
			this.txtCopyPage.LostFocus += this.txtSoCopyPage_LostFocus;
			this.InitializeEvents();
			this.log = LogManager.GetCurrentClassLogger();
			this.CauHinh();
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x000238CC File Offset: 0x00021ACC
		public int getPrintNumber
		{
			get
			{
				return Utility.Int32Dbnull(this.txtCopyPage.Text, 1);
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x000238F4 File Offset: 0x00021AF4
		public void SetDefaultPrinter(string printerName, int printype)
		{
			this.printype = printype;
			bool flag = false;
			try
			{
				for (int i = 0; i <= this.cboPrinter.Items.Count - 1; i++)
				{
					if (Utility.DoTrim(this.cboPrinter.Items[i].Text).ToUpper() == Utility.DoTrim(printerName).ToUpper())
					{
						this.cboPrinter.SelectedIndex = i;
						return;
					}
				}
				if (!flag)
				{
					this.cboPrinter.Text = "Chọn máy in";
					this.cboPrinter.SelectedIndex = -1;
				}
			}
			catch
			{
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x000239B8 File Offset: 0x00021BB8
		public void SetDefaultPrinter(string printerName, int printype, int numofcopies)
		{
			this.printype = printype;
			this.txtCopyPage.Text = numofcopies.ToString();
			bool flag = false;
			try
			{
				for (int i = 0; i <= this.cboPrinter.Items.Count - 1; i++)
				{
					if (Utility.DoTrim(this.cboPrinter.Items[i].Text).ToUpper() == Utility.DoTrim(printerName).ToUpper())
					{
						this.cboPrinter.SelectedIndex = i;
						return;
					}
				}
				if (!flag)
				{
					this.cboPrinter.Text = "Chọn máy in";
					this.cboPrinter.SelectedIndex = -1;
				}
			}
			catch
			{
			}
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00023A90 File Offset: 0x00021C90
		private void CauHinh()
		{
			this.LoadLaserPrinters();
			this.v_Hasloaded = true;
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00023AA1 File Offset: 0x00021CA1
		private void txtSoCopyPage_LostFocus(object sender, EventArgs eventArgs)
		{
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00023AA4 File Offset: 0x00021CA4
		public frmPrintPreview()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.cmdTrinhKy.Visible = false;
			this.crptViewer.ShowRefreshButton = true;
			this.InitializeEvents();
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00023B78 File Offset: 0x00021D78
		private void InitializeEvents()
		{
			this.cmdTrinhKy.Click += this.cmdTrinhKy_Click;
			this.cmdExcel.Click += this.cmdExcel_Click;
			base.Load += this.frmPrintPreview_Load;
			base.KeyDown += this.frmPrintPreview_KeyDown;
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00023BDC File Offset: 0x00021DDC
		private void frmPrintPreview_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.P)
			{
				if (this.PrintCopy)
				{
					this.cmdPrint.PerformClick();
				}
				else
				{
					this.crptViewer.PrintReport();
				}
			}
			else if (e.Control && (e.KeyCode == Keys.E || e.KeyCode == Keys.S))
			{
				this.cmdExcel.PerformClick();
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00023C88 File Offset: 0x00021E88
		private void frmPrintPreview_Load(object sender, EventArgs e)
		{
			try
			{
				this.crptViewer.ReportSource = this.RptDoc;
				this.reportTitle1.Init(this.mv_sReportCode);
				this.addTrinhKy_OnFormLoad();
				this.cmdPrint.Focus();
				this.CleanTemporaryFolders();
				if (this.AutoClose)
				{
					base.Close();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00023D04 File Offset: 0x00021F04
		private void LoadPrintNumberByReportCode()
		{
			try
			{
				if (Utility.Laygiatrithamsohethong("PRINTSOLUONGTHEOMAY_NGUOISUDUNG", "1", true) == "1")
				{
					string path = string.Concat(new string[]
					{
						Application.StartupPath,
						"\\UserPrintNumber\\",
						globalVariables.UserName,
						"_",
						this.mv_sReportFileName,
						".txt"
					});
					if (File.Exists(path))
					{
						this.txtCopyPage.Text = File.ReadAllText(path);
					}
					else
					{
						this.txtCopyPage.Text = "1";
					}
				}
				else
				{
					SysReport sysReport = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(this.mv_sReportCode).ExecuteSingle<SysReport>();
					if (sysReport != null)
					{
						this.txtCopyPage.Text = Utility.Int16Dbnull(sysReport.PrintNumber, 1).ToString();
					}
					else
					{
						DataTable dataTable = SPs.SysGetReport(this.mv_sReportFileName).GetDataSet().Tables[0];
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							this.txtCopyPage.Text = Utility.Int16Dbnull(dataTable.Rows[0][SysReport.Columns.PrintNumber], 1).ToString();
						}
						else
						{
							this.txtCopyPage.Text = "1";
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00023ED0 File Offset: 0x000220D0
		private void LoadPrintNumberByUserName()
		{
			try
			{
				string text = string.Concat(new string[]
				{
					Application.StartupPath,
					"\\UserPrintNumber\\",
					globalVariables.UserName,
					"_",
					this.mv_sReportFileName,
					".txt"
				});
				string directoryName = Path.GetDirectoryName(text);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				string firstValueFromFile = frmPrintPreview.GetFirstValueFromFile(text);
				if (firstValueFromFile == "-1")
				{
					this.LoadPrintNumberByReportCode();
				}
				else
				{
					this.txtCopyPage.Text = firstValueFromFile;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00023F8C File Offset: 0x0002218C
		public static string GetFirstValueFromFile(string fileName)
		{
			string result;
			try
			{
				if (!File.Exists(fileName))
				{
					result = "-1";
				}
				else
				{
					using (StreamReader streamReader = new StreamReader(fileName))
					{
						object obj = streamReader.ReadLine();
						if (obj == null)
						{
							result = "-1";
						}
						else
						{
							result = obj.ToString().Trim();
						}
					}
				}
			}
			catch
			{
				result = "-1";
			}
			return result;
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00024018 File Offset: 0x00022218
		public void Hide_Control()
		{
			this.cmdTrinhKy.Visible = false;
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00024028 File Offset: 0x00022228
		private void cmdTrinhKy_Click(object sender, EventArgs e)
		{
			this.addTrinhKy_OnButtonClick();
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00024034 File Offset: 0x00022234
		public void addTrinhKy_OnFormLoad()
		{
			try
			{
				this.LoadPrintNumberByReportCode();
				this.mv_oRptFieldObj = this.GetTrinhky(this.crptViewer.ParameterFieldInfo);
				this.mv_oNguoiKy = new cls_SignInfor(string.IsNullOrEmpty(this.mv_sReportFileName) ? this.RptDoc.ToString() : this.mv_sReportFileName, "");
				if (this.mv_oNguoiKy != null)
				{
					if (this.mv_oNguoiKy._TonTai)
					{
						this.Text += " Ton tai TK";
						this.SetParamAgain();
					}
					else
					{
						this.Text += " Ko Ton tai TK";
						string pVal = "";
						Utility.SetParameterValue(this.RptDoc, "txtTrinhky", pVal);
					}
				}
				else
				{
					Utility.ShowMsg("No Trình ký");
				}
				this.crptViewer.ReportSource = this.RptDoc;
			}
			catch (Exception ex)
			{
				this.mv_oRptText = null;
				Utility.CatchException("addTrinhKy_OnFormLoad-->", ex);
				this.cmdTrinhKy.Visible = false;
			}
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00024160 File Offset: 0x00022360
		public void addTrinhKy_OnButtonClick()
		{
			if (this.mv_oRptFieldObj == null)
			{
				Utility.ShowMsg("Hệ thống không phát hiện trình ký trên báo cáo này. Mời bạn kiểm tra lại");
			}
			else
			{
				try
				{
					frm_SignInfor frm_SignInfor = new frm_SignInfor();
					frm_SignInfor.txtBaoCao.Text = ((Utility.DoTrim(this.mv_oNguoiKy.mv_TEN_BIEUBC) == "") ? this.mv_sReportFileName : Utility.DoTrim(this.mv_oNguoiKy.mv_TEN_BIEUBC));
					frm_SignInfor.txtTrinhky.Rtf = this.mv_oNguoiKy.mv_NOI_DUNG;
					frm_SignInfor.mv_sFontName = this.mv_oNguoiKy.mv_FONT_CHU;
					frm_SignInfor.mv_sFontSize = this.mv_oNguoiKy.mv_CO_CHU.ToString();
					frm_SignInfor.mv_sFontStyle = this.mv_oNguoiKy.mv_KIEU_CHU;
					frm_SignInfor.ShowDialog();
					if (frm_SignInfor.mv_bChapNhan)
					{
						this.mv_oNguoiKy.mv_TEN_BIEUBC = frm_SignInfor.txtBaoCao.Text.Trim();
						if (!this.mv_bAdded)
						{
							this.mv_oNguoiKy.mv_NOI_DUNG = frm_SignInfor.txtTrinhky.Rtf;
						}
						else
						{
							this.mv_oNguoiKy.mv_NOI_DUNG = frm_SignInfor.txtTrinhky.Rtf;
						}
						if (frm_SignInfor.chkGhiLai.Checked)
						{
							this.mv_oNguoiKy.updateRPTtoDB();
						}
						this.SetParamAgain();
						this.crptViewer.ReportSource = this.RptDoc;
					}
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0002430C File Offset: 0x0002250C
		private void SetTrinhky(ParameterFields p)
		{
			try
			{
				ParameterFields parameterFields = new ParameterFields();
				for (int i = 0; i <= p.Count - 1; i++)
				{
					if (p[i].ParameterFieldName.ToUpper() == "txtTrinhky".ToUpper())
					{
						if (this.mv_bSetContent)
						{
							string text = this.mv_oNguoiKy.mv_NOI_DUNG;
							text = text.Replace("&DIADIEM", Utility.GetRtfUnicodeEscapedString(Utility.Laygiatrithamsohethong("DIA_DIEM", "Địa điểm", false)));
							text = text.Replace("&NHANVIEN", Utility.GetRtfUnicodeEscapedString(globalVariables.gv_strTenNhanvien));
							text = text.Replace("&NGAYIN", Utility.GetRtfUnicodeEscapedString(Utility.FormatDateTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem)));
							text = text.Replace("&NGUOIIN", Utility.GetRtfUnicodeEscapedString(globalVariables.gv_strTenNhanvien));
							text = text.Replace("&PHUT", Strings.Right("0" + this.NGAY.Minute, 2)).Replace("&GIO", Strings.Right("0" + this.NGAY.Hour, 2)).Replace("&NGAY", Strings.Right("0" + this.NGAY.Day, 2)).Replace("&THANG", Strings.Right("0" + this.NGAY.Month, 2)).Replace("&NAM", this.NGAY.Year.ToString());
							this.RptDoc.SetParameterValue(p[i].ParameterFieldName, text);
						}
						else
						{
							this.RptDoc.SetParameterValue(p[i].ParameterFieldName, "");
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("SetTrinhky-->" + ex.Message);
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00024540 File Offset: 0x00022740
		private ParameterField GetTrinhky(ParameterFields p)
		{
			ParameterField result;
			try
			{
				ParameterFields parameterFields = new ParameterFields();
				for (int i = 0; i <= p.Count - 1; i++)
				{
					if (Utility.DoTrim(p[i].ParameterFieldName.ToUpper()) == "txtTrinhky".ToUpper())
					{
						this.Text += " Có TK";
						return p[i];
					}
				}
				this.Text += "- Không có TK";
				result = null;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("GetTrinhky-->" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0002460C File Offset: 0x0002280C
		private void SetParamAgain()
		{
			if (this.mv_oNguoiKy != null)
			{
				string text = this.mv_oNguoiKy.mv_NOI_DUNG;
				text = text.Replace("&DIADIEM", Utility.GetRtfUnicodeEscapedString(Utility.Laygiatrithamsohethong("DIA_DIEM", "Địa điểm", false)));
				text = text.Replace("&NHANVIEN", Utility.GetRtfUnicodeEscapedString(globalVariables.gv_strTenNhanvien));
				text = text.Replace("&NGAYIN", Utility.GetRtfUnicodeEscapedString(Utility.FormatDateTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem)));
				text = text.Replace("&NGUOIIN", Utility.GetRtfUnicodeEscapedString(globalVariables.gv_strTenNhanvien));
				text = text.Replace("&PHUT", Strings.Right("0" + this.NGAY.Minute, 2)).Replace("&GIO", Strings.Right("0" + this.NGAY.Hour, 2)).Replace("&NGAY", Strings.Right("0" + this.NGAY.Day.ToString(), 2)).Replace("&THANG", Strings.Right("0" + this.NGAY.Month.ToString(), 2)).Replace("&NAM", this.NGAY.Year.ToString());
				Utility.SetParameterValueNoCheckExists(this.RptDoc, "txtTrinhky", text);
			}
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00024784 File Offset: 0x00022984
		private object getDefaultValue(ParameterValueKind kind)
		{
			object result;
			if (kind == ParameterValueKind.StringParameter)
			{
				result = "";
			}
			else if (kind == ParameterValueKind.BooleanParameter)
			{
				result = false;
			}
			else if (kind == ParameterValueKind.CurrencyParameter)
			{
				result = 0;
			}
			else if (kind == ParameterValueKind.DateParameter)
			{
				result = DateTime.Now;
			}
			else if (kind == ParameterValueKind.DateTimeParameter)
			{
				result = DateTime.Now;
			}
			else if (kind == ParameterValueKind.NumberParameter)
			{
				result = 0;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0002481A File Offset: 0x00022A1A
		private void crptViewer_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00024820 File Offset: 0x00022A20
		private void cmdExcel_Click(object sender, EventArgs e)
		{
			try
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Title = "VSS-->Save to Excel file";
				saveFileDialog.Filter = "Excel files|*.XLS";
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					string text = saveFileDialog.FileName;
					if (!text.Contains(".XLS"))
					{
						text += ".XLS";
					}
					this.Text = "Đang lưu dữ liệu ra file: " + text;
					this.RptDoc.ExportToDisk(ExportFormatType.Excel, text);
					this.Text = "In dữ liệu";
					if (Utility.AcceptQuestion("Đã xuất dữ liệu thành công ra file Excel ở đường dẫn: " + text + "\r\nBạn có muốn mở file Excel ra xem không?", "Thông báo", true))
					{
						Process.Start(text);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00024904 File Offset: 0x00022B04
		private void LoadLaserPrinters()
		{
			try
			{
				this.cboPrinter.Items.Clear();
				for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
				{
					string value = PrinterSettings.InstalledPrinters[i];
					this.cboPrinter.Items.Add(value);
				}
			}
			catch
			{
			}
			finally
			{
				if (this.cboPrinter.Items.Count <= 0)
				{
					Utility.ShowMsg("no printers found on your computer", "warning");
				}
				this.cboPrinter.Text = PropertyLib._MayInProperties.Tenmayincuoicung;
			}
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x000249C8 File Offset: 0x00022BC8
		private void cmdTrinhKy_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000249CB File Offset: 0x00022BCB
		private void frmPrintPreview_Load_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x000249CE File Offset: 0x00022BCE
		private void cmdTrinhKy_Click_2(object sender, EventArgs e)
		{
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x000249D4 File Offset: 0x00022BD4
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtCopyPage.Text) <= 0)
				{
					this.txtCopyPage.Focus();
					this.txtCopyPage.SelectAll();
					this.txtCopyPage.Text = "1";
					return;
				}
				this.log.Trace(new LogMessageGenerator(DateTime.Now.ToString));
				this.WritePrintNumber(this.txtCopyPage.Text);
				this.log.Trace(new LogMessageGenerator(DateTime.Now.ToString));
				if (this.cboPrinter.SelectedIndex > -1)
				{
					this.RptDoc.PrintOptions.PrinterName = this.cboPrinter.Text;
					this.log.Trace(new LogMessageGenerator(DateTime.Now.ToString));
					this.RptDoc.PrintToPrinter(Utility.Int32Dbnull(this.txtCopyPage.Text, 1), true, 0, 0);
					this.log.Trace(new LogMessageGenerator(DateTime.Now.ToString));
					switch (this.printype)
					{
					case 0:
						PropertyLib._MayInProperties.TenMayInBienlai = this.cboPrinter.Text;
						break;
					case 1:
						PropertyLib._MayInProperties.TenMayInHoadon = this.cboPrinter.Text;
						break;
					case 2:
						PropertyLib._MayInProperties.TenMayInPhieuKCB = this.cboPrinter.Text;
						break;
					default:
						PropertyLib._MayInProperties.TenMayInBienlai = this.cboPrinter.Text;
						break;
					}
					PropertyLib.SaveProperty(PropertyLib._MayInProperties);
					this.log.Trace(new LogMessageGenerator(DateTime.Now.ToString));
					base.Close();
				}
				else
				{
					Utility.ShowMsg("Bạn cần chọn máy in", "Thông báo");
				}
			}
			catch (Exception)
			{
			}
			this.log.Trace(new LogMessageGenerator(DateTime.Now.ToString));
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00024C2C File Offset: 0x00022E2C
		private void WritePrintNumber(string _number)
		{
			try
			{
				string path = string.Concat(new string[]
				{
					Application.StartupPath,
					"\\UserPrintNumber\\",
					globalVariables.UserName,
					"_",
					this.mv_sReportFileName,
					".txt"
				});
				string directoryName = Path.GetDirectoryName(path);
				File.Delete(path);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				bool append = File.Exists(path);
				using (StreamWriter streamWriter = new StreamWriter(path, append))
				{
					streamWriter.WriteLine(_number);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00024D04 File Offset: 0x00022F04
		private void CleanTemporaryFolders()
		{
			try
			{
				string folderName = Environment.ExpandEnvironmentVariables("%TEMP%");
				this.EmptyFolderContents(folderName);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00024D40 File Offset: 0x00022F40
		private void EmptyFolderContents(string folderName)
		{
			try
			{
				foreach (string path in Directory.GetDirectories(folderName))
				{
					try
					{
						Directory.Delete(path, true);
					}
					catch (Exception value)
					{
						Debug.WriteLine(value);
					}
				}
				foreach (string path2 in Directory.GetFiles(folderName))
				{
					try
					{
						File.Delete(path2);
					}
					catch (Exception value)
					{
						Debug.WriteLine(value);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00024E00 File Offset: 0x00023000
		private void txtCopyPage_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdPrint.Focus();
			}
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00024E2B File Offset: 0x0002302B
		private void txtCopyPage_Validating(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00024E2E File Offset: 0x0002302E
		private void frmPrintPreview_FormClosing(object sender, FormClosingEventArgs e)
		{
			base.Dispose();
			Utility.FreeMemory(this.RptDoc);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00024E44 File Offset: 0x00023044
		private void cmdGetConfig_Click(object sender, EventArgs e)
		{
			this.CauHinh();
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00024E50 File Offset: 0x00023050
		private void SaveDefaultPrinter()
		{
			try
			{
				PropertyLib._MayInProperties.Tenmayincuoicung = Utility.sDbnull(this.cboPrinter.Text);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
			}
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00024EB4 File Offset: 0x000230B4
		private void cboPrinter_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.v_Hasloaded)
				{
					this.SaveDefaultPrinter();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00024EF0 File Offset: 0x000230F0
		private void cmdCalculator_Click(object sender, EventArgs e)
		{
			Utility.OpenProcess("Calc");
		}

		// Token: 0x04000389 RID: 905
		private ReportDocument RptDoc;

		// Token: 0x0400038A RID: 906
		private string errTrinhky = "";

		// Token: 0x0400038B RID: 907
		private bool MustCreate;

		// Token: 0x0400038C RID: 908
		public DataSet dsXML = new DataSet();

		// Token: 0x0400038D RID: 909
		public string RType;

		// Token: 0x0400038E RID: 910
		public bool OE;

		// Token: 0x0400038F RID: 911
		public bool bSetMargin = false;

		// Token: 0x04000390 RID: 912
		public string m_strPropertyFolder = Application.StartupPath + "\\Properties";

		// Token: 0x04000391 RID: 913
		public int TopMargin;

		// Token: 0x04000392 RID: 914
		public int LeftMargin;

		// Token: 0x04000393 RID: 915
		public int BottomMargin;

		// Token: 0x04000394 RID: 916
		public int RightMargin;

		// Token: 0x04000395 RID: 917
		public DataRow ORow;

		// Token: 0x04000396 RID: 918
		public DataRow ERow;

		// Token: 0x04000397 RID: 919
		public int vPageCopy = 1;

		// Token: 0x04000398 RID: 920
		public DateTime NGAY = globalVariables.SysDate;

		// Token: 0x04000399 RID: 921
		public PageMargins margins;

		// Token: 0x0400039A RID: 922
		public bool bCanhLe = false;

		// Token: 0x0400039B RID: 923
		public string mv_sNgayQT = string.Empty;

		// Token: 0x0400039C RID: 924
		private cls_SignInfor mv_oNguoiKy;

		// Token: 0x0400039D RID: 925
		private TextObject mv_oRptText;

		// Token: 0x0400039E RID: 926
		private ParameterField mv_oRptFieldObj;

		// Token: 0x0400039F RID: 927
		private ParameterFields mv_oRptPara;

		// Token: 0x040003A0 RID: 928
		private bool mv_bNgayQToan = false;

		// Token: 0x040003A1 RID: 929
		private bool mv_bSetContent = true;

		// Token: 0x040003A2 RID: 930
		private Logger log;

		// Token: 0x040003A3 RID: 931
		public bool PrintCopy = true;

		// Token: 0x040003A4 RID: 932
		private bool mv_bAdded = false;

		// Token: 0x040003A5 RID: 933
		public bool AutoClose = false;

		// Token: 0x040003A6 RID: 934
		private int printype = 0;

		// Token: 0x040003A7 RID: 935
		private bool v_Hasloaded = false;
	}
}
