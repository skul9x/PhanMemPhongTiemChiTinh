using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VNS.UCs
{
	// Token: 0x0200002C RID: 44
	public class VBLine : UserControl
	{
		// Token: 0x060002EE RID: 750 RVA: 0x00012FA2 File Offset: 0x000111A2
		public VBLine()
		{
			this.InitializeComponent();
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00012FBC File Offset: 0x000111BC
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x00012FD9 File Offset: 0x000111D9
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

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00012FEC File Offset: 0x000111EC
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00013009 File Offset: 0x00011209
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

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0001301C File Offset: 0x0001121C
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00013039 File Offset: 0x00011239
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

		// Token: 0x060002F5 RID: 757 RVA: 0x0001304C File Offset: 0x0001124C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00013084 File Offset: 0x00011284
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
			this.Label1.Size = new Size(54, 15);
			this.Label1.TabIndex = 3;
			this.Label1.Text = "YourText";
			this.GroupBox1.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.GroupBox1.Location = new Point(0, 14);
			this.GroupBox1.Margin = new Padding(4);
			this.GroupBox1.Name = "GroupBox1";
			this.GroupBox1.Padding = new Padding(4);
			this.GroupBox1.Size = new Size(259, 2);
			this.GroupBox1.TabIndex = 2;
			this.GroupBox1.TabStop = false;
			base.AutoScaleDimensions = new SizeF(7f, 16f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.Transparent;
			base.Controls.Add(this.Label1);
			base.Controls.Add(this.GroupBox1);
			this.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.ForeColor = SystemColors.WindowText;
			base.Margin = new Padding(4);
			base.Name = "VBLine";
			base.Size = new Size(259, 22);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000139 RID: 313
		private IContainer components = null;

		// Token: 0x0400013A RID: 314
		internal Label Label1;

		// Token: 0x0400013B RID: 315
		internal GroupBox GroupBox1;
	}
}
