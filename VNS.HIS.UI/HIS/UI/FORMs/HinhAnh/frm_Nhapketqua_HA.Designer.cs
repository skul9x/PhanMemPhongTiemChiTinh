namespace VNS.HIS.UI.Forms.HinhAnh
{
	// Token: 0x020000B7 RID: 183
	public partial class frm_Nhapketqua_HA : global::System.Windows.Forms.Form
	{
		// Token: 0x06000F51 RID: 3921 RVA: 0x001DD5C4 File Offset: 0x001DB7C4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x001DD5FC File Offset: 0x001DB7FC
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.HinhAnh.frm_Nhapketqua_HA));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.pnl = new global::System.Windows.Forms.Panel();
			this.txtsDesc = new global::RicherTextBox.RicherTextBox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.cmdSave);
			this.uiGroupBox1.Controls.Add(this.cmdExit);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 683);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 47);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.uiGroupBox1.Click += new global::System.EventHandler(this.uiGroupBox1_Click);
			this.cmdSave.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.Location = new global::System.Drawing.Point(402, 9);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(110, 35);
			this.cmdSave.TabIndex = 1;
			this.cmdSave.Text = "&Chấp nhận";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Location = new global::System.Drawing.Point(518, 9);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(110, 35);
			this.cmdExit.TabIndex = 0;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.pnl.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnl.Location = new global::System.Drawing.Point(0, 683);
			this.pnl.Name = "pnl";
			this.pnl.Size = new global::System.Drawing.Size(1008, 0);
			this.pnl.TabIndex = 1;
			this.txtsDesc.AlignCenterVisible = true;
			this.txtsDesc.AlignLeftVisible = true;
			this.txtsDesc.AlignRightVisible = true;
			this.txtsDesc.BoldVisible = true;
			this.txtsDesc.BulletsVisible = true;
			this.txtsDesc.ChooseFontVisible = true;
			this.txtsDesc.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txtsDesc.FindReplaceVisible = true;
			this.txtsDesc.FontColorVisible = true;
			this.txtsDesc.FontFamilyVisible = true;
			this.txtsDesc.FontSizeVisible = true;
			this.txtsDesc.GroupAlignmentVisible = true;
			this.txtsDesc.GroupBoldUnderlineItalicVisible = true;
			this.txtsDesc.GroupFontColorVisible = true;
			this.txtsDesc.GroupFontNameAndSizeVisible = true;
			this.txtsDesc.GroupIndentationAndBulletsVisible = true;
			this.txtsDesc.GroupInsertVisible = true;
			this.txtsDesc.GroupSaveAndLoadVisible = true;
			this.txtsDesc.GroupZoomVisible = false;
			this.txtsDesc.INDENT = 10;
			this.txtsDesc.IndentVisible = true;
			this.txtsDesc.InsertPictureVisible = true;
			this.txtsDesc.ItalicVisible = true;
			this.txtsDesc.LoadVisible = true;
			this.txtsDesc.Location = new global::System.Drawing.Point(0, 0);
			this.txtsDesc.Name = "txtsDesc";
			this.txtsDesc.OutdentVisible = true;
			this.txtsDesc.Rtf = "{\\rtf1\\ansi\\ansicpg1252\\deff0\\deflang1033{\\fonttbl{\\f0\\fnil\\fcharset204 Microsoft Sans Serif;}}\r\n\\viewkind4\\uc1\\pard\\f0\\fs18\\par\r\n}\r\n";
			this.txtsDesc.SaveVisible = true;
			this.txtsDesc.SeparatorAlignVisible = true;
			this.txtsDesc.SeparatorBoldUnderlineItalicVisible = true;
			this.txtsDesc.SeparatorFontColorVisible = true;
			this.txtsDesc.SeparatorFontVisible = true;
			this.txtsDesc.SeparatorIndentAndBulletsVisible = true;
			this.txtsDesc.SeparatorInsertVisible = true;
			this.txtsDesc.SeparatorSaveLoadVisible = true;
			this.txtsDesc.Size = new global::System.Drawing.Size(1008, 683);
			this.txtsDesc.TabIndex = 4;
			this.txtsDesc.ToolStripVisible = true;
			this.txtsDesc.UnderlineVisible = true;
			this.txtsDesc.WordWrapVisible = true;
			this.txtsDesc.ZoomFactorTextVisible = false;
			this.txtsDesc.ZoomInVisible = true;
			this.txtsDesc.ZoomOutVisible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.txtsDesc);
			base.Controls.Add(this.pnl);
			base.Controls.Add(this.uiGroupBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Name = "frm_Nhapketqua";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Soạn thảo văn bản";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_Nhapketqua_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_Nhapketqua_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040019CC RID: 6604
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040019CD RID: 6605
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040019CE RID: 6606
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040019CF RID: 6607
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040019D0 RID: 6608
		private global::System.Windows.Forms.Panel pnl;

		// Token: 0x040019D1 RID: 6609
		public global::RicherTextBox.RicherTextBox txtsDesc;
	}
}
