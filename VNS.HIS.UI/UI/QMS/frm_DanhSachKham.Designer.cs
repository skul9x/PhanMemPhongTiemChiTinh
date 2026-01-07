namespace VNS.UI.QMS
{
	// Token: 0x020000FB RID: 251
	public partial class frm_DanhSachKham : global::System.Windows.Forms.Form
	{
		// Token: 0x06001A78 RID: 6776 RVA: 0x00342BBC File Offset: 0x00340DBC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x00342BF4 File Offset: 0x00340DF4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.UI.QMS.frm_DanhSachKham));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.timer1 = new global::System.Windows.Forms.Timer(this.components);
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.lblBacSykham = new global::System.Windows.Forms.Label();
			this.timer2 = new global::System.Windows.Forms.Timer(this.components);
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 655);
			this.uiStatusBar1.Name = "uiStatusBar1";
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1003, 23);
			this.uiStatusBar1.TabIndex = 0;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.timer1.Tick += new global::System.EventHandler(this.timer1_Tick);
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.Location = new global::System.Drawing.Point(974, 655);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(29, 23);
			this.cmdCauHinh.TabIndex = 1;
			this.cmdCauHinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdCauHinh.Click += new global::System.EventHandler(this.cmdCauHinh_Click);
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1003, 655);
			this.panel1.TabIndex = 2;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel2;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel2.Controls.Add(this.lblBacSykham);
			this.splitContainer1.Size = new global::System.Drawing.Size(1003, 655);
			this.splitContainer1.SplitterDistance = 574;
			this.splitContainer1.TabIndex = 0;
			this.uiGroupBox1.Controls.Add(this.grdList);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1003, 574);
			this.uiGroupBox1.TabIndex = 2;
			this.uiGroupBox1.Text = "Danh sách bệnh nhân chờ khám bệnh";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.FocusStyle = global::Janus.Windows.GridEX.FocusStyle.Solid;
			this.grdList.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GridLineColor = global::System.Drawing.Color.Navy;
			this.grdList.GridLineStyle = global::Janus.Windows.GridEX.GridLineStyle.Solid;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.Location = new global::System.Drawing.Point(3, 19);
			this.grdList.Margin = new global::System.Windows.Forms.Padding(6);
			this.grdList.Name = "grdList";
			this.grdList.RowFormatStyle.ForeColor = global::System.Drawing.Color.DarkBlue;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.ScrollBarWidth = 17;
			this.grdList.Size = new global::System.Drawing.Size(997, 552);
			this.grdList.TabIndex = 0;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblBacSykham.BackColor = global::System.Drawing.SystemColors.Control;
			this.lblBacSykham.Font = new global::System.Drawing.Font("Arial", 36f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblBacSykham.ForeColor = global::System.Drawing.Color.Blue;
			this.lblBacSykham.Location = new global::System.Drawing.Point(123, 8);
			this.lblBacSykham.Name = "lblBacSykham";
			this.lblBacSykham.Size = new global::System.Drawing.Size(774, 62);
			this.lblBacSykham.TabIndex = 0;
			this.lblBacSykham.Text = "Bác sỹ: Nguyễn Thị Ngọc Bích";
			this.lblBacSykham.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.timer2.Tick += new global::System.EventHandler(this.timer2_Tick);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1003, 678);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.cmdCauHinh);
			base.Controls.Add(this.uiStatusBar1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_DanhSachKham";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh sách bệnh nhân chờ khám";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_DanhSachKham_Load);
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002B37 RID: 11063
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002B38 RID: 11064
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04002B39 RID: 11065
		private global::System.Windows.Forms.Timer timer1;

		// Token: 0x04002B3A RID: 11066
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x04002B3B RID: 11067
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002B3C RID: 11068
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04002B3D RID: 11069
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002B3E RID: 11070
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04002B3F RID: 11071
		private global::System.Windows.Forms.Label lblBacSykham;

		// Token: 0x04002B40 RID: 11072
		private global::System.Windows.Forms.Timer timer2;
	}
}
