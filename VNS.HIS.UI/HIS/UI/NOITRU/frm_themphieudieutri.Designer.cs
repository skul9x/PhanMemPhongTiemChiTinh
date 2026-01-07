namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000DF RID: 223
	public partial class frm_themphieudieutri : global::System.Windows.Forms.Form
	{
		// Token: 0x060014C1 RID: 5313 RVA: 0x00293C58 File Offset: 0x00291E58
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x00293C90 File Offset: 0x00291E90
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_themphieudieutri));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.grpThongTinDieuTri = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cboBacSy = new global::Janus.Windows.EditControls.UIComboBox();
			this.cboKhoaNoiTru = new global::Janus.Windows.EditControls.UIComboBox();
			this.dtGioLapPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtDieuduongtheodoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBstheodoi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkPhieuBoSung = new global::Janus.Windows.EditControls.UICheckBox();
			this.dtNgayLapPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtTreat_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinDieuTri).BeginInit();
			this.grpThongTinDieuTri.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.grpThongTinDieuTri, "grpThongTinDieuTri");
			this.grpThongTinDieuTri.Controls.Add(this.cboBacSy);
			this.grpThongTinDieuTri.Controls.Add(this.cboKhoaNoiTru);
			this.grpThongTinDieuTri.Controls.Add(this.dtGioLapPhieu);
			this.grpThongTinDieuTri.Controls.Add(this.txtDieuduongtheodoi);
			this.grpThongTinDieuTri.Controls.Add(this.txtBstheodoi);
			this.grpThongTinDieuTri.Controls.Add(this.chkPhieuBoSung);
			this.grpThongTinDieuTri.Controls.Add(this.dtNgayLapPhieu);
			this.grpThongTinDieuTri.Controls.Add(this.lblMsg);
			this.grpThongTinDieuTri.Controls.Add(this.label7);
			this.grpThongTinDieuTri.Controls.Add(this.label6);
			this.grpThongTinDieuTri.Controls.Add(this.label5);
			this.grpThongTinDieuTri.Controls.Add(this.label4);
			this.grpThongTinDieuTri.Controls.Add(this.label3);
			this.grpThongTinDieuTri.Controls.Add(this.label2);
			this.grpThongTinDieuTri.Controls.Add(this.label1);
			this.grpThongTinDieuTri.Controls.Add(this.txtTreat_ID);
			this.grpThongTinDieuTri.Name = "grpThongTinDieuTri";
			this.grpThongTinDieuTri.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.cboBacSy.BorderStyle = global::Janus.Windows.UI.BorderStyle.Flat;
			this.cboBacSy.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			componentResourceManager.ApplyResources(this.cboBacSy, "cboBacSy");
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			componentResourceManager.ApplyResources(uicomboBoxItem, "uiComboBoxItem1");
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			componentResourceManager.ApplyResources(uicomboBoxItem2, "uiComboBoxItem2");
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			componentResourceManager.ApplyResources(uicomboBoxItem3, "uiComboBoxItem3");
			this.cboBacSy.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboBacSy.Name = "cboBacSy";
			this.cboBacSy.TabStop = false;
			this.cboBacSy.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cboKhoaNoiTru.BorderStyle = global::Janus.Windows.UI.BorderStyle.Flat;
			this.cboKhoaNoiTru.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			componentResourceManager.ApplyResources(this.cboKhoaNoiTru, "cboKhoaNoiTru");
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			componentResourceManager.ApplyResources(uicomboBoxItem4, "uiComboBoxItem4");
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			componentResourceManager.ApplyResources(uicomboBoxItem5, "uiComboBoxItem5");
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			componentResourceManager.ApplyResources(uicomboBoxItem6, "uiComboBoxItem6");
			this.cboKhoaNoiTru.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem4,
				uicomboBoxItem5,
				uicomboBoxItem6
			});
			this.cboKhoaNoiTru.Name = "cboKhoaNoiTru";
			this.cboKhoaNoiTru.TabStop = false;
			this.cboKhoaNoiTru.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			componentResourceManager.ApplyResources(this.dtGioLapPhieu, "dtGioLapPhieu");
			this.dtGioLapPhieu.DropDownCalendar.Name = "";
			this.dtGioLapPhieu.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtGioLapPhieu.Name = "dtGioLapPhieu";
			this.dtGioLapPhieu.ShowUpDown = true;
			this.dtGioLapPhieu.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			componentResourceManager.ApplyResources(this.txtDieuduongtheodoi, "txtDieuduongtheodoi");
			this.txtDieuduongtheodoi.Multiline = true;
			this.txtDieuduongtheodoi.Name = "txtDieuduongtheodoi";
			this.txtDieuduongtheodoi.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.txtDieuduongtheodoi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			componentResourceManager.ApplyResources(this.txtBstheodoi, "txtBstheodoi");
			this.txtBstheodoi.Multiline = true;
			this.txtBstheodoi.Name = "txtBstheodoi";
			this.txtBstheodoi.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.txtBstheodoi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			componentResourceManager.ApplyResources(this.chkPhieuBoSung, "chkPhieuBoSung");
			this.chkPhieuBoSung.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.chkPhieuBoSung.Name = "chkPhieuBoSung";
			componentResourceManager.ApplyResources(this.dtNgayLapPhieu, "dtNgayLapPhieu");
			this.dtNgayLapPhieu.DropDownCalendar.Name = "";
			this.dtNgayLapPhieu.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayLapPhieu.Name = "dtNgayLapPhieu";
			this.dtNgayLapPhieu.ShowUpDown = true;
			this.dtNgayLapPhieu.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.lblMsg.BackColor = global::System.Drawing.SystemColors.Control;
			componentResourceManager.ApplyResources(this.lblMsg, "lblMsg");
			this.lblMsg.ForeColor = global::System.Drawing.Color.Black;
			this.lblMsg.Name = "lblMsg";
			componentResourceManager.ApplyResources(this.label7, "label7");
			this.label7.Name = "label7";
			componentResourceManager.ApplyResources(this.label6, "label6");
			this.label6.Name = "label6";
			componentResourceManager.ApplyResources(this.label5, "label5");
			this.label5.Name = "label5";
			componentResourceManager.ApplyResources(this.label4, "label4");
			this.label4.Name = "label4";
			componentResourceManager.ApplyResources(this.label3, "label3");
			this.label3.Name = "label3";
			componentResourceManager.ApplyResources(this.label2, "label2");
			this.label2.Name = "label2";
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			componentResourceManager.ApplyResources(this.txtTreat_ID, "txtTreat_ID");
			this.txtTreat_ID.Name = "txtTreat_ID";
			this.txtTreat_ID.ReadOnly = true;
			this.txtTreat_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			componentResourceManager.ApplyResources(this.uiStatusBar1, "uiStatusBar1");
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			componentResourceManager.ApplyResources(uistatusBarPanel, "uiStatusBarPanel1");
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			componentResourceManager.ApplyResources(uistatusBarPanel2, "uiStatusBarPanel2");
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2
			});
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			componentResourceManager.ApplyResources(this.cmdSave, "cmdSave");
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			componentResourceManager.ApplyResources(this.cmdExit, "cmdExit");
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			componentResourceManager.ApplyResources(this, "$this");
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.uiStatusBar1);
			base.Controls.Add(this.grpThongTinDieuTri);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themphieudieutri";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.Load += new global::System.EventHandler(this.frm_themphieudieutri_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_themphieudieutri_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinDieuTri).EndInit();
			this.grpThongTinDieuTri.ResumeLayout(false);
			this.grpThongTinDieuTri.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04002354 RID: 9044
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002355 RID: 9045
		private global::Janus.Windows.EditControls.UIGroupBox grpThongTinDieuTri;

		// Token: 0x04002356 RID: 9046
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04002357 RID: 9047
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04002358 RID: 9048
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002359 RID: 9049
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400235A RID: 9050
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400235B RID: 9051
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400235C RID: 9052
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400235D RID: 9053
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400235E RID: 9054
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400235F RID: 9055
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002360 RID: 9056
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtTreat_ID;

		// Token: 0x04002361 RID: 9057
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04002362 RID: 9058
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayLapPhieu;

		// Token: 0x04002363 RID: 9059
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002364 RID: 9060
		private global::Janus.Windows.EditControls.UICheckBox chkPhieuBoSung;

		// Token: 0x04002365 RID: 9061
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtDieuduongtheodoi;

		// Token: 0x04002366 RID: 9062
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtBstheodoi;

		// Token: 0x04002367 RID: 9063
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtGioLapPhieu;

		// Token: 0x04002368 RID: 9064
		private global::Janus.Windows.EditControls.UIComboBox cboBacSy;

		// Token: 0x04002369 RID: 9065
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaNoiTru;
	}
}
