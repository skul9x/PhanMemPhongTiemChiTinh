using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.Common
{
	// Token: 0x02000017 RID: 23
	public class Office2007ScrollBarRenderer
	{
		// Token: 0x0600017A RID: 378 RVA: 0x0001113F File Offset: 0x0001013F
		internal Office2007ScrollBarRenderer(Office2007ColorScheme colorScheme, Color customColor)
		{
			this.a = colorScheme;
			this.a = customColor;
			this.a();
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0001115C File Offset: 0x0001015C
		private void a()
		{
			switch (this.a)
			{
			case Office2007ColorScheme.Blue:
				this.f();
				return;
			case Office2007ColorScheme.Silver:
			case Office2007ColorScheme.Black:
				this.e();
				return;
			case Office2007ColorScheme.Custom:
			{
				float brightness = this.a.GetBrightness();
				if (brightness <= 0.25f)
				{
					this.d();
					return;
				}
				if (brightness >= 0.75f)
				{
					this.b();
					return;
				}
				this.c();
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000111C8 File Offset: 0x000101C8
		private void b()
		{
			Color color = this.a;
			Color a_ = color;
			Color color2 = Office2007ControlRenderer.a(color, Color.Black, 20);
			Color color3 = Office2007ControlRenderer.a(color, Color.Black, 30);
			Color scrollBorderColorPressed = Office2007ControlRenderer.a(color, Color.Black, 40);
			this.ScrollBorderColorNormal = color2;
			this.ScrollColorNormal1 = Office2007ControlRenderer.a(color, Color.White, 70);
			this.ScrollColorNormal2 = Office2007ControlRenderer.a(color, Color.White, 60);
			this.ScrollColorNormal3 = Office2007ControlRenderer.a(color, Color.White, 45);
			this.ScrollColorNormal4 = Office2007ControlRenderer.a(color, Color.White, 20);
			this.ScrollBorderColorHot = color3;
			this.ScrollColorHot1 = Office2007ControlRenderer.a(color, Color.White, 55);
			this.ScrollColorHot2 = Office2007ControlRenderer.a(color, Color.White, 50);
			this.ScrollColorHot3 = Office2007ControlRenderer.a(color, Color.White, 30);
			this.ScrollColorHot4 = Office2007ControlRenderer.a(color, Color.White, 15);
			this.ScrollBorderColorPressed = scrollBorderColorPressed;
			this.ScrollColorPressed1 = Office2007ControlRenderer.a(color, Color.White, 40);
			this.ScrollColorPressed2 = Office2007ControlRenderer.a(color, Color.White, 35);
			this.ScrollColorPressed3 = Office2007ControlRenderer.a(color, Color.White, 15);
			this.ScrollColorPressed4 = Office2007ControlRenderer.a(color, Color.White, 5);
			this.ArrowForeColor = color3;
			this.ArrowForeColorGradient = color2;
			this.ArrowDisabledForeColor = Office2007ControlRenderer.a(a_, Color.FromArgb(183, 183, 183), 80);
			this.BackgroundColor = Office2007ControlRenderer.a(color, Color.White, 98);
			this.BackgroundColorGradient = Office2007ControlRenderer.a(color, Color.White, 93);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00011358 File Offset: 0x00010358
		private void c()
		{
			Color a_ = this.a;
			Color a_2 = Office2007ControlRenderer.a(a_, Color.White, 50);
			Color color = Office2007ControlRenderer.a(a_, Color.Black, 25);
			Color color2 = Office2007ControlRenderer.a(a_, Color.Black, 35);
			Color scrollBorderColorPressed = Office2007ControlRenderer.a(a_, Color.Black, 50);
			Office2007ControlRenderer.a(a_, Color.White, 50);
			Office2007ControlRenderer.a(a_, Color.White, 75);
			Office2007ControlRenderer.a(a_, Color.White, 90);
			this.ScrollBorderColorNormal = color;
			this.ScrollColorNormal1 = Office2007ControlRenderer.a(a_, Color.White, 90);
			this.ScrollColorNormal2 = Office2007ControlRenderer.a(a_, Color.White, 80);
			this.ScrollColorNormal3 = Office2007ControlRenderer.a(a_, Color.White, 65);
			this.ScrollColorNormal4 = Office2007ControlRenderer.a(a_, Color.White, 40);
			this.ScrollBorderColorHot = color2;
			this.ScrollColorHot1 = Office2007ControlRenderer.a(a_, Color.White, 75);
			this.ScrollColorHot2 = Office2007ControlRenderer.a(a_, Color.White, 70);
			this.ScrollColorHot3 = Office2007ControlRenderer.a(a_, Color.White, 50);
			this.ScrollColorHot4 = Office2007ControlRenderer.a(a_, Color.White, 35);
			this.ScrollBorderColorPressed = scrollBorderColorPressed;
			this.ScrollColorPressed1 = Office2007ControlRenderer.a(a_, Color.White, 70);
			this.ScrollColorPressed2 = Office2007ControlRenderer.a(a_, Color.White, 60);
			this.ScrollColorPressed3 = Office2007ControlRenderer.a(a_, Color.White, 40);
			this.ScrollColorPressed4 = Office2007ControlRenderer.a(a_, Color.White, 25);
			this.ArrowForeColor = color2;
			this.ArrowForeColorGradient = color;
			this.ArrowDisabledForeColor = Office2007ControlRenderer.a(a_2, Color.FromArgb(183, 183, 183), 80);
			this.BackgroundColor = Office2007ControlRenderer.a(a_, Color.White, 98);
			this.BackgroundColorGradient = Office2007ControlRenderer.a(a_, Color.White, 93);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00011520 File Offset: 0x00010520
		private void d()
		{
			Color color = Office2007ControlRenderer.a(this.a, Color.White, 50);
			Color scrollBorderColorNormal = color;
			Color scrollBorderColorHot = Office2007ControlRenderer.a(this.a, Color.White, 35);
			Color scrollBorderColorPressed = Office2007ControlRenderer.a(this.a, Color.White, 20);
			Office2007ControlRenderer.a(this.a, Color.Black, 10);
			Office2007ControlRenderer.a(this.a, Color.White, 70);
			Office2007ControlRenderer.a(color, Color.White, 80);
			Office2007ControlRenderer.a(color, Color.White, 95);
			this.ScrollBorderColorNormal = scrollBorderColorNormal;
			this.ScrollColorNormal1 = Office2007ControlRenderer.a(this.a, Color.White, 98);
			this.ScrollColorNormal2 = Office2007ControlRenderer.a(this.a, Color.White, 88);
			this.ScrollColorNormal3 = Office2007ControlRenderer.a(this.a, Color.White, 80);
			this.ScrollColorNormal4 = Office2007ControlRenderer.a(this.a, Color.White, 60);
			this.ScrollBorderColorHot = scrollBorderColorHot;
			this.ScrollColorHot1 = Office2007ControlRenderer.a(this.a, Color.White, 85);
			this.ScrollColorHot2 = Office2007ControlRenderer.a(this.a, Color.White, 80);
			this.ScrollColorHot3 = Office2007ControlRenderer.a(this.a, Color.White, 70);
			this.ScrollColorHot4 = Office2007ControlRenderer.a(this.a, Color.White, 55);
			this.ScrollBorderColorPressed = scrollBorderColorPressed;
			this.ScrollColorPressed1 = Office2007ControlRenderer.a(this.a, Color.White, 75);
			this.ScrollColorPressed2 = Office2007ControlRenderer.a(this.a, Color.White, 65);
			this.ScrollColorPressed3 = Office2007ControlRenderer.a(this.a, Color.White, 50);
			this.ScrollColorPressed4 = Office2007ControlRenderer.a(this.a, Color.White, 35);
			this.ArrowForeColor = Office2007ControlRenderer.a(this.a, Color.White, 20);
			this.ArrowForeColorGradient = Office2007ControlRenderer.a(this.a, Color.White, 0);
			this.ArrowDisabledForeColor = Office2007ControlRenderer.a(color, Color.FromArgb(183, 183, 183), 80);
			this.BackgroundColor = Office2007ControlRenderer.a(color, Color.White, 98);
			this.BackgroundColorGradient = Office2007ControlRenderer.a(color, Color.White, 93);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00011758 File Offset: 0x00010758
		private void e()
		{
			this.ScrollBorderColorNormal = Color.FromArgb(157, 157, 157);
			this.ScrollColorNormal1 = Color.FromArgb(246, 246, 247);
			this.ScrollColorNormal2 = Color.FromArgb(234, 234, 236);
			this.ScrollColorNormal3 = Color.FromArgb(218, 219, 221);
			this.ScrollColorNormal4 = Color.FromArgb(187, 187, 191);
			this.ScrollBorderColorHot = Color.FromArgb(60, 127, 167);
			this.ScrollColorHot1 = Color.FromArgb(223, 242, 252);
			this.ScrollColorHot2 = Color.FromArgb(206, 234, 250);
			this.ScrollColorHot3 = Color.FromArgb(169, 219, 246);
			this.ScrollColorHot4 = Color.FromArgb(148, 192, 216);
			this.ScrollBorderColorPressed = Color.FromArgb(24, 89, 138);
			this.ScrollColorPressed1 = Color.FromArgb(196, 233, 249);
			this.ScrollColorPressed2 = Color.FromArgb(165, 222, 246);
			this.ScrollColorPressed3 = Color.FromArgb(111, 202, 240);
			this.ScrollColorPressed4 = Color.FromArgb(85, 160, 190);
			this.ArrowForeColor = Color.FromArgb(66, 75, 99);
			this.ArrowForeColorGradient = Color.FromArgb(110, 126, 166);
			this.ArrowDisabledForeColor = Color.FromArgb(153, 166, 198);
			this.BackgroundColor = Color.FromArgb(252, 252, 252);
			this.BackgroundColorGradient = Color.FromArgb(240, 240, 240);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0001194C File Offset: 0x0001094C
		private void f()
		{
			this.ScrollBorderColorNormal = Color.FromArgb(87, 104, 144);
			this.ScrollColorNormal1 = Color.FromArgb(227, 229, 231);
			this.ScrollColorNormal2 = Color.FromArgb(231, 239, 245);
			this.ScrollColorNormal3 = Color.FromArgb(209, 218, 228);
			this.ScrollColorNormal4 = Color.FromArgb(190, 202, 219);
			this.ScrollBorderColorHot = Color.FromArgb(60, 110, 176);
			this.ScrollColorHot1 = Color.FromArgb(190, 208, 232);
			this.ScrollColorHot2 = Color.FromArgb(202, 223, 250);
			this.ScrollColorHot3 = Color.FromArgb(170, 203, 246);
			this.ScrollColorHot4 = Color.FromArgb(233, 241, 253);
			this.ScrollBorderColorPressed = Color.FromArgb(23, 73, 138);
			this.ScrollColorPressed1 = Color.FromArgb(156, 187, 229);
			this.ScrollColorPressed2 = Color.FromArgb(164, 199, 246);
			this.ScrollColorPressed3 = Color.FromArgb(110, 166, 240);
			this.ScrollColorPressed4 = Color.FromArgb(202, 222, 249);
			this.ArrowForeColor = Color.FromArgb(66, 75, 99);
			this.ArrowForeColorGradient = Color.FromArgb(110, 126, 166);
			this.ArrowDisabledForeColor = Color.FromArgb(153, 166, 198);
			this.BackgroundColor = Color.FromArgb(252, 252, 252);
			this.BackgroundColorGradient = Color.FromArgb(235, 237, 239);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00011B40 File Offset: 0x00010B40
		public void DrawScrollButton(Graphics g, Rectangle r, bool normal, bool hot, bool pressed, bool enabled, int scrollPart)
		{
			bool flag = false;
			bool flag2 = false;
			switch (scrollPart)
			{
			case 0:
			case 1:
				flag = true;
				break;
			case 4:
				flag = true;
				normal = true;
				break;
			case 5:
				normal = true;
				break;
			case 6:
			case 7:
				flag2 = true;
				flag = true;
				break;
			case 8:
			case 9:
				flag2 = true;
				break;
			}
			Color a_;
			Color a_2;
			if (enabled)
			{
				if (flag2)
				{
					if (pressed)
					{
						this.a(g, r, flag);
					}
				}
				else
				{
					if (!flag)
					{
						r.Inflate(0, -1);
					}
					else
					{
						r.Inflate(-1, 0);
					}
					if (pressed)
					{
						this.e(g, r, flag);
					}
					else if (hot)
					{
						this.d(g, r, flag);
					}
					else if (normal)
					{
						this.c(g, r, flag);
					}
				}
				a_ = this.ArrowForeColorGradient;
				a_2 = this.ArrowForeColor;
			}
			else
			{
				a_ = this.ArrowDisabledForeColor;
				a_2 = this.ArrowDisabledForeColor;
			}
			switch (scrollPart)
			{
			case 0:
				Office2007ScrollBarRenderer.a(g, r, -1, a_, a_2);
				return;
			case 1:
				Office2007ScrollBarRenderer.a(g, r, 1, a_, a_2);
				return;
			case 2:
				Office2007ScrollBarRenderer.b(g, r, -1, a_, a_2);
				return;
			case 3:
				Office2007ScrollBarRenderer.b(g, r, 1, a_, a_2);
				return;
			case 4:
			case 5:
				if (enabled)
				{
					this.b(g, r, flag);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00011C70 File Offset: 0x00010C70
		public void DrawScrollBackground(Graphics g, Rectangle r, bool vertical)
		{
			LinearGradientBrush linearGradientBrush;
			if (vertical)
			{
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(r, 1, 1), this.BackgroundColor, this.BackgroundColorGradient, LinearGradientMode.Horizontal);
			}
			else
			{
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(r, 1, 1), this.BackgroundColor, this.BackgroundColorGradient, LinearGradientMode.Vertical);
			}
			g.FillRectangle(linearGradientBrush, r);
			linearGradientBrush.Dispose();
			Pen pen = new Pen(this.BackgroundColorGradient);
			if (vertical)
			{
				g.DrawLine(pen, r.X, r.Y, r.X, r.Bottom + 1);
			}
			else
			{
				g.DrawLine(pen, r.X, r.Y, r.Right + 1, r.Y);
			}
			pen.Dispose();
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00011D28 File Offset: 0x00010D28
		private void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			LinearGradientBrush linearGradientBrush;
			if (A_3)
			{
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_2, 1, 1), Color.FromArgb(48, Color.Black), Color.FromArgb(32, Color.Black), LinearGradientMode.Horizontal);
			}
			else
			{
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_2, 1, 1), Color.FromArgb(48, Color.Black), Color.FromArgb(32, Color.Black), LinearGradientMode.Vertical);
			}
			A_1.FillRectangle(linearGradientBrush, A_2);
			linearGradientBrush.Dispose();
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00011D98 File Offset: 0x00010D98
		private void b(Graphics A_1, Rectangle A_2, bool A_3)
		{
			if (A_3)
			{
				if (A_2.Height > 12)
				{
					int num = A_2.X + (A_2.Width - 8) / 2 + 1;
					int num2 = A_2.Y + (A_2.Height - 8) / 2 + 1;
					Pen pen = new Pen(Color.FromArgb(102, Color.Black));
					Pen pen2 = new Pen(Color.FromArgb(76, Color.White));
					for (int i = 0; i < 4; i++)
					{
						int num3 = num2 + i * 2;
						A_1.DrawLine(pen, num, num3, num + 7, num3);
						A_1.DrawLine(pen2, num, num3 + 1, num + 7, num3 + 1);
					}
					return;
				}
			}
			else if (A_2.Width > 12)
			{
				int num4 = A_2.X + (A_2.Width - 8) / 2 + 1;
				int num5 = A_2.Y + (A_2.Height - 8) / 2 + 1;
				Pen pen3 = new Pen(Color.FromArgb(102, Color.Black));
				Pen pen4 = new Pen(Color.FromArgb(76, Color.White));
				for (int j = 0; j < 4; j++)
				{
					int num6 = num4 + j * 2;
					A_1.DrawLine(pen3, num6, num5, num6, num5 + 7);
					A_1.DrawLine(pen4, num6 + 1, num5, num6 + 1, num5 + 7);
				}
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00011EE8 File Offset: 0x00010EE8
		private static void a(Graphics A_0, Rectangle A_1, int A_2, Color A_3, Color A_4)
		{
			int i = A_1.Width / 2 + 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_2 > 0)
			{
				num2 = A_1.Top + (A_1.Height - num) / 2;
			}
			else
			{
				num2 = A_1.Top + (A_1.Height - num) / 2 + num - 1;
			}
			int num3 = A_1.Left + (A_1.Width - i) / 2;
			Rectangle rect;
			if (A_2 > 0)
			{
				rect = new Rectangle(num3, num2 - 1, i, num + 1);
			}
			else
			{
				rect = new Rectangle(num3, num2 - num - 1, i, num + 2);
			}
			Brush brush = new LinearGradientBrush(rect, A_3, A_4, LinearGradientMode.Vertical);
			Pen pen = new Pen(brush);
			while (i >= 0)
			{
				if (i == 1)
				{
					A_0.DrawLine(pen, num3, num2 - A_2, num3, num2);
				}
				else
				{
					A_0.DrawLine(pen, num3, num2, num3 + i - 1, num2);
				}
				num3++;
				i -= 2;
				num2 += A_2;
			}
			brush.Dispose();
			pen.Dispose();
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00011FD8 File Offset: 0x00010FD8
		private static void b(Graphics A_0, Rectangle A_1, int A_2, Color A_3, Color A_4)
		{
			int i = A_1.Height / 2 + 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_2 > 0)
			{
				num2 = A_1.Left + (A_1.Width - num) / 2;
			}
			else
			{
				num2 = A_1.Left + (A_1.Width - num) / 2 + num - 1;
			}
			int num3 = A_1.Top + (A_1.Height - i) / 2;
			Rectangle rect;
			if (A_2 > 0)
			{
				rect = new Rectangle(num2 - 1, num3, num + 1, i);
			}
			else
			{
				rect = new Rectangle(num2 - num, num3, num, i);
			}
			Brush brush = new LinearGradientBrush(rect, A_3, A_4, LinearGradientMode.Horizontal);
			Pen pen = new Pen(brush);
			while (i >= 0)
			{
				if (i == 1)
				{
					A_0.DrawLine(pen, num2 - A_2, num3, num2, num3);
				}
				else
				{
					A_0.DrawLine(pen, num2, num3, num2, num3 + i - 1);
				}
				num2 += A_2;
				i -= 2;
				num3++;
			}
			brush.Dispose();
			pen.Dispose();
		}

		// Token: 0x06000187 RID: 391 RVA: 0x000120C4 File Offset: 0x000110C4
		private void c(Graphics A_1, Rectangle A_2, bool A_3)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			LinearGradientMode linearGradientMode;
			if (A_3)
			{
				int width = A_2.Width;
				linearGradientMode = LinearGradientMode.Horizontal;
			}
			else
			{
				int height = A_2.Height;
				linearGradientMode = LinearGradientMode.Vertical;
			}
			Rectangle rect = A_2;
			rect.Inflate(-1, -1);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.White, Color.Black, linearGradientMode);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					this.ScrollColorNormal1,
					this.ScrollColorNormal2,
					this.ScrollColorNormal3,
					this.ScrollColorNormal3,
					this.ScrollColorNormal4
				},
				Positions = new float[]
				{
					0f,
					0.43f,
					0.43f,
					0.65f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, new Rectangle(A_2.X, A_2.Y, A_2.Width - 1, A_2.Height - 1));
			linearGradientBrush.Dispose();
			Pen pen = new Pen(Color.FromArgb(64, Color.White));
			Rectangle rect2 = new Rectangle(A_2.X + 1, A_2.Y + 1, A_2.Width - 3, A_2.Height - 3);
			A_1.DrawRectangle(pen, rect2);
			pen.Dispose();
			if (A_3)
			{
				this.a(A_1, A_2);
				Office2007ScrollBarRenderer.a(A_1, A_2, this.ScrollBorderColorNormal, 5, 64);
			}
			else
			{
				Office2007ScrollBarRenderer.a(A_1, A_2, this.ScrollBorderColorNormal);
				Office2007ScrollBarRenderer.b(A_1, A_2, this.ScrollBorderColorNormal);
			}
			GraphicsPath graphicsPath = Office2007ScrollBarRenderer.a(A_2);
			pen = new Pen(this.ScrollBorderColorNormal);
			A_1.DrawPath(pen, graphicsPath);
			pen.Dispose();
			graphicsPath.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00012298 File Offset: 0x00011298
		private static GraphicsPath a(Rectangle A_0)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_0.X + 1, A_0.Y, A_0.Right - 2, A_0.Y);
			graphicsPath.AddLine(A_0.Right - 1, A_0.Y + 1, A_0.Right - 1, A_0.Bottom - 2);
			graphicsPath.AddLine(A_0.Right - 2, A_0.Bottom - 1, A_0.X + 1, A_0.Bottom - 1);
			graphicsPath.AddLine(A_0.X, A_0.Bottom - 2, A_0.X, A_0.Y + 1);
			return graphicsPath;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0001234C File Offset: 0x0001134C
		private void a(Graphics A_1, Rectangle A_2)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_2.X, A_2.Y, A_2.Right, A_2.Y);
			A_2.Height = 8;
			A_2.Y -= A_2.Height / 2;
			graphicsPath.AddArc(A_2, 0f, 180f);
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterPoint = new PointF((float)(A_2.X + A_2.Width / 2), (float)(A_2.Y + A_2.Height / 2));
			pathGradientBrush.CenterColor = Color.FromArgb(128, Color.White);
			pathGradientBrush.SurroundColors = new Color[]
			{
				Color.FromArgb(16, Color.White)
			};
			A_1.FillPath(pathGradientBrush, graphicsPath);
			pathGradientBrush.Dispose();
			graphicsPath.Dispose();
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0001243C File Offset: 0x0001143C
		private static void a(Graphics A_0, Rectangle A_1, Color A_2)
		{
			A_2 = Color.White;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_1.X, A_1.Bottom, A_1.X, A_1.Y);
			A_1.Width = 6;
			A_1.X -= A_1.Width / 2;
			graphicsPath.AddArc(A_1, 270f, 180f);
			A_1.Width++;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_1, Color.FromArgb(128, A_2), Color.FromArgb(64, A_2), LinearGradientMode.Horizontal);
			A_0.FillPath(linearGradientBrush, graphicsPath);
			linearGradientBrush.Dispose();
			graphicsPath.Dispose();
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000124EC File Offset: 0x000114EC
		private static void b(Graphics A_0, Rectangle A_1, Color A_2)
		{
			A_1.Inflate(-1, -1);
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_1.Right - 1, A_1.Y, A_1.Right, A_1.Bottom);
			A_1.X = A_1.Right - 4;
			A_1.Width = 8;
			graphicsPath.AddArc(A_1, 90f, 180f);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_1, Color.FromArgb(16, A_2), Color.FromArgb(128, A_2), LinearGradientMode.Horizontal);
			A_0.FillPath(linearGradientBrush, graphicsPath);
			linearGradientBrush.Dispose();
			graphicsPath.Dispose();
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0001258C File Offset: 0x0001158C
		private static void a(Graphics A_0, Rectangle A_1, Color A_2, int A_3, int A_4)
		{
			A_1.Inflate(-1, -1);
			A_1.Width--;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_1.X + A_1.Width / 2, A_1.Bottom, A_1.Right, A_1.Bottom);
			A_1.Y = A_1.Bottom - A_3;
			A_1.Height = A_3 * 2;
			graphicsPath.AddArc(A_1, 0f, -90f);
			graphicsPath.AddLine(A_1.X + A_1.Width / 2, A_1.Top, A_1.X + A_1.Width / 2, A_1.Y + A_1.Height / 2);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_1, Color.FromArgb(16, A_2), Color.FromArgb(A_4, A_2), LinearGradientMode.Vertical);
			A_0.FillPath(linearGradientBrush, graphicsPath);
			linearGradientBrush.Dispose();
			graphicsPath.Dispose();
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00012680 File Offset: 0x00011680
		private void d(Graphics A_1, Rectangle A_2, bool A_3)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			LinearGradientMode linearGradientMode;
			if (A_3)
			{
				linearGradientMode = LinearGradientMode.Horizontal;
			}
			else
			{
				linearGradientMode = LinearGradientMode.Vertical;
			}
			Rectangle rect = A_2;
			rect.Inflate(-1, -1);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.White, Color.Black, linearGradientMode);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					this.ScrollColorHot1,
					this.ScrollColorHot2,
					this.ScrollColorHot3,
					this.ScrollColorHot3,
					this.ScrollColorHot4
				},
				Positions = new float[]
				{
					0f,
					0.43f,
					0.43f,
					0.65f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, new Rectangle(A_2.X, A_2.Y, A_2.Width - 1, A_2.Height - 1));
			linearGradientBrush.Dispose();
			Pen pen = new Pen(Color.FromArgb(224, Color.White));
			Rectangle rect2 = new Rectangle(A_2.X + 1, A_2.Y + 1, A_2.Width - 3, A_2.Height - 3);
			A_1.DrawRectangle(pen, rect2);
			pen.Dispose();
			if (A_3)
			{
				this.a(A_1, A_2);
				Office2007ScrollBarRenderer.a(A_1, A_2, this.ScrollBorderColorHot, 5, 64);
			}
			else
			{
				Office2007ScrollBarRenderer.a(A_1, A_2, this.ScrollBorderColorHot);
				Office2007ScrollBarRenderer.b(A_1, A_2, this.ScrollBorderColorHot);
			}
			GraphicsPath graphicsPath = Office2007ScrollBarRenderer.a(A_2);
			pen = new Pen(this.ScrollBorderColorHot);
			A_1.DrawPath(pen, graphicsPath);
			pen.Dispose();
			graphicsPath.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00012848 File Offset: 0x00011848
		private void e(Graphics A_1, Rectangle A_2, bool A_3)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			LinearGradientMode linearGradientMode;
			if (A_3)
			{
				linearGradientMode = LinearGradientMode.Horizontal;
			}
			else
			{
				linearGradientMode = LinearGradientMode.Vertical;
			}
			Rectangle rect = A_2;
			rect.Inflate(-1, -1);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.White, Color.Black, linearGradientMode);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					this.ScrollColorPressed1,
					this.ScrollColorPressed2,
					this.ScrollColorPressed3,
					this.ScrollColorPressed3,
					this.ScrollColorPressed4
				},
				Positions = new float[]
				{
					0f,
					0.43f,
					0.43f,
					0.65f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, new Rectangle(A_2.X + 1, A_2.Y + 1, A_2.Width - 3, A_2.Height - 3));
			linearGradientBrush.Dispose();
			if (A_3)
			{
				this.a(A_1, A_2);
				Office2007ScrollBarRenderer.a(A_1, A_2, this.ScrollBorderColorPressed, 5, 128);
			}
			else
			{
				Office2007ScrollBarRenderer.a(A_1, A_2, this.ScrollBorderColorPressed);
				Office2007ScrollBarRenderer.b(A_1, A_2, this.ScrollBorderColorPressed);
			}
			GraphicsPath graphicsPath = Office2007ScrollBarRenderer.a(A_2);
			Pen pen = new Pen(this.ScrollBorderColorPressed);
			A_1.DrawPath(pen, graphicsPath);
			pen.Dispose();
			graphicsPath.Dispose();
			A_1.SmoothingMode = SmoothingMode.Default;
		}

		// Token: 0x040001A9 RID: 425
		public const int VArrowUp = 0;

		// Token: 0x040001AA RID: 426
		public const int VArrowDown = 1;

		// Token: 0x040001AB RID: 427
		public const int HArrowLeft = 2;

		// Token: 0x040001AC RID: 428
		public const int HArrowRight = 3;

		// Token: 0x040001AD RID: 429
		public const int VThumb = 4;

		// Token: 0x040001AE RID: 430
		public const int HThumb = 5;

		// Token: 0x040001AF RID: 431
		public const int VPageUp = 6;

		// Token: 0x040001B0 RID: 432
		public const int VPageDown = 7;

		// Token: 0x040001B1 RID: 433
		public const int HPageLeft = 8;

		// Token: 0x040001B2 RID: 434
		public const int HPageRight = 9;

		// Token: 0x040001B3 RID: 435
		public Color ScrollBorderColorNormal;

		// Token: 0x040001B4 RID: 436
		public Color ScrollColorNormal1;

		// Token: 0x040001B5 RID: 437
		public Color ScrollColorNormal2;

		// Token: 0x040001B6 RID: 438
		public Color ScrollColorNormal3;

		// Token: 0x040001B7 RID: 439
		public Color ScrollColorNormal4;

		// Token: 0x040001B8 RID: 440
		public Color ScrollBorderColorHot;

		// Token: 0x040001B9 RID: 441
		public Color ScrollColorHot1;

		// Token: 0x040001BA RID: 442
		public Color ScrollColorHot2;

		// Token: 0x040001BB RID: 443
		public Color ScrollColorHot3;

		// Token: 0x040001BC RID: 444
		public Color ScrollColorHot4;

		// Token: 0x040001BD RID: 445
		public Color ScrollBorderColorPressed;

		// Token: 0x040001BE RID: 446
		public Color ScrollColorPressed1;

		// Token: 0x040001BF RID: 447
		public Color ScrollColorPressed2;

		// Token: 0x040001C0 RID: 448
		public Color ScrollColorPressed3;

		// Token: 0x040001C1 RID: 449
		public Color ScrollColorPressed4;

		// Token: 0x040001C2 RID: 450
		public Color ArrowForeColor;

		// Token: 0x040001C3 RID: 451
		public Color ArrowForeColorGradient;

		// Token: 0x040001C4 RID: 452
		public Color ArrowDisabledForeColor;

		// Token: 0x040001C5 RID: 453
		public Color BackgroundColor;

		// Token: 0x040001C6 RID: 454
		public Color BackgroundColorGradient;

		// Token: 0x040001C7 RID: 455
		private Office2007ColorScheme a;

		// Token: 0x040001C8 RID: 456
		private Color a;
	}
}
