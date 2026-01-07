namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A7 RID: 167
	public partial class frm_DanhmucKhothuoc : global::System.Windows.Forms.Form
	{
		// Token: 0x06000D74 RID: 3444 RVA: 0x001AAC48 File Offset: 0x001A8E48
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x001AAC80 File Offset: 0x001A8E80
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_DanhmucKhothuoc));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.toolStrip = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemMoi = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdSua = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdXoa = new global::System.Windows.Forms.ToolStripButton();
			this.cmdThoat = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdKhoThuoc = new global::Janus.Windows.GridEX.GridEX();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.toolStrip.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoThuoc).BeginInit();
			base.SuspendLayout();
			this.toolStrip.BackColor = global::System.Drawing.Color.AliceBlue;
			this.toolStrip.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemMoi,
				this.toolStripSeparator1,
				this.cmdSua,
				this.toolStripSeparator2,
				this.cmdXoa,
				this.cmdThoat
			});
			this.toolStrip.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip.Name = "toolStrip";
			this.toolStrip.Size = new global::System.Drawing.Size(1255, 31);
			this.toolStrip.TabIndex = 4;
			this.toolStrip.Text = "toolStrip1";
			this.cmdThemMoi.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdThemMoi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemMoi.Image");
			this.cmdThemMoi.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemMoi.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemMoi.Name = "cmdThemMoi";
			this.cmdThemMoi.Size = new global::System.Drawing.Size(91, 28);
			this.cmdThemMoi.Text = "Thêm kho";
			this.cmdThemMoi.Click += new global::System.EventHandler(this.cmdThemMoi_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 31);
			this.cmdSua.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdSua.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSua.Image");
			this.cmdSua.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSua.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSua.Name = "cmdSua";
			this.cmdSua.Size = new global::System.Drawing.Size(80, 28);
			this.cmdSua.Text = "Sửa kho";
			this.cmdSua.Click += new global::System.EventHandler(this.cmdSua_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 31);
			this.cmdXoa.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdXoa.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoa.Image");
			this.cmdXoa.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoa.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoa.Name = "cmdXoa";
			this.cmdXoa.Size = new global::System.Drawing.Size(79, 28);
			this.cmdXoa.Text = "Xóa kho";
			this.cmdXoa.Click += new global::System.EventHandler(this.cmdXoa_Click);
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThoat.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(91, 28);
			this.cmdThoat.Text = "Thoát(Esc)";
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.uiGroupBox1.Controls.Add(this.grdKhoThuoc);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 31);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1255, 608);
			this.uiGroupBox1.TabIndex = 7;
			this.uiGroupBox1.Text = "Danh mục kho thuốc";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdKhoThuoc.AlternatingColors = true;
			this.grdKhoThuoc.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin kho thuốc và vật tư</FilterRowInfoText></LocalizableData>";
			this.grdKhoThuoc.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdKhoThuoc_DesignTimeLayout.LayoutString");
			this.grdKhoThuoc.DesignTimeLayout = gridEXLayout;
			this.grdKhoThuoc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdKhoThuoc.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdKhoThuoc.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdKhoThuoc.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdKhoThuoc.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdKhoThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdKhoThuoc.GroupByBoxVisible = false;
			this.grdKhoThuoc.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f);
			this.grdKhoThuoc.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Red;
			this.grdKhoThuoc.GroupRowVisualStyle = global::Janus.Windows.GridEX.GroupRowVisualStyle.Outlook2003;
			this.grdKhoThuoc.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKhoThuoc.Location = new global::System.Drawing.Point(3, 18);
			this.grdKhoThuoc.Name = "grdKhoThuoc";
			this.grdKhoThuoc.RecordNavigator = true;
			this.grdKhoThuoc.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKhoThuoc.Size = new global::System.Drawing.Size(1249, 587);
			this.grdKhoThuoc.TabIndex = 0;
			this.grdKhoThuoc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.grdKhoThuoc.DoubleClick += new global::System.EventHandler(this.grdKhoThuoc_DoubleClick);
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 639);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N:Thêm mới";
			uistatusBarPanel.Width = 108;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+E:Sửa thông tin ";
			uistatusBarPanel2.Width = 126;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+D:Xóa thông tin chọn";
			uistatusBarPanel3.Width = 154;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "F9: Lấy lại dữ liệu";
			uistatusBarPanel4.Width = 110;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Esc:Thoát";
			uistatusBarPanel5.Width = 69;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1255, 23);
			this.uiStatusBar1.TabIndex = 6;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1255, 662);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.uiStatusBar1);
			base.Controls.Add(this.toolStrip);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_DanhmucKhothuoc";
			base.ShowIcon = false;
			base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Show;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Quản lý danh mục kho thuốc";
			base.Load += new global::System.EventHandler(this.frm_DanhmucKhothuoc_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_DanhmucKhothuoc_KeyDown);
			this.toolStrip.ResumeLayout(false);
			this.toolStrip.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoThuoc).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001720 RID: 5920
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001721 RID: 5921
		private global::System.Windows.Forms.ToolStrip toolStrip;

		// Token: 0x04001722 RID: 5922
		private global::System.Windows.Forms.ToolStripButton cmdThemMoi;

		// Token: 0x04001723 RID: 5923
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04001724 RID: 5924
		private global::System.Windows.Forms.ToolStripButton cmdSua;

		// Token: 0x04001725 RID: 5925
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04001726 RID: 5926
		private global::System.Windows.Forms.ToolStripButton cmdXoa;

		// Token: 0x04001727 RID: 5927
		private global::System.Windows.Forms.ToolStripButton cmdThoat;

		// Token: 0x04001728 RID: 5928
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001729 RID: 5929
		private global::Janus.Windows.GridEX.GridEX grdKhoThuoc;

		// Token: 0x0400172A RID: 5930
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
	}
}
