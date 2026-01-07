namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200007D RID: 125
	public partial class frm_dmuc_kieukham : global::System.Windows.Forms.Form
	{
		// Token: 0x06000886 RID: 2182 RVA: 0x0011C344 File Offset: 0x0011A544
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0011C37C File Offset: 0x0011A57C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_dmuc_kieukham));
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
			this.chkAutoNew = new global::Janus.Windows.EditControls.UICheckBox();
			this.pnlView = new global::System.Windows.Forms.Panel();
			this.uiTab1 = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.nmrDongia = new global::System.Windows.Forms.NumericUpDown();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cbodoituongkcb = new global::System.Windows.Forms.ComboBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cbonhombaocao = new global::System.Windows.Forms.ComboBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkTrangthai = new global::Janus.Windows.EditControls.UICheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtSTT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblTen = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMa = new global::Janus.Windows.GridEX.EditControls.EditBox();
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
			((global::System.ComponentModel.ISupportInitialize)this.nmrDongia).BeginInit();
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
			this.pnlBottom.Controls.Add(this.chkAutoNew);
			this.pnlBottom.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBottom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.pnlBottom.Location = new global::System.Drawing.Point(0, 496);
			this.pnlBottom.Name = "pnlBottom";
			this.pnlBottom.Size = new global::System.Drawing.Size(784, 43);
			this.pnlBottom.TabIndex = 2;
			this.cmdPrint.Location = new global::System.Drawing.Point(221, 8);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(89, 25);
			this.cmdPrint.TabIndex = 10;
			this.cmdPrint.Text = "In danh sách";
			this.cmdPrint.Visible = false;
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
			this.cmdSave.Location = new global::System.Drawing.Point(582, 8);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(89, 25);
			this.cmdSave.TabIndex = 8;
			this.cmdSave.Text = "Ghi";
			this.cmdSave.Visible = false;
			this.chkAutoNew.BackColor = global::System.Drawing.Color.Transparent;
			this.chkAutoNew.Location = new global::System.Drawing.Point(6, 12);
			this.chkAutoNew.Name = "chkAutoNew";
			this.chkAutoNew.Size = new global::System.Drawing.Size(186, 23);
			this.chkAutoNew.TabIndex = 12;
			this.chkAutoNew.Text = "Cho phép thêm mới liên tục?";
			this.chkAutoNew.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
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
			this.uiTabPage1.Controls.Add(this.nmrDongia);
			this.uiTabPage1.Controls.Add(this.label6);
			this.uiTabPage1.Controls.Add(this.label3);
			this.uiTabPage1.Controls.Add(this.cbodoituongkcb);
			this.uiTabPage1.Controls.Add(this.lblMsg);
			this.uiTabPage1.Controls.Add(this.label4);
			this.uiTabPage1.Controls.Add(this.cbonhombaocao);
			this.uiTabPage1.Controls.Add(this.label5);
			this.uiTabPage1.Controls.Add(this.txtID);
			this.uiTabPage1.Controls.Add(this.chkTrangthai);
			this.uiTabPage1.Controls.Add(this.label2);
			this.uiTabPage1.Controls.Add(this.txtSTT);
			this.uiTabPage1.Controls.Add(this.txtTen);
			this.uiTabPage1.Controls.Add(this.lblTen);
			this.uiTabPage1.Controls.Add(this.label1);
			this.uiTabPage1.Controls.Add(this.txtMa);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(782, 124);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Thông tin";
			this.nmrDongia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.nmrDongia.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.nmrDongia.Location = new global::System.Drawing.Point(585, 39);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.nmrDongia;
			int[] array = new int[4];
			array[0] = 10000000;
			numericUpDown.Maximum = new decimal(array);
			this.nmrDongia.Name = "nmrDongia";
			this.nmrDongia.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.nmrDongia.Size = new global::System.Drawing.Size(170, 22);
			this.nmrDongia.TabIndex = 110;
			this.nmrDongia.ThousandsSeparator = true;
			this.nmrDongia.UpDownAlign = global::System.Windows.Forms.LeftRightAlignment.Left;
			this.label6.BackColor = global::System.Drawing.Color.Transparent;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(452, 37);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(130, 23);
			this.label6.TabIndex = 111;
			this.label6.Text = "Đơn giá:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.BackColor = global::System.Drawing.Color.Transparent;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(452, 66);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(130, 23);
			this.label3.TabIndex = 102;
			this.label3.Text = "Đối tượng áp dụng:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbodoituongkcb.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbodoituongkcb.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbodoituongkcb.FormattingEnabled = true;
			this.cbodoituongkcb.Location = new global::System.Drawing.Point(585, 65);
			this.cbodoituongkcb.Name = "cbodoituongkcb";
			this.cbodoituongkcb.Size = new global::System.Drawing.Size(170, 24);
			this.cbodoituongkcb.TabIndex = 101;
			this.lblMsg.BackColor = global::System.Drawing.Color.Transparent;
			this.lblMsg.Location = new global::System.Drawing.Point(400, 95);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(380, 23);
			this.lblMsg.TabIndex = 9;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.BackColor = global::System.Drawing.Color.Transparent;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(1, 67);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(109, 23);
			this.label4.TabIndex = 100;
			this.label4.Text = "Nhóm báo cáo";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbonhombaocao.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbonhombaocao.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbonhombaocao.FormattingEnabled = true;
			this.cbonhombaocao.Location = new global::System.Drawing.Point(112, 65);
			this.cbonhombaocao.Name = "cbonhombaocao";
			this.cbonhombaocao.Size = new global::System.Drawing.Size(334, 24);
			this.cbonhombaocao.TabIndex = 99;
			this.label5.BackColor = global::System.Drawing.Color.Transparent;
			this.label5.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label5.Location = new global::System.Drawing.Point(1, 12);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(109, 23);
			this.label5.TabIndex = 14;
			this.label5.Text = "ID";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.Location = new global::System.Drawing.Point(112, 14);
			this.txtID.MaxLength = 20;
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(44, 21);
			this.txtID.TabIndex = 13;
			this.chkTrangthai.BackColor = global::System.Drawing.Color.Transparent;
			this.chkTrangthai.Location = new global::System.Drawing.Point(112, 95);
			this.chkTrangthai.Name = "chkTrangthai";
			this.chkTrangthai.Size = new global::System.Drawing.Size(126, 23);
			this.chkTrangthai.TabIndex = 6;
			this.chkTrangthai.Text = "Đang sử dụng?";
			this.chkTrangthai.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label2.BackColor = global::System.Drawing.Color.Transparent;
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label2.Location = new global::System.Drawing.Point(452, 14);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(130, 23);
			this.label2.TabIndex = 5;
			this.label2.Text = "STT hiển thị:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSTT.Location = new global::System.Drawing.Point(585, 14);
			this.txtSTT.MaxLength = 10;
			this.txtSTT.Name = "txtSTT";
			this.txtSTT.Size = new global::System.Drawing.Size(170, 21);
			this.txtSTT.TabIndex = 4;
			this.txtTen.Location = new global::System.Drawing.Point(112, 39);
			this.txtTen.MaxLength = 255;
			this.txtTen.Name = "txtTen";
			this.txtTen.Size = new global::System.Drawing.Size(334, 21);
			this.txtTen.TabIndex = 3;
			this.lblTen.BackColor = global::System.Drawing.Color.Transparent;
			this.lblTen.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.lblTen.Location = new global::System.Drawing.Point(1, 39);
			this.lblTen.Name = "lblTen";
			this.lblTen.Size = new global::System.Drawing.Size(109, 16);
			this.lblTen.TabIndex = 2;
			this.lblTen.Text = "Tên:";
			this.lblTen.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.BackColor = global::System.Drawing.Color.Transparent;
			this.label1.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label1.Location = new global::System.Drawing.Point(162, 14);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(30, 23);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mã :";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMa.Location = new global::System.Drawing.Point(198, 14);
			this.txtMa.MaxLength = 20;
			this.txtMa.Name = "txtMa";
			this.txtMa.Size = new global::System.Drawing.Size(248, 21);
			this.txtMa.TabIndex = 0;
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
			base.Name = "frm_dmuc_kieukham";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh mục...";
			this.pnlBottom.ResumeLayout(false);
			this.pnlView.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).EndInit();
			this.uiTab1.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			this.uiTabPage1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nmrDongia).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000FD1 RID: 4049
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000FD2 RID: 4050
		private global::System.Windows.Forms.Panel pnlTOP;

		// Token: 0x04000FD3 RID: 4051
		private global::Janus.Windows.Ribbon.RibbonStatusBar ribbonStatusBar1;

		// Token: 0x04000FD4 RID: 4052
		private global::System.Windows.Forms.Panel pnlBottom;

		// Token: 0x04000FD5 RID: 4053
		private global::System.Windows.Forms.Panel pnlView;

		// Token: 0x04000FD6 RID: 4054
		public global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000FD7 RID: 4055
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04000FD8 RID: 4056
		private global::Janus.Windows.EditControls.UIButton cmdCancel;

		// Token: 0x04000FD9 RID: 4057
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04000FDA RID: 4058
		private global::Janus.Windows.EditControls.UIButton cmdUpdate;

		// Token: 0x04000FDB RID: 4059
		private global::Janus.Windows.EditControls.UIButton cmdNew;

		// Token: 0x04000FDC RID: 4060
		private global::Janus.Windows.UI.Tab.UITab uiTab1;

		// Token: 0x04000FDD RID: 4061
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04000FDE RID: 4062
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04000FDF RID: 4063
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand1;

		// Token: 0x04000FE0 RID: 4064
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand2;

		// Token: 0x04000FE1 RID: 4065
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTen;

		// Token: 0x04000FE2 RID: 4066
		private global::System.Windows.Forms.Label lblTen;

		// Token: 0x04000FE3 RID: 4067
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000FE4 RID: 4068
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMa;

		// Token: 0x04000FE5 RID: 4069
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand3;

		// Token: 0x04000FE6 RID: 4070
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand4;

		// Token: 0x04000FE7 RID: 4071
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand5;

		// Token: 0x04000FE8 RID: 4072
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand6;

		// Token: 0x04000FE9 RID: 4073
		private global::Janus.Windows.EditControls.UICheckBox chkTrangthai;

		// Token: 0x04000FEA RID: 4074
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000FEB RID: 4075
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSTT;

		// Token: 0x04000FEC RID: 4076
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04000FED RID: 4077
		private global::Janus.Windows.EditControls.UICheckBox chkAutoNew;

		// Token: 0x04000FEE RID: 4078
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04000FEF RID: 4079
		private global::System.Windows.Forms.ToolStripMenuItem mnuInsert;

		// Token: 0x04000FF0 RID: 4080
		private global::System.Windows.Forms.ToolStripMenuItem mnuUpdate;

		// Token: 0x04000FF1 RID: 4081
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelete;

		// Token: 0x04000FF2 RID: 4082
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04000FF3 RID: 4083
		private global::System.Windows.Forms.ToolStripMenuItem mnuPrint;

		// Token: 0x04000FF4 RID: 4084
		private global::System.Windows.Forms.ToolStripMenuItem mnuRefresh;

		// Token: 0x04000FF5 RID: 4085
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000FF6 RID: 4086
		private global::Janus.Windows.GridEX.EditControls.EditBox txtID;

		// Token: 0x04000FF7 RID: 4087
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000FF8 RID: 4088
		private global::System.Windows.Forms.ComboBox cbonhombaocao;

		// Token: 0x04000FF9 RID: 4089
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000FFA RID: 4090
		private global::System.Windows.Forms.ComboBox cbodoituongkcb;

		// Token: 0x04000FFB RID: 4091
		private global::System.Windows.Forms.NumericUpDown nmrDongia;

		// Token: 0x04000FFC RID: 4092
		private global::System.Windows.Forms.Label label6;
	}
}
