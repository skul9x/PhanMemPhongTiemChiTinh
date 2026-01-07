using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VNS.Libs.UserControls
{
	// Token: 0x02000024 RID: 36
	public class MessageControl : UserControl
	{
		// Token: 0x060002B5 RID: 693 RVA: 0x0001221B File Offset: 0x0001041B
		public MessageControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x00012234 File Offset: 0x00010434
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x00012251 File Offset: 0x00010451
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

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x00012264 File Offset: 0x00010464
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x00012281 File Offset: 0x00010481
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

		// Token: 0x170000BD RID: 189
		// (set) Token: 0x060002BA RID: 698 RVA: 0x00012291 File Offset: 0x00010491
		public Color BackGroundColor
		{
			set
			{
				this.BackColor = value;
				this.lblMessage.BackColor = value;
				this.pictureBox.BackColor = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002BB RID: 699 RVA: 0x000122B8 File Offset: 0x000104B8
		// (set) Token: 0x060002BC RID: 700 RVA: 0x000122D5 File Offset: 0x000104D5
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

		// Token: 0x060002BD RID: 701 RVA: 0x000122E8 File Offset: 0x000104E8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00012320 File Offset: 0x00010520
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

		// Token: 0x04000120 RID: 288
		private IContainer components = null;

		// Token: 0x04000121 RID: 289
		internal Label lblMessage;

		// Token: 0x04000122 RID: 290
		private PictureBox pictureBox;
	}
}
