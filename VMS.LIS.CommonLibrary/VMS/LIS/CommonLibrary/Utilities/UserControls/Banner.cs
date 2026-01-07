using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VMS.LIS.CommonLibrary.Utilities.UserControls
{
	// Token: 0x02000091 RID: 145
	public class Banner : UserControl
	{
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0002772C File Offset: 0x0002592C
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x00027749 File Offset: 0x00025949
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

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x0002775C File Offset: 0x0002595C
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x00027779 File Offset: 0x00025979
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

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x0002778C File Offset: 0x0002598C
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x000277A9 File Offset: 0x000259A9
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

		// Token: 0x170001F2 RID: 498
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x000277B9 File Offset: 0x000259B9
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

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x000277EC File Offset: 0x000259EC
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x00027809 File Offset: 0x00025A09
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

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x0002781C File Offset: 0x00025A1C
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x00027839 File Offset: 0x00025A39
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

		// Token: 0x06000746 RID: 1862 RVA: 0x00027849 File Offset: 0x00025A49
		public Banner()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00027864 File Offset: 0x00025A64
		protected new void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0002789C File Offset: 0x00025A9C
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
			this.picIcon.Location = new Point(6, 0);
			this.picIcon.Name = "picIcon";
			this.picIcon.Size = new Size(64, 64);
			this.picIcon.SizeMode = PictureBoxSizeMode.StretchImage;
			this.picIcon.TabIndex = 0;
			this.picIcon.TabStop = false;
			this.lblTitle.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.lblTitle.Font = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblTitle.Location = new Point(0, 0);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new Size(618, 40);
			this.lblTitle.TabIndex = 1;
			this.lblTitle.Text = "Title";
			this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
			this.lblShortcutGuide.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.lblShortcutGuide.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lblShortcutGuide.Location = new Point(3, 39);
			this.lblShortcutGuide.Name = "lblShortcutGuide";
			this.lblShortcutGuide.Size = new Size(614, 22);
			this.lblShortcutGuide.TabIndex = 2;
			this.lblShortcutGuide.Text = "Shortcut Guide";
			this.lblShortcutGuide.TextAlign = ContentAlignment.MiddleCenter;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.picIcon);
			base.Controls.Add(this.lblShortcutGuide);
			base.Controls.Add(this.lblTitle);
			base.Name = "Banner";
			base.Size = new Size(621, 68);
			((ISupportInitialize)this.picIcon).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000429 RID: 1065
		private IContainer components = null;

		// Token: 0x0400042A RID: 1066
		private PictureBox picIcon;

		// Token: 0x0400042B RID: 1067
		private Label lblTitle;

		// Token: 0x0400042C RID: 1068
		private Label lblShortcutGuide;
	}
}
