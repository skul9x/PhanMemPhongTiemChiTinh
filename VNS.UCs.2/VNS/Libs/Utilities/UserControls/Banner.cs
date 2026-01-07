using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VNS.Libs.Utilities.UserControls
{
	// Token: 0x0200001B RID: 27
	public class Banner : UserControl
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000EF44 File Offset: 0x0000D144
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000EF61 File Offset: 0x0000D161
		public string Title
		{
			get
			{
				return this.lblTitle.Text;
			}
			set
			{
				this.lblTitle.Text = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000EF74 File Offset: 0x0000D174
		// (set) Token: 0x06000251 RID: 593 RVA: 0x0000EF91 File Offset: 0x0000D191
		public string ShortcutGuide
		{
			get
			{
				return this.lblShortcutGuide.Text;
			}
			set
			{
				this.lblShortcutGuide.Text = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000EFA4 File Offset: 0x0000D1A4
		// (set) Token: 0x06000253 RID: 595 RVA: 0x0000EFC1 File Offset: 0x0000D1C1
		public PictureBoxSizeMode PicImgSizemode
		{
			get
			{
				return this.picIcon.SizeMode;
			}
			set
			{
				this.picIcon.SizeMode = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000EFD4 File Offset: 0x0000D1D4
		// (set) Token: 0x06000255 RID: 597 RVA: 0x0000EFF1 File Offset: 0x0000D1F1
		public Image PicImg
		{
			get
			{
				return this.picIcon.Image;
			}
			set
			{
				this.picIcon.Image = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000F001 File Offset: 0x0000D201
		public Color BackGroundColor
		{
			set
			{
				this.BackColor = value;
				this.lblShortcutGuide.BackColor = value;
				this.lblTitle.BackColor = value;
				this.picIcon.BackColor = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000F034 File Offset: 0x0000D234
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000F051 File Offset: 0x0000D251
		public Font TitleFont
		{
			get
			{
				return this.lblTitle.Font;
			}
			set
			{
				this.lblTitle.Font = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000F064 File Offset: 0x0000D264
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000F081 File Offset: 0x0000D281
		public Font ShortcutFont
		{
			get
			{
				return this.lblShortcutGuide.Font;
			}
			set
			{
				this.lblShortcutGuide.Font = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000F094 File Offset: 0x0000D294
		// (set) Token: 0x0600025C RID: 604 RVA: 0x0000F0B1 File Offset: 0x0000D2B1
		public ContentAlignment ShortcutAlignment
		{
			get
			{
				return this.lblShortcutGuide.TextAlign;
			}
			set
			{
				this.lblShortcutGuide.TextAlign = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000F0C1 File Offset: 0x0000D2C1
		public Point ShortcutLocation
		{
			set
			{
				this.lblShortcutGuide.Location = value;
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000F0D1 File Offset: 0x0000D2D1
		public Banner()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000F0F4 File Offset: 0x0000D2F4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000F12C File Offset: 0x0000D32C
		private void InitializeComponent()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Banner));
			this.picIcon = new PictureBox();
			this.lblTitle = new Label();
			this.lblShortcutGuide = new Label();
			((ISupportInitialize)this.picIcon).BeginInit();
			base.SuspendLayout();
			this.picIcon.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left);
			this.picIcon.Image = (Image)componentResourceManager.GetObject("picIcon.Image");
			this.picIcon.Location = new Point(6, 3);
			this.picIcon.Name = "picIcon";
			this.picIcon.Size = new Size(47, 38);
			this.picIcon.TabIndex = 0;
			this.picIcon.TabStop = false;
			this.lblTitle.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.lblTitle.Font = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblTitle.Location = new Point(0, 1);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new Size(616, 23);
			this.lblTitle.TabIndex = 1;
			this.lblTitle.Text = "Title";
			this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
			this.lblShortcutGuide.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.lblShortcutGuide.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lblShortcutGuide.Location = new Point(3, 22);
			this.lblShortcutGuide.Name = "lblShortcutGuide";
			this.lblShortcutGuide.Size = new Size(612, 20);
			this.lblShortcutGuide.TabIndex = 2;
			this.lblShortcutGuide.Text = "Shortcut Guide";
			this.lblShortcutGuide.TextAlign = ContentAlignment.MiddleCenter;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.BorderStyle = BorderStyle.FixedSingle;
			base.Controls.Add(this.picIcon);
			base.Controls.Add(this.lblTitle);
			base.Controls.Add(this.lblShortcutGuide);
			base.Name = "Banner";
			base.Size = new Size(619, 44);
			((ISupportInitialize)this.picIcon).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040000EE RID: 238
		private IContainer components = null;

		// Token: 0x040000EF RID: 239
		private PictureBox picIcon;

		// Token: 0x040000F0 RID: 240
		private Label lblTitle;

		// Token: 0x040000F1 RID: 241
		private Label lblShortcutGuide;
	}
}
