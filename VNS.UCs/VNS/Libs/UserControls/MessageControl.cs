using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VNS.Libs.UserControls
{
	// Token: 0x0200001A RID: 26
	public class MessageControl : UserControl
	{
		// Token: 0x0600014C RID: 332 RVA: 0x00007E34 File Offset: 0x00006034
		public MessageControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00007E50 File Offset: 0x00006050
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00007E6D File Offset: 0x0000606D
		public string Title
		{
			get
			{
				return this.lblMessage.Text;
			}
			set
			{
				this.lblMessage.Text = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00007E80 File Offset: 0x00006080
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00007E9D File Offset: 0x0000609D
		public Image PicImg
		{
			get
			{
				return this.pictureBox.Image;
			}
			set
			{
				this.pictureBox.Image = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00007EAD File Offset: 0x000060AD
		public Color BackGroundColor
		{
			set
			{
				this.BackColor = value;
				this.lblMessage.BackColor = value;
				this.pictureBox.BackColor = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00007ED4 File Offset: 0x000060D4
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00007EF1 File Offset: 0x000060F1
		public Font TitleFont
		{
			get
			{
				return this.lblMessage.Font;
			}
			set
			{
				this.lblMessage.Font = value;
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00007F04 File Offset: 0x00006104
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00007F3C File Offset: 0x0000613C
		private void InitializeComponent()
		{
			this.lblMessage = new Label();
			this.pictureBox = new PictureBox();
			((ISupportInitialize)this.pictureBox).BeginInit();
			base.SuspendLayout();
			this.lblMessage.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lblMessage.ImageAlign = ContentAlignment.MiddleLeft;
			this.lblMessage.Location = new Point(86, 11);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new Size(550, 26);
			this.lblMessage.TabIndex = 0;
			this.lblMessage.Text = "lblMessage";
			this.pictureBox.Location = new Point(3, 3);
			this.pictureBox.Name = "pictureBox";
			this.pictureBox.Size = new Size(77, 42);
			this.pictureBox.TabIndex = 1;
			this.pictureBox.TabStop = false;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.pictureBox);
			base.Controls.Add(this.lblMessage);
			base.Name = "MessageControl";
			base.Size = new Size(660, 49);
			((ISupportInitialize)this.pictureBox).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000081 RID: 129
		private IContainer components = null;

		// Token: 0x04000082 RID: 130
		internal Label lblMessage;

		// Token: 0x04000083 RID: 131
		private PictureBox pictureBox;
	}
}
