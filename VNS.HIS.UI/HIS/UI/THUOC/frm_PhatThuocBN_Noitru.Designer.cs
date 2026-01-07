namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000B8 RID: 184
	public partial class frm_PhatThuocBN_Noitru : global::System.Windows.Forms.Form
	{
		// Token: 0x06000F6B RID: 3947 RVA: 0x001DF74C File Offset: 0x001DD94C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x001DF784 File Offset: 0x001DD984
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_PhatThuocBN_Noitru));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtIDCapPhat = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.optChualinh = new global::System.Windows.Forms.RadioButton();
			this.optDalinh = new global::System.Windows.Forms.RadioButton();
			this.optAll = new global::System.Windows.Forms.RadioButton();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPres = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuLinhthuocCurrent = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuHuyLinhthuocCurrent = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuLinhthuocAll = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuHuyLinhthuocAll = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pnlFilter = new global::System.Windows.Forms.Panel();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtBenhnhan = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.pnlAct = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdXacNhan = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHuyXacNhan = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPres).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			this.pnlFilter.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.pnlAct).BeginInit();
			this.pnlAct.SuspendLayout();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.txtIDCapPhat);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 40);
			this.uiGroupBox1.TabIndex = 7;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(244, 14);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(325, 15);
			this.label3.TabIndex = 3;
			this.label3.Text = "(F3 hoặc Ctrl+F) - Sau khi nhập ID nhấn Enter để tìm kiếm";
			this.txtIDCapPhat.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtIDCapPhat.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDCapPhat.Location = new global::System.Drawing.Point(108, 11);
			this.txtIDCapPhat.MaxLength = 8;
			this.txtIDCapPhat.Name = "txtIDCapPhat";
			this.txtIDCapPhat.Size = new global::System.Drawing.Size(125, 21);
			this.txtIDCapPhat.TabIndex = 0;
			this.txtIDCapPhat.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtIDCapPhat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(12, 14);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(72, 15);
			this.label1.TabIndex = 0;
			this.label1.Text = "Id cấp phát:";
			this.optChualinh.AutoSize = true;
			this.optChualinh.Location = new global::System.Drawing.Point(270, 36);
			this.optChualinh.Name = "optChualinh";
			this.optChualinh.Size = new global::System.Drawing.Size(79, 19);
			this.optChualinh.TabIndex = 4;
			this.optChualinh.Text = "Chưa lĩnh";
			this.optChualinh.UseVisualStyleBackColor = true;
			this.optDalinh.AutoSize = true;
			this.optDalinh.Location = new global::System.Drawing.Point(187, 36);
			this.optDalinh.Name = "optDalinh";
			this.optDalinh.Size = new global::System.Drawing.Size(64, 19);
			this.optDalinh.TabIndex = 3;
			this.optDalinh.Text = "Đã lĩnh";
			this.optDalinh.UseVisualStyleBackColor = true;
			this.optAll.AutoSize = true;
			this.optAll.Checked = true;
			this.optAll.Location = new global::System.Drawing.Point(104, 36);
			this.optAll.Name = "optAll";
			this.optAll.Size = new global::System.Drawing.Size(58, 19);
			this.optAll.TabIndex = 2;
			this.optAll.TabStop = true;
			this.optAll.Text = "Tất cả";
			this.optAll.UseVisualStyleBackColor = true;
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 707);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+S: Xác nhận lĩnh thuốc";
			uistatusBarPanel.Width = 162;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+D: Hủy xác nhận lĩnh thuốc";
			uistatusBarPanel2.Width = 185;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Esc: Thoát khỏi chức năng";
			uistatusBarPanel3.Width = 158;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel4.Key = "Msg";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Thông báo:";
			uistatusBarPanel4.Width = 87;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1008, 23);
			this.uiStatusBar2.TabIndex = 9;
			this.uiStatusBar2.TabStop = false;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.splitContainer1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 40);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Size = new global::System.Drawing.Size(1008, 667);
			this.splitContainer1.SplitterDistance = 521;
			this.splitContainer1.TabIndex = 10;
			this.uiGroupBox2.Controls.Add(this.grdPres);
			this.uiGroupBox2.Controls.Add(this.pnlFilter);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(519, 665);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "Thông tin đơn thuốc";
			this.grdPres.ContextMenuStrip = this.contextMenuStrip1;
			this.grdPres.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPres_DesignTimeLayout.LayoutString");
			this.grdPres.DesignTimeLayout = gridEXLayout;
			this.grdPres.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPres.DynamicFiltering = true;
			this.grdPres.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPres.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPres.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPres.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPres.FrozenColumns = 1;
			this.grdPres.GroupByBoxVisible = false;
			this.grdPres.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPres.Location = new global::System.Drawing.Point(3, 82);
			this.grdPres.Name = "grdPres";
			this.grdPres.RecordNavigator = true;
			this.grdPres.Size = new global::System.Drawing.Size(513, 580);
			this.grdPres.TabIndex = 5;
			this.grdPres.TabKeyBehavior = global::Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
			this.grdPres.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuLinhthuocCurrent,
				this.mnuHuyLinhthuocCurrent,
				this.toolStripMenuItem1,
				this.mnuLinhthuocAll,
				this.mnuHuyLinhthuocAll
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(308, 98);
			this.mnuLinhthuocCurrent.Name = "mnuLinhthuocCurrent";
			this.mnuLinhthuocCurrent.Size = new global::System.Drawing.Size(307, 22);
			this.mnuLinhthuocCurrent.Text = "Lĩnh thuốc cho bệnh nhân đang chọn";
			this.mnuHuyLinhthuocCurrent.Name = "mnuHuyLinhthuocCurrent";
			this.mnuHuyLinhthuocCurrent.Size = new global::System.Drawing.Size(307, 22);
			this.mnuHuyLinhthuocCurrent.Text = "Hủy lĩnh thuốc cho Bệnh nhân đang chọn";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(304, 6);
			this.mnuLinhthuocAll.Name = "mnuLinhthuocAll";
			this.mnuLinhthuocAll.Size = new global::System.Drawing.Size(307, 22);
			this.mnuLinhthuocAll.Text = "Lĩnh thuốc tất cả các Bệnh nhân";
			this.mnuHuyLinhthuocAll.Name = "mnuHuyLinhthuocAll";
			this.mnuHuyLinhthuocAll.Size = new global::System.Drawing.Size(307, 22);
			this.mnuHuyLinhthuocAll.Text = "Hủy lĩnh thuốc các Bệnh nhân đã lĩnh thuốc";
			this.pnlFilter.Controls.Add(this.label5);
			this.pnlFilter.Controls.Add(this.txtBenhnhan);
			this.pnlFilter.Controls.Add(this.label2);
			this.pnlFilter.Controls.Add(this.label4);
			this.pnlFilter.Controls.Add(this.optChualinh);
			this.pnlFilter.Controls.Add(this.optAll);
			this.pnlFilter.Controls.Add(this.optDalinh);
			this.pnlFilter.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlFilter.Location = new global::System.Drawing.Point(3, 17);
			this.pnlFilter.Name = "pnlFilter";
			this.pnlFilter.Size = new global::System.Drawing.Size(513, 65);
			this.pnlFilter.TabIndex = 0;
			this.label5.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(460, 11);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(28, 15);
			this.label5.TabIndex = 13;
			this.label5.Text = "(F2)";
			this.txtBenhnhan._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtBenhnhan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBenhnhan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBenhnhan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBenhnhan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBenhnhan.AutoCompleteList");
			this.txtBenhnhan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBenhnhan.CaseSensitive = false;
			this.txtBenhnhan.CompareNoID = true;
			this.txtBenhnhan.DefaultCode = "-1";
			this.txtBenhnhan.DefaultID = "-1";
			this.txtBenhnhan.Drug_ID = null;
			this.txtBenhnhan.ExtraWidth = 0;
			this.txtBenhnhan.FillValueAfterSelect = false;
			this.txtBenhnhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBenhnhan.Location = new global::System.Drawing.Point(104, 9);
			this.txtBenhnhan.MaxHeight = 289;
			this.txtBenhnhan.MinTypedCharacters = 2;
			this.txtBenhnhan.MyCode = "-1";
			this.txtBenhnhan.MyID = "-1";
			this.txtBenhnhan.MyText = "";
			this.txtBenhnhan.Name = "txtBenhnhan";
			this.txtBenhnhan.RaiseEvent = true;
			this.txtBenhnhan.RaiseEventEnter = true;
			this.txtBenhnhan.RaiseEventEnterWhenEmpty = false;
			this.txtBenhnhan.SelectedIndex = -1;
			this.txtBenhnhan.Size = new global::System.Drawing.Size(350, 21);
			this.txtBenhnhan.splitChar = '@';
			this.txtBenhnhan.splitCharIDAndCode = '#';
			this.txtBenhnhan.TabIndex = 1;
			this.txtBenhnhan.TakeCode = true;
			this.txtBenhnhan.txtMyCode = null;
			this.txtBenhnhan.txtMyCode_Edit = null;
			this.txtBenhnhan.txtMyID = null;
			this.txtBenhnhan.txtMyID_Edit = null;
			this.txtBenhnhan.txtMyName = null;
			this.txtBenhnhan.txtMyName_Edit = null;
			this.txtBenhnhan.txtNext = null;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(8, 12);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(90, 15);
			this.label2.TabIndex = 11;
			this.label2.Text = "Tìm bệnh nhân";
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(8, 38);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(65, 15);
			this.label4.TabIndex = 10;
			this.label4.Text = "Trạng thái:";
			this.uiGroupBox4.Controls.Add(this.grdChitiet);
			this.uiGroupBox4.Controls.Add(this.pnlAct);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(481, 665);
			this.uiGroupBox4.TabIndex = 2;
			this.uiGroupBox4.Text = "Chi tiết đơn thuốc đang chọn";
			this.grdChitiet.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout2;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.DynamicFiltering = true;
			this.grdChitiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdChitiet.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdChitiet.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(3, 17);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RecordNavigator = true;
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.Size = new global::System.Drawing.Size(475, 591);
			this.grdChitiet.TabIndex = 6;
			this.grdChitiet.TabKeyBehavior = global::Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
			this.grdChitiet.TabStop = false;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.pnlAct.Controls.Add(this.cmdXacNhan);
			this.pnlAct.Controls.Add(this.cmdHuyXacNhan);
			this.pnlAct.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlAct.Location = new global::System.Drawing.Point(3, 608);
			this.pnlAct.Name = "pnlAct";
			this.pnlAct.Size = new global::System.Drawing.Size(475, 54);
			this.pnlAct.TabIndex = 10;
			this.cmdXacNhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdXacNhan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXacNhan.Image");
			this.cmdXacNhan.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdXacNhan.Location = new global::System.Drawing.Point(8, 11);
			this.cmdXacNhan.Name = "cmdXacNhan";
			this.cmdXacNhan.Size = new global::System.Drawing.Size(170, 38);
			this.cmdXacNhan.TabIndex = 7;
			this.cmdXacNhan.Text = "Xác nhận lĩnh thuốc";
			this.toolTip1.SetToolTip(this.cmdXacNhan, "Xác nhận lĩnh thuốc cho Bệnh nhân đang chọn trên lưới(Ctrl+S)");
			this.cmdHuyXacNhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuyXacNhan.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuyXacNhan.Image");
			this.cmdHuyXacNhan.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdHuyXacNhan.Location = new global::System.Drawing.Point(184, 11);
			this.cmdHuyXacNhan.Name = "cmdHuyXacNhan";
			this.cmdHuyXacNhan.Size = new global::System.Drawing.Size(170, 38);
			this.cmdHuyXacNhan.TabIndex = 8;
			this.cmdHuyXacNhan.Text = "Hủy xác nhận lĩnh thuốc";
			this.toolTip1.SetToolTip(this.cmdHuyXacNhan, "Hủy xác nhận lĩnh thuốc cho Bệnh nhân đang chọn trên lưới(Ctrl+D)");
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.uiStatusBar2);
			base.Controls.Add(this.uiGroupBox1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_PhatThuocBN_Noitru";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phát Thuốc Cho Bệnh Nhân Nội Trú";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPres).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			this.pnlFilter.ResumeLayout(false);
			this.pnlFilter.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.pnlAct).EndInit();
			this.pnlAct.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040019D8 RID: 6616
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040019D9 RID: 6617
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040019DA RID: 6618
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040019DB RID: 6619
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x040019DC RID: 6620
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x040019DD RID: 6621
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040019DE RID: 6622
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x040019DF RID: 6623
		private global::Janus.Windows.EditControls.UIButton cmdHuyXacNhan;

		// Token: 0x040019E0 RID: 6624
		private global::Janus.Windows.EditControls.UIButton cmdXacNhan;

		// Token: 0x040019E1 RID: 6625
		private global::Janus.Windows.EditControls.UIGroupBox pnlAct;

		// Token: 0x040019E2 RID: 6626
		private global::System.Windows.Forms.RadioButton optChualinh;

		// Token: 0x040019E3 RID: 6627
		private global::System.Windows.Forms.RadioButton optDalinh;

		// Token: 0x040019E4 RID: 6628
		private global::System.Windows.Forms.RadioButton optAll;

		// Token: 0x040019E5 RID: 6629
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040019E6 RID: 6630
		private global::Janus.Windows.GridEX.GridEX grdPres;

		// Token: 0x040019E7 RID: 6631
		private global::System.Windows.Forms.Panel pnlFilter;

		// Token: 0x040019E8 RID: 6632
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x040019E9 RID: 6633
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIDCapPhat;

		// Token: 0x040019EA RID: 6634
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040019EB RID: 6635
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040019EC RID: 6636
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040019ED RID: 6637
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBenhnhan;

		// Token: 0x040019EE RID: 6638
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040019EF RID: 6639
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x040019F0 RID: 6640
		private global::System.Windows.Forms.ToolStripMenuItem mnuLinhthuocCurrent;

		// Token: 0x040019F1 RID: 6641
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuyLinhthuocCurrent;

		// Token: 0x040019F2 RID: 6642
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x040019F3 RID: 6643
		private global::System.Windows.Forms.ToolStripMenuItem mnuLinhthuocAll;

		// Token: 0x040019F4 RID: 6644
		private global::System.Windows.Forms.ToolStripMenuItem mnuHuyLinhthuocAll;
	}
}
