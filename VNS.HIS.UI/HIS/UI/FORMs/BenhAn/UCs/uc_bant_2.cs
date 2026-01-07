using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using VNS.UCs;

namespace VNS.HIS.UI.Forms.BenhAn.UCs
{
	// Token: 0x02000060 RID: 96
	public class uc_bant_2 : UserControl
	{
		// Token: 0x06000696 RID: 1686 RVA: 0x000E673E File Offset: 0x000E493E
		public uc_bant_2()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x000E6758 File Offset: 0x000E4958
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x000E6790 File Offset: 0x000E4990
		private void InitializeComponent()
		{
			this.chkldvvKhac = new UICheckBox();
			this.vbLine2 = new VBLine();
			this.chkldvvGiamThiLuc = new UICheckBox();
			this.chkldvvKhat = new UICheckBox();
			this.chkldvvGay = new UICheckBox();
			this.chkldvvMetMoi = new UICheckBox();
			base.SuspendLayout();
			this.chkldvvKhac.CheckAlign = ContentAlignment.MiddleRight;
			this.chkldvvKhac.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkldvvKhac.Location = new Point(741, 29);
			this.chkldvvKhac.Name = "chkldvvKhac";
			this.chkldvvKhac.RightToLeft = RightToLeft.Yes;
			this.chkldvvKhac.Size = new Size(71, 23);
			this.chkldvvKhac.TabIndex = 589;
			this.chkldvvKhac.Text = "Khác";
			this.chkldvvKhac.TextAlignment = TextAlignment.Center;
			this.vbLine2._FontColor = Color.Black;
			this.vbLine2.BackColor = Color.Transparent;
			this.vbLine2.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = Color.Black;
			this.vbLine2.Location = new Point(4, 4);
			this.vbLine2.Margin = new Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new Size(971, 22);
			this.vbLine2.TabIndex = 590;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "II. LÝ DO VÀO VIỆN";
			this.chkldvvGiamThiLuc.CheckAlign = ContentAlignment.MiddleRight;
			this.chkldvvGiamThiLuc.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkldvvGiamThiLuc.Location = new Point(621, 29);
			this.chkldvvGiamThiLuc.Name = "chkldvvGiamThiLuc";
			this.chkldvvGiamThiLuc.RightToLeft = RightToLeft.Yes;
			this.chkldvvGiamThiLuc.Size = new Size(96, 23);
			this.chkldvvGiamThiLuc.TabIndex = 588;
			this.chkldvvGiamThiLuc.Text = "Giảm thị lực";
			this.chkldvvGiamThiLuc.TextAlignment = TextAlignment.Center;
			this.chkldvvKhat.CheckAlign = ContentAlignment.MiddleRight;
			this.chkldvvKhat.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkldvvKhat.Location = new Point(436, 29);
			this.chkldvvKhat.Name = "chkldvvKhat";
			this.chkldvvKhat.RightToLeft = RightToLeft.Yes;
			this.chkldvvKhat.Size = new Size(158, 23);
			this.chkldvvKhat.TabIndex = 587;
			this.chkldvvKhat.Text = "Khát nhiều, đái nhiều";
			this.chkldvvKhat.TextAlignment = TextAlignment.Center;
			this.chkldvvGay.CheckAlign = ContentAlignment.MiddleRight;
			this.chkldvvGay.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkldvvGay.Location = new Point(298, 29);
			this.chkldvvGay.Name = "chkldvvGay";
			this.chkldvvGay.RightToLeft = RightToLeft.Yes;
			this.chkldvvGay.Size = new Size(102, 23);
			this.chkldvvGay.TabIndex = 586;
			this.chkldvvGay.Text = "Gày sút cân";
			this.chkldvvGay.TextAlignment = TextAlignment.Center;
			this.chkldvvMetMoi.CheckAlign = ContentAlignment.MiddleRight;
			this.chkldvvMetMoi.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkldvvMetMoi.Location = new Point(181, 29);
			this.chkldvvMetMoi.Name = "chkldvvMetMoi";
			this.chkldvvMetMoi.RightToLeft = RightToLeft.Yes;
			this.chkldvvMetMoi.Size = new Size(85, 23);
			this.chkldvvMetMoi.TabIndex = 585;
			this.chkldvvMetMoi.Text = "Mệt Mỏi";
			this.chkldvvMetMoi.TextAlignment = TextAlignment.Center;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.chkldvvKhac);
			base.Controls.Add(this.vbLine2);
			base.Controls.Add(this.chkldvvGiamThiLuc);
			base.Controls.Add(this.chkldvvKhat);
			base.Controls.Add(this.chkldvvGay);
			base.Controls.Add(this.chkldvvMetMoi);
			base.Name = "uc_bant_2";
			base.Size = new Size(990, 60);
			base.ResumeLayout(false);
		}

		// Token: 0x04000C38 RID: 3128
		private IContainer components = null;

		// Token: 0x04000C39 RID: 3129
		public UICheckBox chkldvvKhac;

		// Token: 0x04000C3A RID: 3130
		private VBLine vbLine2;

		// Token: 0x04000C3B RID: 3131
		public UICheckBox chkldvvGiamThiLuc;

		// Token: 0x04000C3C RID: 3132
		public UICheckBox chkldvvKhat;

		// Token: 0x04000C3D RID: 3133
		public UICheckBox chkldvvGay;

		// Token: 0x04000C3E RID: 3134
		public UICheckBox chkldvvMetMoi;
	}
}
