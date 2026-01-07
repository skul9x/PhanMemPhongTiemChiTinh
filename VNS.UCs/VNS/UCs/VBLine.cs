using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VNS.UCs
{
	// Token: 0x0200000F RID: 15
	public class VBLine : UserControl
	{
		// Token: 0x06000109 RID: 265 RVA: 0x00006D40 File Offset: 0x00004F40
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00006D78 File Offset: 0x00004F78
		private void InitializeComponent()
		{
			this.Label1 = new Label();
			this.GroupBox1 = new GroupBox();
			base.SuspendLayout();
			this.Label1.AutoSize = true;
			this.Label1.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.Label1.Location = new Point(0, 1);
			this.Label1.Margin = new Padding(4, 0, 4, 0);
			this.Label1.Name = "Label1";
			this.Label1.Size = new Size(52, 15);
			this.Label1.TabIndex = 3;
			this.Label1.Text = "YourText";
			this.GroupBox1.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.GroupBox1.Location = new Point(0, 14);
			this.GroupBox1.Margin = new Padding(4);
			this.GroupBox1.Name = "GroupBox1";
			this.GroupBox1.Padding = new Padding(4);
			this.GroupBox1.Size = new Size(296, 2);
			this.GroupBox1.TabIndex = 2;
			this.GroupBox1.TabStop = false;
			base.AutoScaleDimensions = new SizeF(8f, 16f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.Transparent;
			base.Controls.Add(this.Label1);
			base.Controls.Add(this.GroupBox1);
			this.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.ForeColor = Color.FromArgb(64, 64, 64);
			base.Margin = new Padding(4);
			base.Name = "VBLine";
			base.Size = new Size(296, 22);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00006F76 File Offset: 0x00005176
		public VBLine()
		{
			this.InitializeComponent();
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00006F90 File Offset: 0x00005190
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00006FAD File Offset: 0x000051AD
		public string YourText
		{
			get
			{
				return this.Label1.Text;
			}
			set
			{
				this.Label1.Text = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00006FC0 File Offset: 0x000051C0
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00006FDD File Offset: 0x000051DD
		public Font FontText
		{
			get
			{
				return this.Label1.Font;
			}
			set
			{
				this.Label1.Font = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00006FF0 File Offset: 0x000051F0
		// (set) Token: 0x06000111 RID: 273 RVA: 0x0000700D File Offset: 0x0000520D
		public Color _FontColor
		{
			get
			{
				return this.Label1.ForeColor;
			}
			set
			{
				this.Label1.ForeColor = value;
			}
		}

		// Token: 0x0400006C RID: 108
		private IContainer components = null;

		// Token: 0x0400006D RID: 109
		internal Label Label1;

		// Token: 0x0400006E RID: 110
		internal GroupBox GroupBox1;
	}
}
