namespace VNS.Libs
{
	// Token: 0x02000049 RID: 73
	public partial class frmPrintPreview : global::System.Windows.Forms.Form
	{
		// Token: 0x06000292 RID: 658 RVA: 0x00015A58 File Offset: 0x00013C58
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00015A90 File Offset: 0x00013C90
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.Libs.frmPrintPreview));
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.cmdTrinhKy = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExcel = new global::Janus.Windows.EditControls.UIButton();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.txtCopyPage = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.lblPageCopy = new global::System.Windows.Forms.Label();
			this.cboPrinter = new global::Janus.Windows.EditControls.UIComboBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdCalculator = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.reportTitle1 = new global::VNS.Libs.ReportTitle();
			this.crptViewer = new global::CrystalDecisions.Windows.Forms.CrystalReportViewer();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.cmdTrinhKy.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTrinhKy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTrinhKy.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTrinhKy.Image");
			this.cmdTrinhKy.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdTrinhKy.Location = new global::System.Drawing.Point(546, 6);
			this.cmdTrinhKy.Name = "cmdTrinhKy";
			this.cmdTrinhKy.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdTrinhKy.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdTrinhKy.Size = new global::System.Drawing.Size(36, 25);
			this.cmdTrinhKy.TabIndex = 11;
			this.toolTip1.SetToolTip(this.cmdTrinhKy, "Cập nhật trình ký");
			this.cmdTrinhKy.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdTrinhKy.Click += new global::System.EventHandler(this.cmdTrinhKy_Click_2);
			this.cmdExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExcel.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExcel.Image");
			this.cmdExcel.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExcel.Location = new global::System.Drawing.Point(504, 6);
			this.cmdExcel.Name = "cmdExcel";
			this.cmdExcel.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdExcel.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdExcel.Size = new global::System.Drawing.Size(36, 25);
			this.cmdExcel.TabIndex = 12;
			this.toolTip1.SetToolTip(this.cmdExcel, "Xuất báo cáo ra file Excel");
			this.cmdExcel.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 717);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiStatusBarPanel1.Image");
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Nhấn Ctrl+P hoặc nhấn P để thực hiện in                                                      ";
			uistatusBarPanel.Width = 505;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "                                                                            Nhấn Ctrl+S hoặc nhấn phím S để xuất Excel";
			uistatusBarPanel2.Width = 601;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1018, 23);
			this.uiStatusBar1.TabIndex = 13;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrint.Location = new global::System.Drawing.Point(947, 6);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdPrint.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdPrint.Size = new global::System.Drawing.Size(68, 25);
			this.cmdPrint.TabIndex = 14;
			this.cmdPrint.Text = "In";
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click);
			this.txtCopyPage.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtCopyPage.BackColor = global::System.Drawing.Color.White;
			this.txtCopyPage.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCopyPage.Location = new global::System.Drawing.Point(722, 7);
			this.txtCopyPage.Name = "txtCopyPage";
			this.txtCopyPage.Numeric = true;
			this.txtCopyPage.Size = new global::System.Drawing.Size(40, 23);
			this.txtCopyPage.TabIndex = 0;
			this.txtCopyPage.Text = "1";
			this.txtCopyPage.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtCopyPage.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtCopyPage.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtCopyPage_KeyDown);
			this.txtCopyPage.Validating += new global::System.ComponentModel.CancelEventHandler(this.txtCopyPage_Validating);
			this.lblPageCopy.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblPageCopy.AutoSize = true;
			this.lblPageCopy.BackColor = global::System.Drawing.Color.Transparent;
			this.lblPageCopy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblPageCopy.Location = new global::System.Drawing.Point(636, 11);
			this.lblPageCopy.Name = "lblPageCopy";
			this.lblPageCopy.Size = new global::System.Drawing.Size(71, 15);
			this.lblPageCopy.TabIndex = 15;
			this.lblPageCopy.Text = "Số lượng in";
			this.cboPrinter.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboPrinter.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboPrinter.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboPrinter.Location = new global::System.Drawing.Point(768, 8);
			this.cboPrinter.Name = "cboPrinter";
			this.cboPrinter.Size = new global::System.Drawing.Size(173, 21);
			this.cboPrinter.TabIndex = 17;
			this.cboPrinter.Text = "Máy in";
			this.cboPrinter.SelectedIndexChanged += new global::System.EventHandler(this.cboPrinter_SelectedIndexChanged);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.cmdCalculator.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCalculator.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCalculator.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCalculator.Image");
			this.cmdCalculator.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdCalculator.Location = new global::System.Drawing.Point(588, 6);
			this.cmdCalculator.Name = "cmdCalculator";
			this.cmdCalculator.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdCalculator.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdCalculator.Size = new global::System.Drawing.Size(36, 25);
			this.cmdCalculator.TabIndex = 18;
			this.toolTip1.SetToolTip(this.cmdCalculator, "Máy tính ");
			this.cmdCalculator.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdCalculator.Click += new global::System.EventHandler(this.cmdCalculator_Click);
			this.panel1.Controls.Add(this.reportTitle1);
			this.panel1.Controls.Add(this.cmdExcel);
			this.panel1.Controls.Add(this.cmdCalculator);
			this.panel1.Controls.Add(this.cmdTrinhKy);
			this.panel1.Controls.Add(this.cboPrinter);
			this.panel1.Controls.Add(this.cmdPrint);
			this.panel1.Controls.Add(this.lblPageCopy);
			this.panel1.Controls.Add(this.txtCopyPage);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1018, 35);
			this.panel1.TabIndex = 22;
			this.reportTitle1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.reportTitle1.Location = new global::System.Drawing.Point(0, 2);
			this.reportTitle1.MA_BAOCAO = null;
			this.reportTitle1.Name = "reportTitle1";
			this.reportTitle1.Phimtat = "Phím tắt";
			this.reportTitle1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("reportTitle1.PicImg");
			this.reportTitle1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.reportTitle1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.reportTitle1.showHelp = false;
			this.reportTitle1.Size = new global::System.Drawing.Size(481, 33);
			this.reportTitle1.TabIndex = 21;
			this.reportTitle1.TIEUDE = "TIÊU ĐỀ BÁO CÁO";
			this.reportTitle1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.crptViewer.ActiveViewIndex = -1;
			this.crptViewer.AutoValidate = global::System.Windows.Forms.AutoValidate.Disable;
			this.crptViewer.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.crptViewer.CachedPageNumberPerDoc = 10;
			this.crptViewer.Cursor = global::System.Windows.Forms.Cursors.Default;
			this.crptViewer.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.crptViewer.EnableDrillDown = false;
			this.crptViewer.Location = new global::System.Drawing.Point(0, 35);
			this.crptViewer.Name = "crptViewer";
			this.crptViewer.SelectionFormula = "";
			this.crptViewer.ShowCloseButton = false;
			this.crptViewer.ShowCopyButton = false;
			this.crptViewer.ShowGroupTreeButton = false;
			this.crptViewer.ShowParameterPanelButton = false;
			this.crptViewer.ShowPrintButton = false;
			this.crptViewer.ShowRefreshButton = false;
			this.crptViewer.Size = new global::System.Drawing.Size(1018, 682);
			this.crptViewer.TabIndex = 23;
			this.crptViewer.ToolPanelView = 0;
			this.crptViewer.ViewTimeSelectionFormula = "";
			base.AcceptButton = this.cmdPrint;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1018, 740);
			base.Controls.Add(this.crptViewer);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.uiStatusBar1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.Name = "frmPrintPreview";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Xem trước khi in";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.frmPrintPreview_FormClosing);
			base.Load += new global::System.EventHandler(this.frmPrintPreview_Load_1);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000100 RID: 256
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000101 RID: 257
		private global::Janus.Windows.EditControls.UIButton cmdTrinhKy;

		// Token: 0x04000102 RID: 258
		private global::Janus.Windows.EditControls.UIButton cmdExcel;

		// Token: 0x04000103 RID: 259
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04000104 RID: 260
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04000105 RID: 261
		private global::System.Windows.Forms.Label lblPageCopy;

		// Token: 0x04000106 RID: 262
		private global::Janus.Windows.EditControls.UIComboBox cboPrinter;

		// Token: 0x04000107 RID: 263
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000108 RID: 264
		private global::Janus.Windows.EditControls.UIButton cmdCalculator;

		// Token: 0x04000109 RID: 265
		public global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtCopyPage;

		// Token: 0x0400010A RID: 266
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400010B RID: 267
		private global::VNS.Libs.ReportTitle reportTitle1;

		// Token: 0x0400010C RID: 268
		public global::CrystalDecisions.Windows.Forms.CrystalReportViewer crptViewer;
	}
}
