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
using VMS.LIS.CommonLibrary;
using VMS.LIS.Model;

namespace VNS.Libs
{
	// Token: 0x02000049 RID: 73
	public partial class frmPrintPreview : Form
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000268 RID: 616 RVA: 0x000143F4 File Offset: 0x000125F4
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0001440B File Offset: 0x0001260B
		public string mv_sReportFileName { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00014414 File Offset: 0x00012614
		// (set) Token: 0x0600026B RID: 619 RVA: 0x0001442B File Offset: 0x0001262B
		public string mv_sReportCode { get; set; }

		// Token: 0x0600026C RID: 620 RVA: 0x00014434 File Offset: 0x00012634
		public frmPrintPreview(string FormTitle, ReportDocument RptDoc, bool pv_bSetContent, bool pv_bDisplayPrintButton)
		{
			this.InitializeComponent();
			this.log = LogManager.GetCurrentClassLogger();
			this.Text = FormTitle;
			this.RptDoc = RptDoc;
			this.cmdTrinhKy.Visible = pv_bSetContent;
			this.mv_bSetContent = pv_bSetContent;
			this.crptViewer.ShowRefreshButton = false;
			this.crptViewer.ShowPrintButton = pv_bDisplayPrintButton;
			this.txtCopyPage.LostFocus += this.txtSoCopyPage_LostFocus;
			this.InitializeEvents();
			this.CauHinh();
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00014550 File Offset: 0x00012750
		public int getPrintNumber
		{
			get
			{
				return Utility.Int32Dbnull(this.txtCopyPage.Text, 1);
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00014578 File Offset: 0x00012778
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

		// Token: 0x0600026F RID: 623 RVA: 0x0001463C File Offset: 0x0001283C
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

		// Token: 0x06000270 RID: 624 RVA: 0x00014714 File Offset: 0x00012914
		private void CauHinh()
		{
			this.LoadLaserPrinters();
			this.v_Hasloaded = true;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00014725 File Offset: 0x00012925
		private void txtSoCopyPage_LostFocus(object sender, EventArgs eventArgs)
		{
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00014728 File Offset: 0x00012928
		public frmPrintPreview()
		{
			this.InitializeComponent();
			this.cmdTrinhKy.Visible = false;
			this.crptViewer.ShowRefreshButton = true;
			this.InitializeEvents();
		}

		// Token: 0x06000273 RID: 627 RVA: 0x000147F4 File Offset: 0x000129F4
		private void InitializeEvents()
		{
			this.cmdTrinhKy.Click += this.cmdTrinhKy_Click;
			this.cmdExcel.Click += this.cmdExcel_Click;
			base.Load += this.frmPrintPreview_Load;
			base.KeyDown += this.frmPrintPreview_KeyDown;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00014858 File Offset: 0x00012A58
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

		// Token: 0x06000275 RID: 629 RVA: 0x00014904 File Offset: 0x00012B04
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

		// Token: 0x06000276 RID: 630 RVA: 0x00014980 File Offset: 0x00012B80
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
						GlobalVariables.UserName,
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
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00014B64 File Offset: 0x00012D64
		private void LoadPrintNumberByUserName()
		{
			try
			{
				string text = string.Concat(new string[]
				{
					Application.StartupPath,
					"\\UserPrintNumber\\",
					GlobalVariables.UserName,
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

		// Token: 0x06000278 RID: 632 RVA: 0x00014C20 File Offset: 0x00012E20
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

		// Token: 0x06000279 RID: 633 RVA: 0x00014CAC File Offset: 0x00012EAC
		public void Hide_Control()
		{
			this.cmdTrinhKy.Visible = false;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00014CBC File Offset: 0x00012EBC
		private void cmdTrinhKy_Click(object sender, EventArgs e)
		{
			this.addTrinhKy_OnButtonClick();
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00014CC8 File Offset: 0x00012EC8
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
						Utility.SetParameterValue(this.RptDoc, "txtTrinhky", "");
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

		// Token: 0x0600027C RID: 636 RVA: 0x00014DF4 File Offset: 0x00012FF4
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

		// Token: 0x0600027D RID: 637 RVA: 0x00014FA0 File Offset: 0x000131A0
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
							text = text.Replace("&NHANVIEN", Utility.GetRtfUnicodeEscapedString(GlobalVariables.gv_strTenNhanvien));
							text = text.Replace("&NGAYIN", Utility.GetRtfUnicodeEscapedString(Utility.FormatDateTimeWithLocation(GlobalVariables.SysDate, GlobalVariables.gv_strDiadiem)));
							text = text.Replace("&NGUOIIN", Utility.GetRtfUnicodeEscapedString(GlobalVariables.gv_strTenNhanvien));
							text = text.Replace("&NGAY", Strings.Right("0" + this.NGAY.Day.ToString(), 2)).Replace("&THANG", Strings.Right("0" + this.NGAY.Month.ToString(), 2)).Replace("&NAM", this.NGAY.Year.ToString());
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

		// Token: 0x0600027E RID: 638 RVA: 0x00015188 File Offset: 0x00013388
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

		// Token: 0x0600027F RID: 639 RVA: 0x00015254 File Offset: 0x00013454
		private void SetParamAgain()
		{
			if (this.mv_oNguoiKy != null)
			{
				string text = this.mv_oNguoiKy.mv_NOI_DUNG;
				text = text.Replace("&DIADIEM", Utility.GetRtfUnicodeEscapedString(Utility.Laygiatrithamsohethong("DIA_DIEM", "Địa điểm", false)));
				text = text.Replace("&NHANVIEN", Utility.GetRtfUnicodeEscapedString(GlobalVariables.gv_strTenNhanvien));
				text = text.Replace("&NGAYIN", Utility.GetRtfUnicodeEscapedString(Utility.FormatDateTimeWithLocation(GlobalVariables.SysDate, GlobalVariables.gv_strDiadiem)));
				text = text.Replace("&NGUOIIN", Utility.GetRtfUnicodeEscapedString(GlobalVariables.gv_strTenNhanvien));
				text = text.Replace("&NGAY", Strings.Right("0" + this.NGAY.Day.ToString(), 2)).Replace("&THANG", Strings.Right("0" + this.NGAY.Month.ToString(), 2)).Replace("&NAM", this.NGAY.Year.ToString());
				Utility.SetParameterValueNoCheckExists(this.RptDoc, "txtTrinhky", text);
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00015378 File Offset: 0x00013578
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

		// Token: 0x06000281 RID: 641 RVA: 0x0001540E File Offset: 0x0001360E
		private void crptViewer_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00015414 File Offset: 0x00013614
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

		// Token: 0x06000283 RID: 643 RVA: 0x000154F8 File Offset: 0x000136F8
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

		// Token: 0x06000284 RID: 644 RVA: 0x000155BC File Offset: 0x000137BC
		private void cmdTrinhKy_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000285 RID: 645 RVA: 0x000155BF File Offset: 0x000137BF
		private void frmPrintPreview_Load_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000286 RID: 646 RVA: 0x000155C2 File Offset: 0x000137C2
		private void cmdTrinhKy_Click_2(object sender, EventArgs e)
		{
		}

		// Token: 0x06000287 RID: 647 RVA: 0x000155C8 File Offset: 0x000137C8
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtCopyPage.Text) <= 0)
				{
					this.txtCopyPage.Focus();
					this.txtCopyPage.SelectAll();
					this.txtCopyPage.Text = "1";
				}
				else
				{
					new Update(SysReport.Schema).Set(SysReport.Columns.PrintNumber).EqualTo(Utility.Int32Dbnull(this.txtCopyPage.Text, 1)).Where(SysReport.Columns.MaBaocao).IsEqualTo(this.mv_sReportCode).Execute();
					this.WritePrintNumber(this.txtCopyPage.Text);
					if (this.cboPrinter.SelectedIndex > -1)
					{
						this.RptDoc.PrintOptions.PrinterName = this.cboPrinter.Text;
						this.RptDoc.PrintToPrinter(Utility.Int32Dbnull(this.txtCopyPage.Text, 1), true, 0, 0);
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
						base.Close();
					}
					else
					{
						Utility.ShowMsg("Bạn cần chọn máy in", "Thông báo");
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x000157A0 File Offset: 0x000139A0
		private void WritePrintNumber(string _number)
		{
			try
			{
				string path = string.Concat(new string[]
				{
					Application.StartupPath,
					"\\UserPrintNumber\\",
					GlobalVariables.UserName,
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

		// Token: 0x06000289 RID: 649 RVA: 0x00015878 File Offset: 0x00013A78
		private void CleanTemporaryFolders()
		{
			try
			{
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x000158A0 File Offset: 0x00013AA0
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

		// Token: 0x0600028B RID: 651 RVA: 0x00015960 File Offset: 0x00013B60
		private void txtCopyPage_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdPrint.Focus();
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0001598B File Offset: 0x00013B8B
		private void txtCopyPage_Validating(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0001598E File Offset: 0x00013B8E
		private void frmPrintPreview_FormClosing(object sender, FormClosingEventArgs e)
		{
			Utility.FreeMemory(this.RptDoc);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0001599D File Offset: 0x00013B9D
		private void cmdGetConfig_Click(object sender, EventArgs e)
		{
			this.CauHinh();
		}

		// Token: 0x0600028F RID: 655 RVA: 0x000159A8 File Offset: 0x00013BA8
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

		// Token: 0x06000290 RID: 656 RVA: 0x00015A0C File Offset: 0x00013C0C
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

		// Token: 0x06000291 RID: 657 RVA: 0x00015A48 File Offset: 0x00013C48
		private void cmdCalculator_Click(object sender, EventArgs e)
		{
			Utility.OpenProcess("Calc");
		}

		// Token: 0x040000E1 RID: 225
		private ReportDocument RptDoc;

		// Token: 0x040000E2 RID: 226
		private string errTrinhky = "";

		// Token: 0x040000E3 RID: 227
		private bool MustCreate;

		// Token: 0x040000E4 RID: 228
		public DataSet dsXML = new DataSet();

		// Token: 0x040000E5 RID: 229
		public string RType;

		// Token: 0x040000E6 RID: 230
		public bool OE;

		// Token: 0x040000E7 RID: 231
		public bool bSetMargin = false;

		// Token: 0x040000E8 RID: 232
		public string m_strPropertyFolder = Application.StartupPath + "\\Properties";

		// Token: 0x040000E9 RID: 233
		public int TopMargin;

		// Token: 0x040000EA RID: 234
		public int LeftMargin;

		// Token: 0x040000EB RID: 235
		public int BottomMargin;

		// Token: 0x040000EC RID: 236
		public int RightMargin;

		// Token: 0x040000ED RID: 237
		public DataRow ORow;

		// Token: 0x040000EE RID: 238
		public DataRow ERow;

		// Token: 0x040000EF RID: 239
		public int vPageCopy = 1;

		// Token: 0x040000F0 RID: 240
		public DateTime NGAY = GlobalVariables.SysDate;

		// Token: 0x040000F1 RID: 241
		public PageMargins margins;

		// Token: 0x040000F2 RID: 242
		public bool bCanhLe = false;

		// Token: 0x040000F3 RID: 243
		public string mv_sNgayQT = string.Empty;

		// Token: 0x040000F4 RID: 244
		private cls_SignInfor mv_oNguoiKy;

		// Token: 0x040000F5 RID: 245
		private TextObject mv_oRptText;

		// Token: 0x040000F6 RID: 246
		private ParameterField mv_oRptFieldObj;

		// Token: 0x040000F7 RID: 247
		private ParameterFields mv_oRptPara;

		// Token: 0x040000F8 RID: 248
		private bool mv_bNgayQToan = false;

		// Token: 0x040000F9 RID: 249
		private bool mv_bSetContent = true;

		// Token: 0x040000FA RID: 250
		private Logger log;

		// Token: 0x040000FB RID: 251
		public bool PrintCopy = true;

		// Token: 0x040000FC RID: 252
		private bool mv_bAdded = false;

		// Token: 0x040000FD RID: 253
		public bool AutoClose = false;

		// Token: 0x040000FE RID: 254
		private int printype = 0;

		// Token: 0x040000FF RID: 255
		private bool v_Hasloaded = false;
	}
}
