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
using NLog;
using VNS.Properties;

namespace VNS.Libs
{
	// Token: 0x02000068 RID: 104
	public partial class frmPrintPreview : Form
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0001A034 File Offset: 0x00018234
		// (set) Token: 0x060002CE RID: 718 RVA: 0x0001A04B File Offset: 0x0001824B
		public string crptTrinhKyName { get; set; }

		// Token: 0x060002CF RID: 719 RVA: 0x0001A054 File Offset: 0x00018254
		public frmPrintPreview(string FormTitle, ReportDocument RptDoc, bool pv_bSetContent, bool pv_bDisplayPrintButton)
		{
			this.InitializeComponent();
			this.log = LogManager.GetCurrentClassLogger();
			Utility.loadIconToForm(this);
			this.Text = FormTitle;
			this.RptDoc = RptDoc;
			this.crptViewer.ReportSource = this.RptDoc;
			this.cmdTrinhKy.Visible = pv_bSetContent;
			this.mv_bSetContent = pv_bSetContent;
			this.crptViewer.ShowRefreshButton = false;
			this.crptViewer.ShowPrintButton = pv_bDisplayPrintButton;
			this.txtCopyPage.LostFocus += this.txtSoCopyPage_LostFocus;
			this.InitializeEvents();
			this.CauHinh();
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0001A178 File Offset: 0x00018378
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

		// Token: 0x060002D1 RID: 721 RVA: 0x0001A23C File Offset: 0x0001843C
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

		// Token: 0x060002D2 RID: 722 RVA: 0x0001A314 File Offset: 0x00018514
		private void CauHinh()
		{
			this.LoadLaserPrinters();
			this.v_Hasloaded = true;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0001A325 File Offset: 0x00018525
		private void txtSoCopyPage_LostFocus(object sender, EventArgs eventArgs)
		{
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0001A328 File Offset: 0x00018528
		public frmPrintPreview()
		{
			this.InitializeComponent();
			this.cmdTrinhKy.Visible = false;
			this.crptViewer.ShowRefreshButton = true;
			this.InitializeEvents();
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0001A3E4 File Offset: 0x000185E4
		private void InitializeEvents()
		{
			this.cmdTrinhKy.Click += this.cmdTrinhKy_Click;
			this.cmdExcel.Click += this.cmdExcel_Click;
			base.Load += this.frmPrintPreview_Load;
			base.KeyDown += this.frmPrintPreview_KeyDown;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0001A448 File Offset: 0x00018648
		private void frmPrintPreview_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.KeyCode == Keys.P || (e.Modifiers == Keys.Control && e.KeyCode == Keys.P))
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

		// Token: 0x060002D7 RID: 727 RVA: 0x0001A500 File Offset: 0x00018700
		private void frmPrintPreview_Load(object sender, EventArgs e)
		{
			try
			{
				this.addTrinhKy_OnFormLoad();
			}
			catch (Exception ex)
			{
			}
			this.txtCopyPage.Text = "1";
			this.txtCopyPage.Focus();
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0001A54C File Offset: 0x0001874C
		public void Hide_Control()
		{
			this.cmdTrinhKy.Visible = false;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0001A55C File Offset: 0x0001875C
		private void cmdTrinhKy_Click(object sender, EventArgs e)
		{
			this.addTrinhKy_OnButtonClick();
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0001A568 File Offset: 0x00018768
		public void addTrinhKy_OnFormLoad()
		{
			try
			{
				this.mv_oRptDoc = this.RptDoc;
				this.mv_oViewDoc = this.crptViewer;
				this.mv_oRptFieldObj = this.GetTrinhky(this.RptDoc.ParameterFields);
				if (this.mv_oRptFieldObj != null)
				{
					this.mv_oNguoiKy = new cls_SignInfor(string.IsNullOrEmpty(this.crptTrinhKyName) ? this.mv_oRptDoc.ToString() : this.crptTrinhKyName, "");
					if (this.mv_oNguoiKy._TonTai)
					{
						this.SetParamAgain(this.RptDoc.ParameterFields);
					}
					else
					{
						this.SetParamAgain(this.RptDoc.ParameterFields);
						if (string.IsNullOrEmpty(this.crptTrinhKyName))
						{
							this.mv_oNguoiKy = new cls_SignInfor(this.mv_oRptFieldObj, "", this.RptDoc.ToString(), "");
						}
						else
						{
							this.mv_oNguoiKy = new cls_SignInfor(this.mv_oRptFieldObj, "", this.crptTrinhKyName, "");
						}
					}
					this.mv_oViewDoc.ReportSource = this.RptDoc;
				}
			}
			catch (Exception argument)
			{
				this.mv_oRptText = null;
				this.log.Error<Exception>("Loi trong qua trinh load thong tin trih ky={0}", argument);
				this.cmdTrinhKy.Visible = false;
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0001A6E4 File Offset: 0x000188E4
		public void addTrinhKy_OnButtonClick()
		{
			if (this.mv_oRptFieldObj != null)
			{
				try
				{
					frm_SignInfor frm_SignInfor = new frm_SignInfor();
					frm_SignInfor.txtBaoCao.Text = this.mv_oNguoiKy.mv_TEN_BIEUBC;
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
						this.SetParamAgain(this.RptDoc.ParameterFields);
						this.mv_oViewDoc.ReportSource = this.RptDoc;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0001A850 File Offset: 0x00018A50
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
							this.RptDoc.SetParameterValue(p[i].ParameterFieldName, this.mv_oNguoiKy.mv_NOI_DUNG.Replace("&NHANVIEN", globalVariables.gv_strTenNhanvien));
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
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0001A92C File Offset: 0x00018B2C
		private ParameterField GetTrinhky(ParameterFields p)
		{
			ParameterField result;
			try
			{
				ParameterFields parameterFields = new ParameterFields();
				for (int i = 0; i <= p.Count - 1; i++)
				{
					if (p[i].ParameterFieldName.ToUpper() == "txtTrinhky".ToUpper())
					{
						return p[i];
					}
				}
				result = null;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0001A9B0 File Offset: 0x00018BB0
		private void SetParamAgain(ParameterFields p)
		{
			try
			{
				for (int i = 0; i <= p.Count - 1; i++)
				{
					if (p[i].ParameterFieldName.ToUpper() == "txtTrinhky".ToUpper())
					{
						if (this.mv_bSetContent)
						{
							this.RptDoc.SetParameterValue(p[i].ParameterFieldName, this.mv_oNguoiKy.mv_NOI_DUNG.Replace("&NHANVIEN", globalVariables.gv_strTenNhanvien));
						}
						else
						{
							this.RptDoc.SetParameterValue(p[i].ParameterFieldName, "");
						}
					}
					else if (!(p[i].ParameterFieldName.ToUpper() == "TXTNGAYQT"))
					{
						if (p[i].CurrentValues.Count > 0)
						{
							this.RptDoc.SetParameterValue(p[i].ParameterFieldName, ((ParameterDiscreteValue)p[i].CurrentValues[0]).Value);
						}
						else
						{
							this.RptDoc.SetParameterValue(p[i].ParameterFieldName, this.getDefaultValue(p[i].ParameterValueType));
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0001AB3C File Offset: 0x00018D3C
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

		// Token: 0x060002E0 RID: 736 RVA: 0x0001ABD2 File Offset: 0x00018DD2
		private void crptViewer_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0001ABD8 File Offset: 0x00018DD8
		private void cmdExcel_Click(object sender, EventArgs e)
		{
			try
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Title = "VietBaJC-->Save to Excel file";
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

		// Token: 0x060002E2 RID: 738 RVA: 0x0001ACBC File Offset: 0x00018EBC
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

		// Token: 0x060002E3 RID: 739 RVA: 0x0001AD80 File Offset: 0x00018F80
		private void cmdTrinhKy_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0001AD83 File Offset: 0x00018F83
		private void frmPrintPreview_Load_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0001AD86 File Offset: 0x00018F86
		private void cmdTrinhKy_Click_2(object sender, EventArgs e)
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0001AD8C File Offset: 0x00018F8C
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtCopyPage.Text) <= 0)
				{
					Utility.ShowMsg("Số lượng bản in phải>=1", "Thông báo", MessageBoxIcon.Exclamation);
					this.txtCopyPage.Focus();
					this.txtCopyPage.SelectAll();
					this.txtCopyPage.Text = "1";
				}
				else if (this.cboPrinter.SelectedIndex > -1)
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
			catch (Exception)
			{
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0001AF18 File Offset: 0x00019118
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

		// Token: 0x060002E8 RID: 744 RVA: 0x0001AF54 File Offset: 0x00019154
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

		// Token: 0x060002E9 RID: 745 RVA: 0x0001B014 File Offset: 0x00019214
		private void txtCopyPage_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdPrint.Focus();
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0001B03F File Offset: 0x0001923F
		private void txtCopyPage_Validating(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0001B044 File Offset: 0x00019244
		private void frmPrintPreview_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0001B06C File Offset: 0x0001926C
		private void cmdGetConfig_Click(object sender, EventArgs e)
		{
			this.CauHinh();
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0001B078 File Offset: 0x00019278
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

		// Token: 0x060002EE RID: 750 RVA: 0x0001B0DC File Offset: 0x000192DC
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

		// Token: 0x060002EF RID: 751 RVA: 0x0001B118 File Offset: 0x00019318
		private void cmdCalculator_Click(object sender, EventArgs e)
		{
			Utility.OpenProcess("Calc");
		}

		// Token: 0x0400017B RID: 379
		private ReportDocument RptDoc;

		// Token: 0x0400017C RID: 380
		private bool MustCreate;

		// Token: 0x0400017D RID: 381
		public DataSet dsXML = new DataSet();

		// Token: 0x0400017E RID: 382
		public string RType;

		// Token: 0x0400017F RID: 383
		public bool OE;

		// Token: 0x04000180 RID: 384
		public bool bSetMargin = false;

		// Token: 0x04000181 RID: 385
		public string m_strPropertyFolder = Application.StartupPath + "\\Properties";

		// Token: 0x04000182 RID: 386
		public int TopMargin;

		// Token: 0x04000183 RID: 387
		public int LeftMargin;

		// Token: 0x04000184 RID: 388
		public int BottomMargin;

		// Token: 0x04000185 RID: 389
		public int RightMargin;

		// Token: 0x04000186 RID: 390
		public DataRow ORow;

		// Token: 0x04000187 RID: 391
		public DataRow ERow;

		// Token: 0x04000188 RID: 392
		public int vPageCopy = 1;

		// Token: 0x04000189 RID: 393
		public DateTime NGAY = globalVariables.SysDate;

		// Token: 0x0400018A RID: 394
		public PageMargins margins;

		// Token: 0x0400018B RID: 395
		public bool bCanhLe = false;

		// Token: 0x0400018C RID: 396
		public string mv_sNgayQT = string.Empty;

		// Token: 0x0400018D RID: 397
		private cls_SignInfor mv_oNguoiKy;

		// Token: 0x0400018E RID: 398
		private TextObject mv_oRptText;

		// Token: 0x0400018F RID: 399
		private ParameterField mv_oRptFieldObj;

		// Token: 0x04000190 RID: 400
		private ReportDocument mv_oRptDoc;

		// Token: 0x04000191 RID: 401
		private CrystalReportViewer mv_oViewDoc;

		// Token: 0x04000192 RID: 402
		private ParameterFields mv_oRptPara;

		// Token: 0x04000193 RID: 403
		private bool mv_bNgayQToan = false;

		// Token: 0x04000194 RID: 404
		private bool mv_bSetContent = true;

		// Token: 0x04000195 RID: 405
		private Logger log;

		// Token: 0x04000196 RID: 406
		public bool PrintCopy = false;

		// Token: 0x04000197 RID: 407
		private bool mv_bAdded = false;

		// Token: 0x04000198 RID: 408
		private int printype = 0;

		// Token: 0x04000199 RID: 409
		private bool v_Hasloaded = false;
	}
}
