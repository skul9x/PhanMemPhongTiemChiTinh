namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200007E RID: 126
	public partial class DMUC_DCHUNG : global::System.Windows.Forms.Form
	{
		// Token: 0x060008B3 RID: 2227 RVA: 0x0011FA08 File Offset: 0x0011DC08
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0011FA40 File Offset: 0x0011DC40
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.DMUC_DCHUNG));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.pnlTOP = new global::System.Windows.Forms.Panel();
			this.ribbonStatusBar1 = new global::Janus.Windows.Ribbon.RibbonStatusBar();
			this.labelCommand1 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand2 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand3 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand4 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand5 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand6 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.pnlBottom = new global::System.Windows.Forms.Panel();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdCancel = new global::Janus.Windows.EditControls.UIButton();
			this.cmdUpdate = new global::Janus.Windows.EditControls.UIButton();
			this.cmdNew = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.pnlView = new global::System.Windows.Forms.Panel();
			this.uiTab1 = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.txtTen = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtMa = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.chkDefault = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkAutoNew = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtMotathem = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.txtViettat = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblViettat = new global::System.Windows.Forms.Label();
			this.chkTrangthai = new global::Janus.Windows.EditControls.UICheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtSTT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblTen = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuInsert = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuUpdate = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuDelete = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuPrint = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuRefresh = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pnlBottom.SuspendLayout();
			this.pnlView.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).BeginInit();
			this.uiTab1.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.pnlTOP.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlTOP.Location = new global::System.Drawing.Point(0, 0);
			this.pnlTOP.Name = "pnlTOP";
			this.pnlTOP.Size = new global::System.Drawing.Size(784, 0);
			this.pnlTOP.TabIndex = 0;
			this.ribbonStatusBar1.ImageSize = new global::System.Drawing.Size(16, 16);
			this.ribbonStatusBar1.LeftPanelCommands.AddRange(new global::Janus.Windows.Ribbon.CommandBase[]
			{
				this.labelCommand1,
				this.labelCommand2,
				this.labelCommand3,
				this.labelCommand4,
				this.labelCommand5,
				this.labelCommand6
			});
			this.ribbonStatusBar1.Location = new global::System.Drawing.Point(0, 539);
			this.ribbonStatusBar1.Name = "ribbonStatusBar1";
			this.ribbonStatusBar1.Office2007ColorScheme = global::Janus.Windows.Ribbon.Office2007ColorScheme.Custom;
			this.ribbonStatusBar1.Office2007CustomColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.ribbonStatusBar1.ShowToolTips = false;
			this.ribbonStatusBar1.Size = new global::System.Drawing.Size(784, 23);
			this.ribbonStatusBar1.SuperTipComponent.AutoPopDelay = 2000;
			this.ribbonStatusBar1.SuperTipComponent.ImageList = null;
			this.ribbonStatusBar1.TabIndex = 1;
			this.ribbonStatusBar1.Text = "ribbonStatusBar1";
			this.ribbonStatusBar1.UseCompatibleTextRendering = false;
			this.labelCommand1.Key = "labelCommand1";
			this.labelCommand1.Name = "labelCommand1";
			this.labelCommand1.Text = "Thêm mới(Ctrl+N)";
			this.labelCommand2.Key = "labelCommand2";
			this.labelCommand2.Name = "labelCommand2";
			this.labelCommand2.Text = "Cập nhật(Ctrl+E)";
			this.labelCommand3.Key = "labelCommand3";
			this.labelCommand3.Name = "labelCommand3";
			this.labelCommand3.Text = "Xóa(Ctrl+D)";
			this.labelCommand4.Key = "labelCommand4";
			this.labelCommand4.Name = "labelCommand4";
			this.labelCommand4.Text = "Ghi(Ctrl+S)";
			this.labelCommand5.Key = "labelCommand5";
			this.labelCommand5.Name = "labelCommand5";
			this.labelCommand5.Text = "In(Ctrl+P)";
			this.labelCommand6.Key = "labelCommand6";
			this.labelCommand6.Name = "labelCommand6";
			this.labelCommand6.Text = "Thoát(Esc)";
			this.pnlBottom.Controls.Add(this.cmdPrint);
			this.pnlBottom.Controls.Add(this.cmdCancel);
			this.pnlBottom.Controls.Add(this.cmdUpdate);
			this.pnlBottom.Controls.Add(this.cmdNew);
			this.pnlBottom.Controls.Add(this.cmdDelete);
			this.pnlBottom.Controls.Add(this.cmdSave);
			this.pnlBottom.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBottom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.pnlBottom.Location = new global::System.Drawing.Point(0, 496);
			this.pnlBottom.Name = "pnlBottom";
			this.pnlBottom.Size = new global::System.Drawing.Size(784, 43);
			this.pnlBottom.TabIndex = 2;
			this.cmdPrint.Location = new global::System.Drawing.Point(9, 8);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(89, 25);
			this.cmdPrint.TabIndex = 10;
			this.cmdPrint.Text = "In danh sách";
			this.cmdCancel.Location = new global::System.Drawing.Point(677, 8);
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.Size = new global::System.Drawing.Size(89, 25);
			this.cmdCancel.TabIndex = 9;
			this.cmdCancel.Text = "Thoát";
			this.cmdUpdate.Location = new global::System.Drawing.Point(487, 8);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(89, 25);
			this.cmdUpdate.TabIndex = 1;
			this.cmdUpdate.Text = "Cập nhật";
			this.cmdNew.Location = new global::System.Drawing.Point(392, 8);
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(89, 25);
			this.cmdNew.TabIndex = 0;
			this.cmdNew.Text = "Thêm mới";
			this.cmdDelete.Location = new global::System.Drawing.Point(582, 8);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(89, 25);
			this.cmdDelete.TabIndex = 2;
			this.cmdDelete.Text = "Xóa";
			this.cmdDelete.Visible = false;
			this.cmdSave.Location = new global::System.Drawing.Point(582, 8);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(89, 25);
			this.cmdSave.TabIndex = 8;
			this.cmdSave.Text = "Ghi";
			this.cmdSave.Visible = false;
			this.pnlView.Controls.Add(this.uiTab1);
			this.pnlView.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlView.Location = new global::System.Drawing.Point(0, 348);
			this.pnlView.Name = "pnlView";
			this.pnlView.Size = new global::System.Drawing.Size(784, 148);
			this.pnlView.TabIndex = 3;
			this.uiTab1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiTab1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiTab1.Location = new global::System.Drawing.Point(0, 0);
			this.uiTab1.Name = "uiTab1";
			this.uiTab1.Size = new global::System.Drawing.Size(784, 148);
			this.uiTab1.TabIndex = 0;
			this.uiTab1.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage1
			});
			this.uiTab1.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.VS2005;
			this.uiTabPage1.Controls.Add(this.txtTen);
			this.uiTabPage1.Controls.Add(this.txtMa);
			this.uiTabPage1.Controls.Add(this.chkDefault);
			this.uiTabPage1.Controls.Add(this.chkAutoNew);
			this.uiTabPage1.Controls.Add(this.txtMotathem);
			this.uiTabPage1.Controls.Add(this.label4);
			this.uiTabPage1.Controls.Add(this.lblMsg);
			this.uiTabPage1.Controls.Add(this.txtViettat);
			this.uiTabPage1.Controls.Add(this.lblViettat);
			this.uiTabPage1.Controls.Add(this.chkTrangthai);
			this.uiTabPage1.Controls.Add(this.label2);
			this.uiTabPage1.Controls.Add(this.txtSTT);
			this.uiTabPage1.Controls.Add(this.lblTen);
			this.uiTabPage1.Controls.Add(this.label1);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(782, 124);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Thông tin";
			this.txtTen._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtTen._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTen._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTen.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtTen.AutoCompleteList");
			this.txtTen.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTen.CaseSensitive = false;
			this.txtTen.CompareNoID = true;
			this.txtTen.DefaultCode = "-1";
			this.txtTen.DefaultID = "-1";
			this.txtTen.Drug_ID = null;
			this.txtTen.ExtraWidth = 0;
			this.txtTen.FillValueAfterSelect = false;
			this.txtTen.LOAI_DANHMUC = "NHACUNGCAP";
			this.txtTen.Location = new global::System.Drawing.Point(345, 13);
			this.txtTen.MaxHeight = 300;
			this.txtTen.MinTypedCharacters = 2;
			this.txtTen.MyCode = "-1";
			this.txtTen.MyID = "-1";
			this.txtTen.Name = "txtTen";
			this.txtTen.RaiseEvent = false;
			this.txtTen.RaiseEventEnter = false;
			this.txtTen.RaiseEventEnterWhenEmpty = false;
			this.txtTen.SelectedIndex = -1;
			this.txtTen.Size = new global::System.Drawing.Size(420, 21);
			this.txtTen.splitChar = '@';
			this.txtTen.splitCharIDAndCode = '#';
			this.txtTen.TabIndex = 1;
			this.txtTen.TakeCode = false;
			this.txtTen.txtMyCode = null;
			this.txtTen.txtMyCode_Edit = null;
			this.txtTen.txtMyID = null;
			this.txtTen.txtMyID_Edit = null;
			this.txtTen.txtMyName = null;
			this.txtTen.txtMyName_Edit = null;
			this.txtTen.txtNext = null;
			this.txtMa._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtMa._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMa._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtMa.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtMa.AutoCompleteList");
			this.txtMa.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMa.CaseSensitive = false;
			this.txtMa.CompareNoID = true;
			this.txtMa.DefaultCode = "-1";
			this.txtMa.DefaultID = "-1";
			this.txtMa.Drug_ID = null;
			this.txtMa.ExtraWidth = 0;
			this.txtMa.FillValueAfterSelect = false;
			this.txtMa.LOAI_DANHMUC = "NHACUNGCAP";
			this.txtMa.Location = new global::System.Drawing.Point(114, 13);
			this.txtMa.MaxHeight = 300;
			this.txtMa.MinTypedCharacters = 2;
			this.txtMa.MyCode = "-1";
			this.txtMa.MyID = "-1";
			this.txtMa.Name = "txtMa";
			this.txtMa.RaiseEvent = false;
			this.txtMa.RaiseEventEnter = false;
			this.txtMa.RaiseEventEnterWhenEmpty = false;
			this.txtMa.SelectedIndex = -1;
			this.txtMa.Size = new global::System.Drawing.Size(150, 21);
			this.txtMa.splitChar = '@';
			this.txtMa.splitCharIDAndCode = '#';
			this.txtMa.TabIndex = 0;
			this.txtMa.TakeCode = false;
			this.txtMa.txtMyCode = null;
			this.txtMa.txtMyCode_Edit = null;
			this.txtMa.txtMyID = null;
			this.txtMa.txtMyID_Edit = null;
			this.txtMa.txtMyName = null;
			this.txtMa.txtMyName_Edit = null;
			this.txtMa.txtNext = null;
			this.chkDefault.BackColor = global::System.Drawing.Color.Transparent;
			this.chkDefault.Location = new global::System.Drawing.Point(599, 40);
			this.chkDefault.Name = "chkDefault";
			this.chkDefault.Size = new global::System.Drawing.Size(166, 23);
			this.chkDefault.TabIndex = 13;
			this.chkDefault.Text = "Danh mục mặc định?";
			this.chkDefault.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkAutoNew.BackColor = global::System.Drawing.Color.Transparent;
			this.chkAutoNew.Location = new global::System.Drawing.Point(114, 95);
			this.chkAutoNew.Name = "chkAutoNew";
			this.chkAutoNew.Size = new global::System.Drawing.Size(214, 23);
			this.chkAutoNew.TabIndex = 12;
			this.chkAutoNew.Text = "Cho phép thêm mới liên tục?";
			this.chkAutoNew.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.txtMotathem.Location = new global::System.Drawing.Point(114, 67);
			this.txtMotathem.MaxLength = 255;
			this.txtMotathem.Name = "txtMotathem";
			this.txtMotathem.Size = new global::System.Drawing.Size(651, 21);
			this.txtMotathem.TabIndex = 7;
			this.label4.BackColor = global::System.Drawing.Color.Transparent;
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(19, 72);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(92, 16);
			this.label4.TabIndex = 10;
			this.label4.Text = "Mô tả thêm:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblMsg.BackColor = global::System.Drawing.Color.Transparent;
			this.lblMsg.Location = new global::System.Drawing.Point(308, 94);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(457, 23);
			this.lblMsg.TabIndex = 9;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtViettat.Location = new global::System.Drawing.Point(345, 40);
			this.txtViettat.MaxLength = 10;
			this.txtViettat.Name = "txtViettat";
			this.txtViettat.Size = new global::System.Drawing.Size(100, 21);
			this.txtViettat.TabIndex = 5;
			this.lblViettat.BackColor = global::System.Drawing.Color.Transparent;
			this.lblViettat.Location = new global::System.Drawing.Point(270, 39);
			this.lblViettat.Name = "lblViettat";
			this.lblViettat.Size = new global::System.Drawing.Size(69, 23);
			this.lblViettat.TabIndex = 7;
			this.lblViettat.Text = "Viết tắt:";
			this.lblViettat.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkTrangthai.BackColor = global::System.Drawing.Color.Transparent;
			this.chkTrangthai.Location = new global::System.Drawing.Point(463, 41);
			this.chkTrangthai.Name = "chkTrangthai";
			this.chkTrangthai.Size = new global::System.Drawing.Size(126, 23);
			this.chkTrangthai.TabIndex = 6;
			this.chkTrangthai.Text = "Đang sử dụng?";
			this.chkTrangthai.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label2.BackColor = global::System.Drawing.Color.Transparent;
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label2.Location = new global::System.Drawing.Point(19, 41);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(92, 23);
			this.label2.TabIndex = 5;
			this.label2.Text = "STT hiển thị:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSTT.Location = new global::System.Drawing.Point(114, 40);
			this.txtSTT.MaxLength = 10;
			this.txtSTT.Name = "txtSTT";
			this.txtSTT.Size = new global::System.Drawing.Size(150, 21);
			this.txtSTT.TabIndex = 4;
			this.lblTen.BackColor = global::System.Drawing.Color.Transparent;
			this.lblTen.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.lblTen.Location = new global::System.Drawing.Point(270, 14);
			this.lblTen.Name = "lblTen";
			this.lblTen.Size = new global::System.Drawing.Size(69, 16);
			this.lblTen.TabIndex = 2;
			this.lblTen.Text = "Tên:";
			this.lblTen.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.BackColor = global::System.Drawing.Color.Transparent;
			this.label1.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label1.Location = new global::System.Drawing.Point(19, 13);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(92, 23);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mã :";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.grdList.AutomaticSort = false;
			this.grdList.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.None;
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.FrozenColumns = 2;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.IncrementalSearchMode = global::Janus.Windows.GridEX.IncrementalSearchMode.FirstCharacter;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.Size = new global::System.Drawing.Size(784, 348);
			this.grdList.TabIndex = 5;
			this.grdList.TabStop = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuInsert,
				this.mnuUpdate,
				this.mnuDelete,
				this.toolStripMenuItem1,
				this.mnuPrint,
				this.mnuRefresh
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(142, 120);
			this.mnuInsert.Name = "mnuInsert";
			this.mnuInsert.Size = new global::System.Drawing.Size(141, 22);
			this.mnuInsert.Text = "Thêm mới";
			this.mnuUpdate.Name = "mnuUpdate";
			this.mnuUpdate.Size = new global::System.Drawing.Size(141, 22);
			this.mnuUpdate.Text = "Cập nhật";
			this.mnuDelete.Name = "mnuDelete";
			this.mnuDelete.Size = new global::System.Drawing.Size(141, 22);
			this.mnuDelete.Text = "Xóa";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(138, 6);
			this.mnuPrint.Name = "mnuPrint";
			this.mnuPrint.Size = new global::System.Drawing.Size(141, 22);
			this.mnuPrint.Text = "In danh sách";
			this.mnuRefresh.Name = "mnuRefresh";
			this.mnuRefresh.Size = new global::System.Drawing.Size(141, 22);
			this.mnuRefresh.Text = "Refresh (F5)";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.pnlView);
			base.Controls.Add(this.pnlBottom);
			base.Controls.Add(this.ribbonStatusBar1);
			base.Controls.Add(this.pnlTOP);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.Name = "DMUC_DCHUNG";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh mục...";
			this.pnlBottom.ResumeLayout(false);
			this.pnlView.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).EndInit();
			this.uiTab1.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			this.uiTabPage1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04001011 RID: 4113
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001012 RID: 4114
		private global::System.Windows.Forms.Panel pnlTOP;

		// Token: 0x04001013 RID: 4115
		private global::Janus.Windows.Ribbon.RibbonStatusBar ribbonStatusBar1;

		// Token: 0x04001014 RID: 4116
		private global::System.Windows.Forms.Panel pnlBottom;

		// Token: 0x04001015 RID: 4117
		private global::System.Windows.Forms.Panel pnlView;

		// Token: 0x04001016 RID: 4118
		public global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001017 RID: 4119
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04001018 RID: 4120
		private global::Janus.Windows.EditControls.UIButton cmdCancel;

		// Token: 0x04001019 RID: 4121
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x0400101A RID: 4122
		private global::Janus.Windows.EditControls.UIButton cmdUpdate;

		// Token: 0x0400101B RID: 4123
		private global::Janus.Windows.EditControls.UIButton cmdNew;

		// Token: 0x0400101C RID: 4124
		private global::Janus.Windows.UI.Tab.UITab uiTab1;

		// Token: 0x0400101D RID: 4125
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x0400101E RID: 4126
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x0400101F RID: 4127
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand1;

		// Token: 0x04001020 RID: 4128
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand2;

		// Token: 0x04001021 RID: 4129
		private global::System.Windows.Forms.Label lblTen;

		// Token: 0x04001022 RID: 4130
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001023 RID: 4131
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand3;

		// Token: 0x04001024 RID: 4132
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand4;

		// Token: 0x04001025 RID: 4133
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand5;

		// Token: 0x04001026 RID: 4134
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand6;

		// Token: 0x04001027 RID: 4135
		private global::Janus.Windows.GridEX.EditControls.EditBox txtViettat;

		// Token: 0x04001028 RID: 4136
		private global::System.Windows.Forms.Label lblViettat;

		// Token: 0x04001029 RID: 4137
		private global::Janus.Windows.EditControls.UICheckBox chkTrangthai;

		// Token: 0x0400102A RID: 4138
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400102B RID: 4139
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSTT;

		// Token: 0x0400102C RID: 4140
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x0400102D RID: 4141
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMotathem;

		// Token: 0x0400102E RID: 4142
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400102F RID: 4143
		private global::Janus.Windows.EditControls.UICheckBox chkAutoNew;

		// Token: 0x04001030 RID: 4144
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04001031 RID: 4145
		private global::System.Windows.Forms.ToolStripMenuItem mnuInsert;

		// Token: 0x04001032 RID: 4146
		private global::System.Windows.Forms.ToolStripMenuItem mnuUpdate;

		// Token: 0x04001033 RID: 4147
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelete;

		// Token: 0x04001034 RID: 4148
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04001035 RID: 4149
		private global::System.Windows.Forms.ToolStripMenuItem mnuPrint;

		// Token: 0x04001036 RID: 4150
		private global::System.Windows.Forms.ToolStripMenuItem mnuRefresh;

		// Token: 0x04001037 RID: 4151
		private global::Janus.Windows.EditControls.UICheckBox chkDefault;

		// Token: 0x04001038 RID: 4152
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtTen;

		// Token: 0x04001039 RID: 4153
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtMa;
	}
}
