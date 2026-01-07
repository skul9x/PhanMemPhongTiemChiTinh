using System;
using System.Drawing;
using System.Windows.Forms;

namespace Aspose.Words.NS084
{
	// Token: 0x02000625 RID: 1573
	internal class c00069c
	{
		// Token: 0x06003BA7 RID: 15271 RVA: 0x0013E570 File Offset: 0x0013C770
		public c00069c(Control control)
		{
			this.f000099 = control;
			this.m001234(this.f000099);
		}

		// Token: 0x06003BA8 RID: 15272 RVA: 0x0013E598 File Offset: 0x0013C798
		private void m001234(Control p0)
		{
			p0.MouseDown += this.m001237;
			p0.MouseUp += this.m001236;
			p0.MouseMove += this.m001235;
			foreach (object obj in p0.Controls)
			{
				Control p = (Control)obj;
				this.m001234(p);
			}
		}

		// Token: 0x06003BA9 RID: 15273 RVA: 0x0013E628 File Offset: 0x0013C828
		private void m001235(object p0, MouseEventArgs p1)
		{
			this.f001dcc = Control.MousePosition.X - this.f001dcb.X;
			this.f001dcd = Control.MousePosition.Y - this.f001dcb.Y;
			if (MouseButtons.Middle == Control.MouseButtons && 0 < this.f001dcb.X)
			{
				this.f000099.Location = new Point(this.f001dca.X + this.f001dcc, this.f001dca.Y + this.f001dcd);
				return;
			}
			if (MouseButtons.Right == Control.MouseButtons && this.f000099 is Form)
			{
				Form form = (Form)this.f000099;
				double num = (double)form.ClientSize.Width;
				double num2 = num / 10.0;
				double num3 = Math.Max(0.0, Math.Min(num - num2, (double)p1.X - num2));
				form.Opacity = Math.Max(0.10000000149011612, num3 / (num - 2.0 * num2));
			}
		}

		// Token: 0x06003BAA RID: 15274 RVA: 0x0013E754 File Offset: 0x0013C954
		private void m001236(object p0, MouseEventArgs p1)
		{
			this.f001dcb = new Point(-1, -1);
		}

		// Token: 0x06003BAB RID: 15275 RVA: 0x0013E764 File Offset: 0x0013C964
		private void m001237(object p0, MouseEventArgs p1)
		{
			this.f001dcb = Control.MousePosition;
			this.f001dca = this.f000099.Location;
		}

		// Token: 0x04002B6A RID: 11114
		private readonly Control f000099;

		// Token: 0x04002B6B RID: 11115
		internal Point f001dca;

		// Token: 0x04002B6C RID: 11116
		internal Point f001dcb = new Point(-1, -1);

		// Token: 0x04002B6D RID: 11117
		internal int f001dcc;

		// Token: 0x04002B6E RID: 11118
		internal int f001dcd;
	}
}
