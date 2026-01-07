using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VNS.Libs.Utilities.UserControls
{
	// Token: 0x02000002 RID: 2
	public class Banner : UserControl
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002088 File Offset: 0x00000288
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

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002310 File Offset: 0x00000510
		// (set) Token: 0x06000004 RID: 4 RVA: 0x0000232D File Offset: 0x0000052D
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002340 File Offset: 0x00000540
		// (set) Token: 0x06000006 RID: 6 RVA: 0x0000235D File Offset: 0x0000055D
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002370 File Offset: 0x00000570
		// (set) Token: 0x06000008 RID: 8 RVA: 0x0000238D File Offset: 0x0000058D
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000023A0 File Offset: 0x000005A0
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000023BD File Offset: 0x000005BD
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

		// Token: 0x17000005 RID: 5
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000023CD File Offset: 0x000005CD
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002400 File Offset: 0x00000600
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000241D File Offset: 0x0000061D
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002430 File Offset: 0x00000630
		// (set) Token: 0x0600000F RID: 15 RVA: 0x0000244D File Offset: 0x0000064D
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002460 File Offset: 0x00000660
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000247D File Offset: 0x0000067D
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

		// Token: 0x17000009 RID: 9
		// (set) Token: 0x06000012 RID: 18 RVA: 0x0000248D File Offset: 0x0000068D
		public Point ShortcutLocation
		{
			set
			{
				this.lblShortcutGuide.Location = value;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000249D File Offset: 0x0000069D
		public Banner()
		{
			this.InitializeComponent();
		}

		// Token: 0x04000001 RID: 1
		private IContainer components = null;

		// Token: 0x04000002 RID: 2
		private PictureBox picIcon;

		// Token: 0x04000003 RID: 3
		private Label lblTitle;

		// Token: 0x04000004 RID: 4
		private Label lblShortcutGuide;
	}
}
