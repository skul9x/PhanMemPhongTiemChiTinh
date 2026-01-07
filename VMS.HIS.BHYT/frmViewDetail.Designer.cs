namespace VMS.HIS.BHYT
{
	// Token: 0x02000003 RID: 3
	public partial class frmViewDetail : global::System.Windows.Forms.Form
	{
		// Token: 0x0600000B RID: 11 RVA: 0x0000351C File Offset: 0x0000171C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00003554 File Offset: 0x00001754
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.BHYT.frmViewDetail));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.ribbonStatusBar1 = new global::Janus.Windows.Ribbon.RibbonStatusBar();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.gridThuoc = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.gridDVKT = new global::Janus.Windows.GridEX.GridEX();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.gridThuoc).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.gridDVKT).BeginInit();
			base.SuspendLayout();
			this.ribbonStatusBar1.ImageSize = new global::System.Drawing.Size(16, 16);
			this.ribbonStatusBar1.Location = new global::System.Drawing.Point(0, 644);
			this.ribbonStatusBar1.Name = "ribbonStatusBar1";
			this.ribbonStatusBar1.Office2007CustomColor = global::System.Drawing.Color.Empty;
			this.ribbonStatusBar1.ShowToolTips = false;
			this.ribbonStatusBar1.Size = new global::System.Drawing.Size(1025, 23);
			this.ribbonStatusBar1.SuperTipComponent.AutoPopDelay = 2000;
			this.ribbonStatusBar1.SuperTipComponent.ImageList = null;
			this.ribbonStatusBar1.TabIndex = 0;
			this.ribbonStatusBar1.Text = "ribbonStatusBar1";
			this.ribbonStatusBar1.UseCompatibleTextRendering = false;
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1025, 644);
			this.panel1.TabIndex = 1;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
			this.splitContainer1.Size = new global::System.Drawing.Size(1025, 644);
			this.splitContainer1.SplitterDistance = 86;
			this.splitContainer1.TabIndex = 0;
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1025, 86);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "XML1 (Thông tin người bệnh)";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.None;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 19);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(1019, 64);
			this.grdList.TabIndex = 2;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdList.CellUpdated += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.grdList_CellUpdated);
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer2.Panel2.Controls.Add(this.uiGroupBox3);
			this.splitContainer2.Size = new global::System.Drawing.Size(1025, 554);
			this.splitContainer2.SplitterDistance = 279;
			this.splitContainer2.TabIndex = 0;
			this.uiGroupBox1.Controls.Add(this.gridThuoc);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1025, 279);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "XML2 (Thông tin thuốc và chế phẩm máu)";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.gridThuoc.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân</FilterRowInfoText></LocalizableData>";
			gridEXLayout2.LayoutString = componentResourceManager.GetString("gridThuoc_DesignTimeLayout.LayoutString");
			this.gridThuoc.DesignTimeLayout = gridEXLayout2;
			this.gridThuoc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.gridThuoc.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.gridThuoc.GroupByBoxVisible = false;
			this.gridThuoc.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.gridThuoc.Location = new global::System.Drawing.Point(3, 19);
			this.gridThuoc.Name = "gridThuoc";
			this.gridThuoc.RecordNavigator = true;
			this.gridThuoc.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.gridThuoc.Size = new global::System.Drawing.Size(1019, 257);
			this.gridThuoc.TabIndex = 3;
			this.gridThuoc.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.gridThuoc.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.gridThuoc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.gridThuoc.CellUpdated += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.gridThuoc_CellUpdated);
			this.uiGroupBox3.Controls.Add(this.gridDVKT);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(1025, 271);
			this.uiGroupBox3.TabIndex = 1;
			this.uiGroupBox3.Text = "XML3 (Thông tin dịch vụ kỹ thuật và VTYT tiêu hao)";
			this.uiGroupBox3.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.gridDVKT.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân</FilterRowInfoText></LocalizableData>";
			gridEXLayout3.LayoutString = componentResourceManager.GetString("gridDVKT_DesignTimeLayout.LayoutString");
			this.gridDVKT.DesignTimeLayout = gridEXLayout3;
			this.gridDVKT.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.gridDVKT.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.gridDVKT.GroupByBoxVisible = false;
			this.gridDVKT.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.gridDVKT.Location = new global::System.Drawing.Point(3, 19);
			this.gridDVKT.Name = "gridDVKT";
			this.gridDVKT.RecordNavigator = true;
			this.gridDVKT.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.gridDVKT.Size = new global::System.Drawing.Size(1019, 249);
			this.gridDVKT.TabIndex = 3;
			this.gridDVKT.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.gridDVKT.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.gridDVKT.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.gridDVKT.CellUpdated += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.gridDVKT_CellUpdated);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1025, 667);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.ribbonStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmViewDetail";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "THÔNG TIN XML";
			base.Load += new global::System.EventHandler(this.frmViewDetail_Load);
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.gridThuoc).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.gridDVKT).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400000B RID: 11
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400000C RID: 12
		private global::Janus.Windows.Ribbon.RibbonStatusBar ribbonStatusBar1;

		// Token: 0x0400000D RID: 13
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400000E RID: 14
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400000F RID: 15
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x04000010 RID: 16
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000011 RID: 17
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000012 RID: 18
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04000013 RID: 19
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000014 RID: 20
		private global::Janus.Windows.GridEX.GridEX gridThuoc;

		// Token: 0x04000015 RID: 21
		private global::Janus.Windows.GridEX.GridEX gridDVKT;
	}
}
