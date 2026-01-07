using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Janus.Windows.Common;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000011 RID: 17
	internal class JNSK
	{
		// Token: 0x06000294 RID: 660 RVA: 0x00012557 File Offset: 0x00010757
		internal JNSK(Office2007ColorScheme officeColorScheme, Color officeCustomColor)
		{
			if (officeColorScheme == Office2007ColorScheme.Default)
			{
				officeColorScheme = JNSE.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (officeCustomColor.IsEmpty)
			{
				officeCustomColor = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			this.a = officeColorScheme;
			this.k = officeCustomColor;
			this.a();
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00012594 File Offset: 0x00010794
		private void a()
		{
			this.f = Color.FromArgb(255, 231, 162);
			this.g = Color.FromArgb(255, 189, 105);
			switch (this.a)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				this.b = Color.FromArgb(101, 147, 207);
				this.a = Color.FromArgb(118, 153, 199);
				this.c = Color.FromArgb(184, 207, 233);
				this.d = Color.FromArgb(144, 182, 234);
				this.e = Color.FromArgb(116, 149, 194);
				this.h = Color.FromArgb(213, 228, 242);
				this.i = Color.FromArgb(154, 198, 255);
				this.j = Color.FromArgb(173, 209, 255);
				return;
			case Office2007ColorScheme.Silver:
				this.b = Color.FromArgb(134, 134, 134);
				this.a = Color.FromArgb(198, 201, 210);
				this.c = Color.FromArgb(178, 183, 194);
				this.d = Color.FromArgb(205, 211, 215);
				this.e = Color.FromArgb(174, 180, 186);
				this.h = Color.FromArgb(238, 238, 244);
				this.i = Color.FromArgb(110, 109, 143);
				this.j = Color.FromArgb(197, 199, 209);
				return;
			case Office2007ColorScheme.Black:
				this.b = Color.FromArgb(137, 137, 137);
				this.a = Color.FromArgb(188, 191, 200);
				this.c = Color.FromArgb(158, 160, 160);
				this.d = Color.FromArgb(117, 118, 118);
				this.e = Color.FromArgb(60, 60, 60);
				this.h = Color.FromArgb(235, 235, 235);
				this.i = Color.FromArgb(110, 109, 143);
				this.j = Color.FromArgb(199, 203, 209);
				return;
			case Office2007ColorScheme.Custom:
				this.a(this.k);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0001284C File Offset: 0x00010A4C
		private void a(Color A_1)
		{
			float brightness = A_1.GetBrightness();
			if ((double)brightness <= 0.25)
			{
				this.b(A_1);
				return;
			}
			if ((double)brightness >= 0.75)
			{
				this.c(A_1);
				return;
			}
			this.d(A_1);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00012894 File Offset: 0x00010A94
		private void b(Color A_1)
		{
			Color a_ = A_1;
			A_1 = JNSE.a(A_1, Color.White, 40);
			Color a_2 = A_1;
			Color color = JNSE.a(a_, Color.White, 25);
			this.b = color;
			this.a = a_2;
			this.c = JNSE.a(A_1, Color.White, 60);
			this.d = JNSE.a(A_1, Color.White, 55);
			this.e = JNSE.a(A_1, Color.White, 5);
			this.h = JNSE.a(a_2, Color.White, 80);
			this.i = JNSE.a(a_2, Color.Black, 15);
			this.j = JNSE.a(A_1, Color.White, 35);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00012944 File Offset: 0x00010B44
		private void c(Color A_1)
		{
			Color a_ = A_1;
			if ((double)A_1.GetBrightness() > 0.95)
			{
				A_1 = JNSE.a(A_1, Color.Black, 30);
			}
			else
			{
				A_1 = JNSE.a(A_1, Color.Black, 10);
			}
			Color color = JNSE.a(A_1, Color.Black, 10);
			this.b = color;
			this.a = a_;
			this.c = JNSE.a(A_1, Color.White, 60);
			this.d = JNSE.a(A_1, Color.White, 55);
			this.e = JNSE.a(A_1, Color.White, 5);
			this.h = JNSE.a(a_, Color.White, 80);
			this.i = JNSE.a(a_, Color.Black, 15);
			this.j = JNSE.a(A_1, Color.White, 35);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00012A14 File Offset: 0x00010C14
		private void d(Color A_1)
		{
			Color a_ = JNSE.a(A_1, Color.White, 25);
			this.b = A_1;
			this.a = a_;
			this.c = JNSE.a(A_1, Color.White, 60);
			this.d = JNSE.a(A_1, Color.White, 55);
			this.e = JNSE.a(A_1, Color.White, 5);
			this.h = JNSE.a(a_, Color.White, 80);
			this.i = JNSE.a(a_, Color.Black, 15);
			this.j = JNSE.a(A_1, Color.White, 35);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00012AB0 File Offset: 0x00010CB0
		public void a(Graphics A_1, Rectangle A_2, Rectangle A_3)
		{
			using (Brush brush = new SolidBrush(this.a))
			{
				A_1.FillRectangle(brush, A_3);
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00012AF0 File Offset: 0x00010CF0
		public void a(Graphics A_1, Rectangle A_2, bool A_3, HeaderRoundCorners A_4)
		{
			int num = 4;
			GraphicsPath graphicsPath = JNSE.a(A_2, A_4, num);
			RectangleF bounds = graphicsPath.GetBounds();
			Rectangle rect = new Rectangle((int)bounds.Left, (int)bounds.Top, (int)bounds.Width, (int)bounds.Height);
			if (rect.Height == 0 || rect.Width == 0)
			{
				return;
			}
			rect.Y--;
			rect.Height++;
			rect.X--;
			rect.Width++;
			Brush brush;
			if (!A_3)
			{
				brush = new SolidBrush(this.c);
			}
			else
			{
				brush = new LinearGradientBrush(rect, this.d, this.e, LinearGradientMode.Vertical);
			}
			if (A_4 == HeaderRoundCorners.None)
			{
				A_1.FillRectangle(brush, A_2);
			}
			else
			{
				SmoothingMode smoothingMode = A_1.SmoothingMode;
				A_1.SmoothingMode = SmoothingMode.AntiAlias;
				Pen pen = new Pen(brush);
				A_1.FillPath(brush, graphicsPath);
				A_1.DrawPath(pen, graphicsPath);
				pen.Width = 4f;
				if (A_4 == HeaderRoundCorners.Left || A_4 == HeaderRoundCorners.Both)
				{
					A_1.DrawLine(pen, A_2.Left + 1, A_2.Top + num, A_2.Left + num, A_2.Top + 1);
				}
				if (A_4 == HeaderRoundCorners.Right || A_4 == HeaderRoundCorners.Both)
				{
					A_1.DrawLine(pen, A_2.Right - num - 1, A_2.Top + 1, A_2.Right - 2, A_2.Top + num);
				}
				A_1.SmoothingMode = smoothingMode;
				pen.Dispose();
				graphicsPath.Dispose();
			}
			brush.Dispose();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00012C84 File Offset: 0x00010E84
		public void a(Graphics A_1, Rectangle A_2, Rectangle A_3, bool A_4, bool A_5)
		{
			if (A_3.Height <= 0 || A_3.Width <= 0)
			{
				return;
			}
			using (Brush brush = new SolidBrush(this.h))
			{
				A_1.FillRectangle(brush, A_3);
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00012CD8 File Offset: 0x00010ED8
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			if (!A_4 || !A_3)
			{
				return;
			}
			if (A_2.Width > 0 && A_2.Height > 0)
			{
				using (Brush brush = new SolidBrush(this.f))
				{
					A_1.FillRectangle(brush, A_2);
				}
				using (Pen pen = new Pen(this.g))
				{
					JNSE.a(A_1, pen, A_2);
				}
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00012D60 File Offset: 0x00010F60
		public Rectangle a(Graphics A_1, Rectangle A_2)
		{
			using (Pen pen = new Pen(this.b))
			{
				A_2 = JNSE.a(A_1, pen, A_2);
			}
			return A_2;
		}

		// Token: 0x040000FC RID: 252
		private Color a;

		// Token: 0x040000FD RID: 253
		private Color b;

		// Token: 0x040000FE RID: 254
		private Color c;

		// Token: 0x040000FF RID: 255
		private Color d;

		// Token: 0x04000100 RID: 256
		private Color e;

		// Token: 0x04000101 RID: 257
		private Color f;

		// Token: 0x04000102 RID: 258
		private Color g;

		// Token: 0x04000103 RID: 259
		private Color h;

		// Token: 0x04000104 RID: 260
		public Color i;

		// Token: 0x04000105 RID: 261
		public Color j;

		// Token: 0x04000106 RID: 262
		private Office2007ColorScheme a;

		// Token: 0x04000107 RID: 263
		private Color k;
	}
}
