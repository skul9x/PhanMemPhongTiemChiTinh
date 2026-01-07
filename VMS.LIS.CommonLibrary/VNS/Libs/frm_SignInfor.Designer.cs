namespace VNS.Libs
{
	// Token: 0x0200004A RID: 74
	public partial class frm_SignInfor : global::System.Windows.Forms.Form
	{
		// Token: 0x0600029D RID: 669 RVA: 0x00016954 File Offset: 0x00014B54
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0001698C File Offset: 0x00014B8C
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.Libs.frm_SignInfor));
			this.sysColor = new global::System.Windows.Forms.Label();
			this.cmdQuit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdOK = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkPortrait = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtTrinhky = new global::RicherTextBox.RicherTextBox();
			this.chkGhiLai = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtBaoCao = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.PricTure = new global::System.Windows.Forms.PictureBox();
			this.cmdUpdateAllUser = new global::Janus.Windows.EditControls.UIButton();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PricTure).BeginInit();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.sysColor.Font = new global::System.Drawing.Font("Arial", 14f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.sysColor.ForeColor = global::System.Drawing.Color.Maroon;
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1008, 61);
			this.sysColor.TabIndex = 0;
			this.sysColor.Text = "TÙY BIẾN TRÌNH KÝ CHO CÁC BÁO CÁO";
			this.sysColor.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdQuit.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdQuit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdQuit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdQuit.Image");
			this.cmdQuit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdQuit.Location = new global::System.Drawing.Point(506, 558);
			this.cmdQuit.Name = "cmdQuit";
			this.cmdQuit.Size = new global::System.Drawing.Size(137, 37);
			this.cmdQuit.TabIndex = 3;
			this.cmdQuit.Text = "Thoát";
			this.cmdQuit.ToolTipText = "Thoát Form hiện tại";
			this.cmdOK.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdOK.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdOK.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdOK.Image");
			this.cmdOK.Location = new global::System.Drawing.Point(360, 558);
			this.cmdOK.Name = "cmdOK";
			this.cmdOK.Size = new global::System.Drawing.Size(140, 37);
			this.cmdOK.TabIndex = 2;
			this.cmdOK.Text = "Chấp nhận";
			this.uiGroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox1.Controls.Add(this.chkPortrait);
			this.uiGroupBox1.Controls.Add(this.txtTrinhky);
			this.uiGroupBox1.Controls.Add(this.chkGhiLai);
			this.uiGroupBox1.Controls.Add(this.txtBaoCao);
			this.uiGroupBox1.Controls.Add(this.Label2);
			this.uiGroupBox1.Controls.Add(this.Label1);
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 61);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 489);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Thông tin trình ký";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.chkPortrait.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkPortrait.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPortrait.ForeColor = global::System.Drawing.Color.Navy;
			this.chkPortrait.Location = new global::System.Drawing.Point(287, 457);
			this.chkPortrait.Name = "chkPortrait";
			this.chkPortrait.Size = new global::System.Drawing.Size(97, 23);
			this.chkPortrait.TabIndex = 22;
			this.chkPortrait.Text = "Portrait?";
			this.chkPortrait.ToolTipText = "Thông tin sẽ được lưu lại cho báo cáo trên";
			this.txtTrinhky._AcceptsTab = true;
			this.txtTrinhky._Multiline = true;
			this.txtTrinhky._Readonly = false;
			this.txtTrinhky.AlignCenterVisible = true;
			this.txtTrinhky.AlignLeftVisible = true;
			this.txtTrinhky.AlignRightVisible = true;
			this.txtTrinhky.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTrinhky.BoldVisible = true;
			this.txtTrinhky.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTrinhky.BulletsVisible = true;
			this.txtTrinhky.ChooseFontVisible = true;
			this.txtTrinhky.FindReplaceVisible = true;
			this.txtTrinhky.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrinhky.FontColorVisible = true;
			this.txtTrinhky.FontFamilyVisible = true;
			this.txtTrinhky.FontSizeVisible = true;
			this.txtTrinhky.GroupAlignmentVisible = true;
			this.txtTrinhky.GroupBoldUnderlineItalicVisible = true;
			this.txtTrinhky.GroupFontColorVisible = true;
			this.txtTrinhky.GroupFontNameAndSizeVisible = true;
			this.txtTrinhky.GroupIndentationAndBulletsVisible = true;
			this.txtTrinhky.GroupInsertVisible = true;
			this.txtTrinhky.GroupSaveAndLoadVisible = true;
			this.txtTrinhky.GroupZoomVisible = true;
			this.txtTrinhky.INDENT = 10;
			this.txtTrinhky.IndentVisible = true;
			this.txtTrinhky.InsertPictureVisible = true;
			this.txtTrinhky.ItalicVisible = true;
			this.txtTrinhky.LoadVisible = true;
			this.txtTrinhky.Location = new global::System.Drawing.Point(105, 52);
			this.txtTrinhky.Margin = new global::System.Windows.Forms.Padding(3, 5, 3, 5);
			this.txtTrinhky.Name = "txtTrinhky";
			this.txtTrinhky.OutdentVisible = true;
			this.txtTrinhky.Rtf = "{\\rtf1\\ansi\\ansicpg1252\\deff0\\deflang1033{\\fonttbl{\\f0\\fnil\\fcharset204 Microsoft Sans Serif;}}\r\n\\viewkind4\\uc1\\pard\\f0\\fs18\\par\r\n}\r\n";
			this.txtTrinhky.SaveVisible = true;
			this.txtTrinhky.SelectionLength = 0;
			this.txtTrinhky.SeparatorAlignVisible = true;
			this.txtTrinhky.SeparatorBoldUnderlineItalicVisible = true;
			this.txtTrinhky.SeparatorFontColorVisible = true;
			this.txtTrinhky.SeparatorFontVisible = true;
			this.txtTrinhky.SeparatorIndentAndBulletsVisible = true;
			this.txtTrinhky.SeparatorInsertVisible = true;
			this.txtTrinhky.SeparatorSaveLoadVisible = true;
			this.txtTrinhky.Size = new global::System.Drawing.Size(876, 397);
			this.txtTrinhky.TabIndex = 21;
			this.txtTrinhky.ToolStripVisible = true;
			this.txtTrinhky.UnderlineVisible = true;
			this.txtTrinhky.WordWrapVisible = true;
			this.txtTrinhky.ZoomFactorTextVisible = true;
			this.txtTrinhky.ZoomInVisible = true;
			this.txtTrinhky.ZoomOutVisible = true;
			this.chkGhiLai.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkGhiLai.Checked = true;
			this.chkGhiLai.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkGhiLai.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkGhiLai.ForeColor = global::System.Drawing.Color.Navy;
			this.chkGhiLai.Location = new global::System.Drawing.Point(105, 457);
			this.chkGhiLai.Name = "chkGhiLai";
			this.chkGhiLai.Size = new global::System.Drawing.Size(251, 23);
			this.chkGhiLai.TabIndex = 4;
			this.chkGhiLai.Text = "Ghi lại cho lần sau dùng";
			this.chkGhiLai.ToolTipText = "Thông tin sẽ được lưu lại cho báo cáo trên";
			this.txtBaoCao.Enabled = false;
			this.txtBaoCao.Location = new global::System.Drawing.Point(105, 23);
			this.txtBaoCao.Name = "txtBaoCao";
			this.txtBaoCao.Size = new global::System.Drawing.Size(789, 21);
			this.txtBaoCao.TabIndex = 20;
			this.Label2.AutoSize = true;
			this.Label2.Location = new global::System.Drawing.Point(48, 52);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(49, 15);
			this.Label2.TabIndex = 12;
			this.Label2.Text = "Trình ký";
			this.Label1.AutoSize = true;
			this.Label1.Location = new global::System.Drawing.Point(22, 22);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(75, 15);
			this.Label1.TabIndex = 9;
			this.Label1.Text = "Tên báo cáo";
			this.PricTure.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.PricTure.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("PricTure.Image");
			this.PricTure.Location = new global::System.Drawing.Point(1, 0);
			this.PricTure.Name = "PricTure";
			this.PricTure.Size = new global::System.Drawing.Size(50, 55);
			this.PricTure.TabIndex = 14;
			this.PricTure.TabStop = false;
			this.cmdUpdateAllUser.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdUpdateAllUser.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUpdateAllUser.Image");
			this.cmdUpdateAllUser.Location = new global::System.Drawing.Point(63, 558);
			this.cmdUpdateAllUser.Name = "cmdUpdateAllUser";
			this.cmdUpdateAllUser.Size = new global::System.Drawing.Size(121, 28);
			this.cmdUpdateAllUser.TabIndex = 15;
			this.cmdUpdateAllUser.Text = "Update All User";
			this.cmdUpdateAllUser.Visible = false;
			this.cmdUpdateAllUser.Click += new global::System.EventHandler(this.cmdUpdateAllUser_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 605);
			base.Controls.Add(this.cmdUpdateAllUser);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.PricTure);
			base.Controls.Add(this.cmdOK);
			base.Controls.Add(this.cmdQuit);
			base.Controls.Add(this.sysColor);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_SignInfor";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin trình ký";
			base.ResizeEnd += new global::System.EventHandler(this.frm_SignInfor_ResizeEnd);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_SignInfor_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PricTure).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000114 RID: 276
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000115 RID: 277
		internal global::System.Windows.Forms.Label sysColor;

		// Token: 0x04000116 RID: 278
		private global::Janus.Windows.EditControls.UIButton cmdQuit;

		// Token: 0x04000117 RID: 279
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000118 RID: 280
		internal global::System.Windows.Forms.Label Label2;

		// Token: 0x04000119 RID: 281
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x0400011A RID: 282
		internal global::System.Windows.Forms.PictureBox PricTure;

		// Token: 0x0400011B RID: 283
		public global::Janus.Windows.GridEX.EditControls.EditBox txtBaoCao;

		// Token: 0x0400011C RID: 284
		public global::Janus.Windows.EditControls.UIButton cmdOK;

		// Token: 0x0400011D RID: 285
		public global::Janus.Windows.EditControls.UICheckBox chkGhiLai;

		// Token: 0x0400011E RID: 286
		public global::Janus.Windows.EditControls.UIButton cmdUpdateAllUser;

		// Token: 0x0400011F RID: 287
		public global::RicherTextBox.RicherTextBox txtTrinhky;

		// Token: 0x04000120 RID: 288
		public global::Janus.Windows.EditControls.UICheckBox chkPortrait;
	}
}
