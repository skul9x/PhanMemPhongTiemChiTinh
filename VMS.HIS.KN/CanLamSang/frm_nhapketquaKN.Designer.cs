namespace VMS.HIS.KN.CanLamSang
{
	// Token: 0x0200000C RID: 12
	public partial class frm_nhapketquaKN : global::System.Windows.Forms.Form
	{
		// Token: 0x060000EF RID: 239 RVA: 0x00018460 File Offset: 0x00016660
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00018498 File Offset: 0x00016698
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.HIS.KN.CanLamSang.frm_nhapketquaKN));
			global::Janus.Windows.GridEX.GridEXLayout grdKetqua_DesignTimeLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grpThongTinBN = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtDiaChi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cmdLamSach = new global::Janus.Windows.EditControls.UIButton();
			this.txtidchidinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.txtPatient_Name = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label23 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.chkSaveAndConfirm = new global::System.Windows.Forms.CheckBox();
			this.cmdConfirm = new global::Janus.Windows.EditControls.UIButton();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.grdKetqua = new global::Janus.Windows.GridEX.GridEX();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.ctxDelCLS = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuCancelResult = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.lblMessge = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinBN).BeginInit();
			this.grpThongTinBN.SuspendLayout();
			this.panel1.SuspendLayout();
			this.panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKetqua).BeginInit();
			this.ctxDelCLS.SuspendLayout();
			base.SuspendLayout();
			this.grpThongTinBN.Controls.Add(this.txtDiaChi);
			this.grpThongTinBN.Controls.Add(this.label1);
			this.grpThongTinBN.Controls.Add(this.cmdLamSach);
			this.grpThongTinBN.Controls.Add(this.txtidchidinh);
			this.grpThongTinBN.Controls.Add(this.label15);
			this.grpThongTinBN.Controls.Add(this.cmdSearch);
			this.grpThongTinBN.Controls.Add(this.txtPatient_Name);
			this.grpThongTinBN.Controls.Add(this.label23);
			this.grpThongTinBN.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpThongTinBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpThongTinBN.Location = new global::System.Drawing.Point(0, 0);
			this.grpThongTinBN.Name = "grpThongTinBN";
			this.grpThongTinBN.Size = new global::System.Drawing.Size(878, 74);
			this.grpThongTinBN.TabIndex = 1;
			this.grpThongTinBN.Text = "Thông tin tìm kiếm";
			this.grpThongTinBN.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.txtDiaChi.Location = new global::System.Drawing.Point(106, 44);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new global::System.Drawing.Size(662, 21);
			this.txtDiaChi.TabIndex = 30;
			this.txtDiaChi.TabStop = false;
			this.txtDiaChi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.label1.Location = new global::System.Drawing.Point(20, 47);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(80, 18);
			this.label1.TabIndex = 29;
			this.label1.Text = "Địa chỉ";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdLamSach.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdLamSach.Image = (global::System.Drawing.Image)resources.GetObject("cmdLamSach.Image");
			this.cmdLamSach.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdLamSach.Location = new global::System.Drawing.Point(890, 18);
			this.cmdLamSach.Name = "cmdLamSach";
			this.cmdLamSach.Size = new global::System.Drawing.Size(94, 45);
			this.cmdLamSach.TabIndex = 3;
			this.cmdLamSach.Text = "Làm sạch";
			this.txtidchidinh.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.txtidchidinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtidchidinh.Location = new global::System.Drawing.Point(106, 20);
			this.txtidchidinh.Name = "txtidchidinh";
			this.txtidchidinh.Size = new global::System.Drawing.Size(148, 21);
			this.txtidchidinh.TabIndex = 1;
			this.txtidchidinh.TabStop = false;
			this.toolTip1.SetToolTip(this.txtidchidinh, "Ctrl+F(F3)");
			this.txtidchidinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.label15.AutoSize = true;
			this.label15.Location = new global::System.Drawing.Point(37, 24);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(63, 15);
			this.label15.TabIndex = 15;
			this.label15.Text = "Id chỉ định";
			this.toolTip1.SetToolTip(this.label15, "Nhấn F4 để nhập mã lượt khám. Sau khi nhập gõ Enter để tìm kiếm");
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Image = (global::System.Drawing.Image)resources.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSearch.Location = new global::System.Drawing.Point(774, 18);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(94, 45);
			this.cmdSearch.TabIndex = 2;
			this.cmdSearch.Text = "Tìm kiếm";
			this.toolTip1.SetToolTip(this.cmdSearch, "Tìm kiếm cận lâm sàng Xé nghiệm để nhập kết quả(Ctrl+F hoặc F3)");
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.txtPatient_Name.Location = new global::System.Drawing.Point(382, 18);
			this.txtPatient_Name.Name = "txtPatient_Name";
			this.txtPatient_Name.ReadOnly = true;
			this.txtPatient_Name.Size = new global::System.Drawing.Size(386, 21);
			this.txtPatient_Name.TabIndex = 3;
			this.txtPatient_Name.TabStop = false;
			this.txtPatient_Name.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.label23.Location = new global::System.Drawing.Point(259, 21);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(117, 18);
			this.label23.TabIndex = 2;
			this.label23.Text = "Tên Khách hàng";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.panel1.Controls.Add(this.lblMessge);
			this.panel1.Controls.Add(this.cmdExit);
			this.panel1.Controls.Add(this.chkSaveAndConfirm);
			this.panel1.Controls.Add(this.cmdConfirm);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 511);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(878, 51);
			this.panel1.TabIndex = 2;
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)resources.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(759, 10);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(109, 30);
			this.cmdExit.TabIndex = 21;
			this.cmdExit.Text = "Thoát";
			this.toolTip1.SetToolTip(this.cmdExit, "Esc");
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.chkSaveAndConfirm.AutoSize = true;
			this.chkSaveAndConfirm.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkSaveAndConfirm.Location = new global::System.Drawing.Point(12, 19);
			this.chkSaveAndConfirm.Name = "chkSaveAndConfirm";
			this.chkSaveAndConfirm.Size = new global::System.Drawing.Size(296, 20);
			this.chkSaveAndConfirm.TabIndex = 20;
			this.chkSaveAndConfirm.Text = "Tự động xác nhận ngay sau khi nhập kết quả?";
			this.toolTip1.SetToolTip(this.chkSaveAndConfirm, "Tự động xác nhận ngay sau khi nhập kết quả");
			this.chkSaveAndConfirm.UseVisualStyleBackColor = true;
			this.cmdConfirm.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfirm.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfirm.Image = (global::System.Drawing.Image)resources.GetObject("cmdConfirm.Image");
			this.cmdConfirm.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdConfirm.Location = new global::System.Drawing.Point(644, 10);
			this.cmdConfirm.Name = "cmdConfirm";
			this.cmdConfirm.Size = new global::System.Drawing.Size(109, 30);
			this.cmdConfirm.TabIndex = 5;
			this.cmdConfirm.Text = "Xác nhận";
			this.toolTip1.SetToolTip(this.cmdConfirm, "Ctrl+S(hoặc Ctrl+A)");
			this.cmdConfirm.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdConfirm.Click += new global::System.EventHandler(this.cmdConfirm_Click);
			this.panel3.Controls.Add(this.grdKetqua);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel3.Location = new global::System.Drawing.Point(0, 74);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(878, 437);
			this.panel3.TabIndex = 4;
			this.grdKetqua.AlternatingColors = true;
			this.grdKetqua.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			grdKetqua_DesignTimeLayout.LayoutString = resources.GetString("grdKetqua_DesignTimeLayout.LayoutString");
			this.grdKetqua.DesignTimeLayout = grdKetqua_DesignTimeLayout;
			this.grdKetqua.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdKetqua.DynamicFiltering = true;
			this.grdKetqua.FilterMode = global::Janus.Windows.GridEX.FilterMode.Manual;
			this.grdKetqua.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdKetqua.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdKetqua.GroupByBoxVisible = false;
			this.grdKetqua.GroupMode = global::Janus.Windows.GridEX.GroupMode.Collapsed;
			this.grdKetqua.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdKetqua.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdKetqua.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKetqua.Location = new global::System.Drawing.Point(0, 0);
			this.grdKetqua.Name = "grdKetqua";
			this.grdKetqua.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKetqua.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdKetqua.SelectionMode = global::Janus.Windows.GridEX.SelectionMode.MultipleSelection;
			this.grdKetqua.Size = new global::System.Drawing.Size(878, 437);
			this.grdKetqua.TabIndex = 255;
			this.grdKetqua.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKetqua.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 224, 192);
			this.grdKetqua.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdKetqua.TotalRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdKetqua.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdKetqua.UseGroupRowSelector = true;
			this.grdKetqua.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdKetqua.FormattingRow += new global::Janus.Windows.GridEX.RowLoadEventHandler(this.grdKetqua_FormattingRow);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp:";
			this.ctxDelCLS.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuCancelResult,
				this.toolStripMenuItem1
			});
			this.ctxDelCLS.Name = "ctxDelCLS";
			this.ctxDelCLS.Size = new global::System.Drawing.Size(222, 54);
			this.mnuCancelResult.CheckOnClick = true;
			this.mnuCancelResult.Name = "mnuCancelResult";
			this.mnuCancelResult.Size = new global::System.Drawing.Size(221, 22);
			this.mnuCancelResult.Tag = "0";
			this.mnuCancelResult.Text = "Hủy kết quả CLS đang chọn";
			this.mnuCancelResult.Click += new global::System.EventHandler(this.mnuCancelResult_Click);
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(218, 6);
			this.lblMessge.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessge.ForeColor = global::System.Drawing.Color.DarkBlue;
			this.lblMessge.Location = new global::System.Drawing.Point(314, 15);
			this.lblMessge.Name = "lblMessge";
			this.lblMessge.Size = new global::System.Drawing.Size(324, 21);
			this.lblMessge.TabIndex = 634;
			this.lblMessge.Text = "lblMessge";
			this.lblMessge.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			this.AutoScroll = true;
			base.ClientSize = new global::System.Drawing.Size(878, 562);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.grpThongTinBN);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_nhapketquaKN";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Nhập kết quả kiểm nghiệm";
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTinBN).EndInit();
			this.grpThongTinBN.ResumeLayout(false);
			this.grpThongTinBN.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdKetqua).EndInit();
			this.ctxDelCLS.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000122 RID: 290
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000123 RID: 291
		private global::Janus.Windows.EditControls.UIGroupBox grpThongTinBN;

		// Token: 0x04000124 RID: 292
		internal global::Janus.Windows.EditControls.UIButton cmdLamSach;

		// Token: 0x04000125 RID: 293
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtidchidinh;

		// Token: 0x04000126 RID: 294
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04000127 RID: 295
		internal global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04000128 RID: 296
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatient_Name;

		// Token: 0x04000129 RID: 297
		private global::System.Windows.Forms.Label label23;

		// Token: 0x0400012A RID: 298
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400012B RID: 299
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x0400012C RID: 300
		private global::Janus.Windows.GridEX.GridEX grdKetqua;

		// Token: 0x0400012D RID: 301
		private global::System.Windows.Forms.CheckBox chkSaveAndConfirm;

		// Token: 0x0400012E RID: 302
		private global::Janus.Windows.EditControls.UIButton cmdConfirm;

		// Token: 0x0400012F RID: 303
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDiaChi;

		// Token: 0x04000130 RID: 304
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000131 RID: 305
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000132 RID: 306
		private global::System.Windows.Forms.ContextMenuStrip ctxDelCLS;

		// Token: 0x04000133 RID: 307
		private global::System.Windows.Forms.ToolStripMenuItem mnuCancelResult;

		// Token: 0x04000134 RID: 308
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04000135 RID: 309
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000136 RID: 310
		internal global::System.Windows.Forms.Label lblMessge;
	}
}
