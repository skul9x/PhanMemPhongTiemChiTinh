using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Janus.Windows.Common;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000019 RID: 25
	internal class JNSM
	{
		// Token: 0x0600027D RID: 637 RVA: 0x0000E887 File Offset: 0x0000CA87
		internal JNSM(Office2007ColorScheme colorScheme, Color customColor)
		{
			if (colorScheme == Office2007ColorScheme.Default)
			{
				colorScheme = VisualStyleManager.DefaultOffice2007ColorScheme;
			}
			if (customColor.IsEmpty)
			{
				customColor = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			this.a = colorScheme;
			this.a = customColor;
			this.a();
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000E8BD File Offset: 0x0000CABD
		internal Office2007ColorScheme a()
		{
			return this.a;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000E8C5 File Offset: 0x0000CAC5
		internal void a(Office2007ColorScheme A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000E8DD File Offset: 0x0000CADD
		internal Color a()
		{
			return this.a;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000E8E5 File Offset: 0x0000CAE5
		internal void a(Color A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000E904 File Offset: 0x0000CB04
		internal void a()
		{
			this.h = Color.FromArgb(255, 189, 105);
			this.g = Color.FromArgb(251, 140, 60);
			this.j = Color.FromArgb(251, 200, 79);
			this.k = Color.FromArgb(187, 85, 3);
			switch (this.a)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				this.b = Color.FromArgb(101, 147, 207);
				this.i = Color.FromArgb(191, 219, 255);
				this.l = Color.FromArgb(111, 157, 217);
				this.m = Color.FromArgb(154, 198, 255);
				this.c = Color.FromArgb(227, 239, 255);
				this.d = Color.FromArgb(197, 221, 255);
				this.e = Color.FromArgb(173, 209, 255);
				this.f = Color.FromArgb(192, 219, 255);
				return;
			case Office2007ColorScheme.Silver:
				this.b = Color.FromArgb(134, 134, 134);
				this.i = Color.FromArgb(210, 213, 218);
				this.l = Color.FromArgb(145, 153, 164);
				this.m = Color.FromArgb(110, 109, 143);
				this.c = Color.FromArgb(235, 238, 250);
				this.d = Color.FromArgb(215, 219, 229);
				this.e = Color.FromArgb(197, 199, 209);
				this.f = Color.FromArgb(212, 215, 225);
				return;
			case Office2007ColorScheme.Black:
				this.b = Color.FromArgb(137, 137, 137);
				this.l = Color.FromArgb(145, 153, 164);
				this.c = Color.FromArgb(248, 248, 249);
				this.d = Color.FromArgb(223, 226, 229);
				this.e = Color.FromArgb(199, 203, 209);
				this.f = Color.FromArgb(219, 222, 225);
				this.i = Color.FromArgb(210, 213, 218);
				this.m = Color.FromArgb(145, 153, 164);
				return;
			case Office2007ColorScheme.Custom:
				this.b(this.a);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000EC00 File Offset: 0x0000CE00
		private void b(Color A_1)
		{
			float brightness = A_1.GetBrightness();
			if ((double)brightness <= 0.25)
			{
				this.c(A_1);
				return;
			}
			if ((double)brightness >= 0.75)
			{
				this.e(A_1);
				return;
			}
			this.d(A_1);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000EC48 File Offset: 0x0000CE48
		private void c(Color A_1)
		{
			Color a_ = A_1;
			A_1 = JNSN.a(A_1, Color.White, 40);
			if (a_.IsEmpty)
			{
				a_ = A_1;
			}
			this.b = JNSN.a(a_, Color.White, 25);
			this.i = JNSN.a(A_1, Color.White, 75);
			this.l = JNSN.a(A_1, Color.White, 10);
			this.m = JNSN.a(A_1, Color.Black, 15);
			this.c = JNSN.a(A_1, Color.White, 80);
			this.d = JNSN.a(A_1, Color.White, 60);
			this.e = JNSN.a(A_1, Color.White, 35);
			this.f = JNSN.a(A_1, Color.White, 45);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000ED0C File Offset: 0x0000CF0C
		private void d(Color A_1)
		{
			Color a_ = JNSN.a(A_1, Color.White, 25);
			this.b = A_1;
			this.i = JNSN.a(A_1, Color.White, 75);
			this.m = JNSN.a(a_, Color.Black, 15);
			this.c = JNSN.a(a_, Color.White, 80);
			this.d = JNSN.a(a_, Color.White, 60);
			this.e = JNSN.a(a_, Color.White, 35);
			this.f = JNSN.a(a_, Color.White, 45);
			this.l = JNSN.a(A_1, Color.White, 10);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000EDB4 File Offset: 0x0000CFB4
		private void e(Color A_1)
		{
			Color a_ = A_1;
			if ((double)A_1.GetBrightness() > 0.95)
			{
				A_1 = JNSN.a(A_1, Color.Black, 30);
			}
			else
			{
				A_1 = JNSN.a(A_1, Color.Black, 10);
			}
			this.b = JNSN.a(A_1, Color.Black, 10);
			this.m = JNSN.a(A_1, Color.Black, 15);
			this.c = JNSN.a(a_, Color.White, 80);
			this.d = JNSN.a(a_, Color.White, 60);
			this.e = JNSN.a(a_, Color.White, 35);
			this.f = JNSN.a(a_, Color.White, 45);
			this.i = JNSN.a(A_1, Color.White, 75);
			this.l = JNSN.a(A_1, Color.White, 10);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000EE90 File Offset: 0x0000D090
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5, bool A_6, bool A_7, bool A_8)
		{
			if (!A_5)
			{
				return;
			}
			if (A_2.Width > 0 && A_2.Height > 0)
			{
				int num = (int)((double)A_2.Height * 0.4);
				Rectangle rect = new Rectangle(A_2.X, A_2.Y, A_2.Width, num);
				Rectangle rect2 = new Rectangle(A_2.X, rect.Bottom, A_2.Width, A_2.Height - num);
				Color color = Color.Empty;
				Color color2 = Color.Empty;
				Color color3 = Color.Empty;
				Color color4 = Color.Empty;
				if (A_4)
				{
					color = Color.FromArgb(255, 189, 105);
					color2 = Color.FromArgb(255, 172, 66);
					color3 = Color.FromArgb(251, 140, 60);
					color4 = Color.FromArgb(254, 217, 105);
				}
				else if (A_3)
				{
					color = Color.FromArgb(255, 254, 228);
					color2 = Color.FromArgb(255, 232, 167);
					color3 = Color.FromArgb(255, 215, 103);
					color4 = Color.FromArgb(255, 230, 158);
				}
				else
				{
					color = this.c;
					color2 = this.d;
					color3 = this.e;
					color4 = this.f;
				}
				using (Brush brush = new LinearGradientBrush(rect, color, color2, LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush, rect);
				}
				rect2.Y--;
				using (Brush brush2 = new LinearGradientBrush(rect2, color3, color4, LinearGradientMode.Vertical))
				{
					rect2.Y++;
					A_1.FillRectangle(brush2, rect2);
				}
			}
			if (A_7)
			{
				Color color5 = this.b;
				if (A_4)
				{
					color5 = this.g;
				}
				else if (A_3)
				{
					color5 = this.h;
				}
				using (Pen pen = new Pen(color5))
				{
					JNSN.a(A_1, pen, A_2);
				}
			}
		}

		// Token: 0x040000FE RID: 254
		private Office2007ColorScheme a;

		// Token: 0x040000FF RID: 255
		private Color a;

		// Token: 0x04000100 RID: 256
		public Color b;

		// Token: 0x04000101 RID: 257
		public Color c;

		// Token: 0x04000102 RID: 258
		public Color d;

		// Token: 0x04000103 RID: 259
		public Color e;

		// Token: 0x04000104 RID: 260
		public Color f;

		// Token: 0x04000105 RID: 261
		public Color g;

		// Token: 0x04000106 RID: 262
		public Color h;

		// Token: 0x04000107 RID: 263
		public Color i;

		// Token: 0x04000108 RID: 264
		public Color j;

		// Token: 0x04000109 RID: 265
		public Color k;

		// Token: 0x0400010A RID: 266
		public Color l;

		// Token: 0x0400010B RID: 267
		public Color m;
	}
}
