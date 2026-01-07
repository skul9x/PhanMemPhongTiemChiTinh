using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000B1 RID: 177
	internal class JNSBE : JNSD, JNSJ
	{
		// Token: 0x06000E87 RID: 3719 RVA: 0x00062504 File Offset: 0x00060704
		public JNSBE(Ribbon ribbon, JNSCV qaBarOwner) : base(null, ribbon, null)
		{
			this.a = ribbon;
			this.a = qaBarOwner;
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x0006251D File Offset: 0x0006071D
		public override void Invalidate()
		{
			if (this.a != null)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x00062532 File Offset: 0x00060732
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = 13;
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x0006253C File Offset: 0x0006073C
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.a = new Rectangle(left, top, width, itemHeight);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x00062550 File Offset: 0x00060750
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			if (this.Hot || this.Active)
			{
				if (this.Selected || this.Pushed)
				{
					JNSBL.c(g, this.a, colorScheme, true);
				}
				else
				{
					JNSBL.e(g, this.a, colorScheme, true);
				}
			}
			else if (this.Selected)
			{
				JNSBL.d(g, this.a, colorScheme, true);
			}
			Pen pen = new Pen(Color.FromArgb(130, Color.White));
			Pen pen2 = new Pen(colorScheme.bU);
			Rectangle rectangle = this.a;
			rectangle.Offset(0, 1);
			rectangle.Inflate(-1, -1);
			Rectangle a_ = rectangle;
			int num = rectangle.Width / 2;
			if (num % 2 == 0)
			{
				num--;
			}
			int num2 = num / 2 + 1;
			int num3 = rectangle.Top + (rectangle.Height - num2 - 2) / 2;
			int num4 = rectangle.X + (rectangle.Width - num) / 2;
			g.DrawLine(pen2, num4, num3, num4 + num - 1, num3);
			using (Pen pen3 = new Pen(Color.FromArgb(30, Color.White)))
			{
				g.DrawLine(pen3, num4, num3 + 1, num4 + num - 1, num3 + 1);
			}
			a_.Offset(0, 3);
			rectangle.Offset(0, 2);
			JNSDL.a(g, a_.Width, a_, 1, pen);
			JNSDL.a(g, rectangle.Width, rectangle, 1, pen2);
			pen.Dispose();
			pen2.Dispose();
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x000626D8 File Offset: 0x000608D8
		public override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.a();
			}
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x000626F0 File Offset: 0x000608F0
		public new void a()
		{
			if (this.a != null && !this.Active)
			{
				this.Active = true;
				this.a.a(this.a.PointToScreen(this, new Point(this.a.X, this.a.Bottom)), this.a.Size);
				this.Hot = false;
				this.Active = false;
			}
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x0006275F File Offset: 0x0006095F
		void JNSJ.DropDown(bool selectFirstItem)
		{
			this.a();
		}

		// Token: 0x0400073E RID: 1854
		private new JNSCV a;

		// Token: 0x0400073F RID: 1855
		private new Ribbon a;
	}
}
