using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Janus.Windows.Common;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI
{
	// Token: 0x020000F1 RID: 241
	internal class JNSBQ
	{
		// Token: 0x06001A24 RID: 6692 RVA: 0x000A7651 File Offset: 0x000A5851
		public JNSBQ(Office2007ColorScheme colorScheme, Color customColor)
		{
			if (colorScheme == Office2007ColorScheme.Default)
			{
				colorScheme = JNSBD.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			if (customColor.IsEmpty)
			{
				customColor = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			this.a = colorScheme;
			this.a = customColor;
			this.a();
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x000A768C File Offset: 0x000A588C
		private void a()
		{
			switch (this.a)
			{
			case Office2007ColorScheme.Default:
			case Office2007ColorScheme.Blue:
				this.h = Color.FromArgb(219, 230, 245);
				this.i = Color.FromArgb(227, 239, 255);
				this.b = Color.FromArgb(248, 241, 255);
				this.c = Color.FromArgb(219, 230, 245);
				this.j = Color.FromArgb(140, 178, 228);
				this.l = Color.FromArgb(192, 249, 255);
				this.m = Color.FromArgb(135, 161, 194);
				this.g = Color.FromArgb(254, 209, 94);
				this.e = Color.FromArgb(166, 164, 164);
				this.d = Color.FromArgb(141, 178, 227);
				this.f = Color.FromArgb(181, 249, 255);
				this.k = Color.FromArgb(253, 170, 0);
				this.n = Color.FromArgb(227, 239, 255);
				this.q = Color.FromArgb(116, 153, 203);
				break;
			case Office2007ColorScheme.Silver:
				this.h = Color.FromArgb(225, 230, 239);
				this.i = Color.FromArgb(240, 241, 242);
				this.b = Color.FromArgb(247, 249, 250);
				this.c = Color.FromArgb(225, 230, 239);
				this.j = Color.FromArgb(190, 190, 190);
				this.l = Color.FromArgb(198, 250, 255);
				this.m = Color.FromArgb(169, 171, 179);
				this.g = Color.FromArgb(254, 209, 94);
				this.e = Color.FromArgb(166, 164, 164);
				this.d = Color.FromArgb(190, 190, 190);
				this.f = Color.FromArgb(176, 250, 255);
				this.k = Color.FromArgb(253, 170, 0);
				this.n = Color.FromArgb(240, 241, 242);
				this.q = Color.FromArgb(175, 176, 179);
				break;
			case Office2007ColorScheme.Black:
				this.h = Color.FromArgb(206, 210, 217);
				this.i = Color.FromArgb(240, 242, 242);
				this.b = Color.FromArgb(243, 245, 245);
				this.c = Color.FromArgb(206, 210, 217);
				this.j = Color.FromArgb(190, 190, 190);
				this.l = Color.FromArgb(199, 249, 254);
				this.m = Color.FromArgb(129, 129, 129);
				this.g = Color.FromArgb(254, 209, 94);
				this.e = Color.FromArgb(166, 164, 164);
				this.d = Color.FromArgb(190, 190, 190);
				this.f = Color.FromArgb(176, 250, 255);
				this.k = Color.FromArgb(253, 170, 0);
				this.n = Color.FromArgb(240, 241, 242);
				this.q = Color.FromArgb(54, 54, 54);
				break;
			case Office2007ColorScheme.Custom:
				this.a(this.a);
				break;
			}
			Office2007ControlRenderer controlRenderer = Office2007SchemeInformation.GetControlRenderer(JNSBD.a(this.a), this.a);
			this.o = controlRenderer.ControlTextColor;
			this.p = controlRenderer.DisabledForegroundColor;
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x000A7B2C File Offset: 0x000A5D2C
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
				this.d(A_1);
				return;
			}
			this.c(A_1);
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x000A7B74 File Offset: 0x000A5D74
		private void b(Color A_1)
		{
			Color a_ = A_1;
			A_1 = JNSBQ.a(A_1, Color.White, 50);
			Color color = A_1;
			JNSBQ.a(a_, Color.White, 25);
			JNSBQ.a(a_, Color.White, 10);
			JNSBQ.a(a_, Color.White, 65);
			JNSBQ.a(a_, Color.White, 75);
			Color color2 = JNSBQ.a(a_, Color.White, 90);
			this.q = color;
			this.h = JNSBQ.a(A_1, Color.White, 60);
			this.i = JNSBQ.a(A_1, Color.White, 90);
			this.b = JNSBQ.a(A_1, Color.White, 90);
			this.c = JNSBQ.a(A_1, Color.White, 60);
			this.j = JNSBQ.a(a_, Color.White, 50);
			this.l = JNSBQ.a(a_, Color.White, 30);
			this.m = JNSBQ.a(a_, Color.White, 30);
			this.d = JNSBQ.a(a_, Color.White, 50);
			this.f = color2;
			this.g = Color.FromArgb(254, 209, 94);
			this.e = Color.FromArgb(166, 164, 164);
			this.k = Color.FromArgb(253, 170, 0);
			this.n = JNSBQ.a(a_, Color.White, 90);
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x000A7CDC File Offset: 0x000A5EDC
		private void c(Color A_1)
		{
			Color color = JNSBQ.a(A_1, Color.White, 25);
			JNSBQ.a(A_1, Color.Black, 25);
			JNSBQ.a(A_1, Color.Black, 50);
			JNSBQ.a(A_1, Color.White, 50);
			JNSBQ.a(A_1, Color.White, 75);
			Color color2 = JNSBQ.a(A_1, Color.White, 90);
			this.q = color;
			this.h = JNSBQ.a(A_1, Color.White, 80);
			this.i = JNSBQ.a(A_1, Color.White, 90);
			this.b = JNSBQ.a(A_1, Color.White, 90);
			this.c = JNSBQ.a(A_1, Color.White, 80);
			this.j = JNSBQ.a(A_1, Color.White, 50);
			this.l = JNSBQ.a(A_1, Color.White, 30);
			this.m = JNSBQ.a(A_1, Color.White, 30);
			this.d = JNSBQ.a(A_1, Color.White, 50);
			this.f = color2;
			this.g = Color.FromArgb(254, 209, 94);
			this.e = Color.FromArgb(166, 164, 164);
			this.k = Color.FromArgb(253, 170, 0);
			this.n = JNSBQ.a(A_1, Color.White, 90);
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x000A7E40 File Offset: 0x000A6040
		private void d(Color A_1)
		{
			Color color = A_1;
			if ((double)A_1.GetBrightness() > 0.95)
			{
				A_1 = JNSBQ.a(A_1, Color.Black, 10);
			}
			Color color2 = JNSBQ.a(A_1, Color.Black, 10);
			JNSBQ.a(A_1, Color.Black, 25);
			JNSBQ.a(A_1, Color.Black, 35);
			JNSBQ.a(A_1, Color.White, 25);
			Color color3 = JNSBQ.a(A_1, Color.White, 40);
			Color color4 = JNSBQ.a(A_1, Color.White, 50);
			this.q = color;
			this.h = JNSBQ.a(A_1, Color.White, 70);
			this.i = JNSBQ.a(A_1, Color.White, 90);
			this.b = JNSBQ.a(A_1, Color.White, 90);
			this.c = JNSBQ.a(A_1, Color.White, 70);
			this.j = color2;
			this.l = color3;
			this.m = color2;
			this.d = color2;
			this.f = color4;
			this.g = Color.FromArgb(254, 209, 94);
			this.e = Color.FromArgb(166, 164, 164);
			this.k = Color.FromArgb(253, 170, 0);
			this.n = JNSBQ.a(A_1, Color.White, 75);
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x000A7F98 File Offset: 0x000A6198
		private static Color a(Color A_0, Color A_1, int A_2)
		{
			if (A_2 > 100)
			{
				A_2 = 100;
			}
			int num = (int)A_0.R * (100 - A_2) / 100 + (int)A_1.R * A_2 / 100;
			int num2 = (int)A_0.G * (100 - A_2) / 100 + (int)A_1.G * A_2 / 100;
			int num3 = (int)A_0.B * (100 - A_2) / 100 + (int)A_1.B * A_2 / 100;
			if (num > 255)
			{
				num = 255;
			}
			if (num2 > 255)
			{
				num2 = 255;
			}
			if (num3 > 255)
			{
				num3 = 255;
			}
			return Color.FromArgb(num, num2, num3);
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x000A8038 File Offset: 0x000A6238
		public void a(Graphics A_1, Rectangle A_2, TabStripAlignment A_3)
		{
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return;
			}
			Color color = this.h;
			Color color2 = this.i;
			Brush brush = null;
			switch (A_3)
			{
			case TabStripAlignment.Top:
				brush = new LinearGradientBrush(A_2, color, color2, LinearGradientMode.Vertical);
				break;
			case TabStripAlignment.Left:
				brush = new LinearGradientBrush(A_2, color, color2, LinearGradientMode.Horizontal);
				break;
			case TabStripAlignment.Right:
				brush = new LinearGradientBrush(A_2, color2, color, LinearGradientMode.Horizontal);
				break;
			case TabStripAlignment.Bottom:
				brush = new LinearGradientBrush(A_2, color2, color, LinearGradientMode.Vertical);
				break;
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
				brush.Dispose();
			}
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x000A80C4 File Offset: 0x000A62C4
		public void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			Rectangle rectangle = A_2;
			rectangle.Inflate(-1, -1);
			if (A_2.Height <= 0 || A_2.Width <= 0)
			{
				return;
			}
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_2, 0, 1), this.j, this.m, LinearGradientMode.Vertical);
			Pen pen = new Pen(linearGradientBrush);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(A_2.X, A_2.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(A_2.X + 2, A_2.Y, A_2.Right - 3, A_2.Y);
			graphicsPath.AddArc(A_2.Right - 7, A_2.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(A_2.Right - 1, A_2.Y + 2, A_2.Right - 1, A_2.Bottom - 3);
			graphicsPath.AddArc(A_2.Right - 7, A_2.Bottom - 7, 6, 6, 90f, -90f);
			graphicsPath.AddLine(A_2.Right - 3, A_2.Bottom - 1, A_2.X + 2, A_2.Bottom - 1);
			graphicsPath.AddArc(A_2.X, A_2.Bottom - 7, 6, 6, 180f, -90f);
			graphicsPath.AddLine(A_2.X, A_2.Bottom - 3, A_2.X, A_2.Y + 2);
			A_1.DrawArc(pen, A_2.X, A_2.Y, 6, 6, -180, 90);
			A_1.DrawLine(pen, A_2.X + 2, A_2.Y, A_2.Right - 3, A_2.Y);
			A_1.DrawArc(pen, A_2.Right - 7, A_2.Y, 6, 6, -90, 90);
			A_1.DrawLine(pen, A_2.Right - 1, A_2.Y + 2, A_2.Right - 1, A_2.Bottom - 3);
			A_1.DrawArc(pen, A_2.Right - 7, A_2.Bottom - 7, 6, 6, 90, -90);
			A_1.DrawLine(pen, A_2.Right - 3, A_2.Bottom - 1, A_2.X + 2, A_2.Bottom - 1);
			A_1.DrawArc(pen, A_2.X, A_2.Bottom - 7, 6, 6, 180, -90);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 3, A_2.X, A_2.Y + 2);
			if (A_3)
			{
				LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(A_2, Color.FromArgb(10, this.l), Color.FromArgb(255, this.l), LinearGradientMode.Vertical);
				Pen pen2 = new Pen(linearGradientBrush2);
				A_1.DrawLine(pen2, rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
				A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
				A_1.DrawLine(pen2, rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
				A_1.DrawLine(pen2, rectangle.X, rectangle.Bottom - 3, rectangle.X, rectangle.Y + 2);
				A_1.DrawArc(pen2, rectangle.X, rectangle.Y, 4, 4, -180, 90);
				A_1.DrawArc(pen2, rectangle.Right - 5, rectangle.Y, 4, 4, -90, 90);
				A_1.DrawArc(pen2, rectangle.Right - 5, rectangle.Bottom - 5, 4, 4, 90, -90);
				A_1.DrawArc(pen2, rectangle.X, rectangle.Bottom - 5, 4, 4, 180, -90);
				linearGradientBrush2.Dispose();
				pen2.Dispose();
			}
			linearGradientBrush.Dispose();
			pen.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x000A84F4 File Offset: 0x000A66F4
		private Color a(Color A_1, float A_2)
		{
			int num = (int)(255f * (1f - A_2));
			return Color.FromArgb((int)((float)A_1.R * A_2) + num, (int)((float)A_1.G * A_2) + num, (int)((float)A_1.B * A_2) + num);
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x000A853C File Offset: 0x000A673C
		private GraphicsPath a(Rectangle A_1)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_1.X, A_1.Bottom, A_1.X, A_1.Y + 2);
			graphicsPath.AddArc(A_1.X, A_1.Y, 6, 6, 180f, 90f);
			graphicsPath.AddLine(A_1.X + 2, A_1.Y, A_1.Right - 3, A_1.Y);
			graphicsPath.AddArc(A_1.Right - 7, A_1.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(A_1.Right - 1, A_1.Y + 2, A_1.Right - 1, A_1.Bottom);
			return graphicsPath;
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x000A8604 File Offset: 0x000A6804
		private void a(Graphics A_1, Rectangle A_2, Color A_3, Color A_4)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath path = this.a(A_2);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_2, 1, 1), Color.FromArgb(48, Color.White), Color.FromArgb(48, A_3), LinearGradientMode.Vertical);
			A_1.FillPath(linearGradientBrush, path);
			linearGradientBrush.Dispose();
			Rectangle rect = A_2;
			rect.Width--;
			rect.Height /= 2;
			linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect, 1, 1), Color.FromArgb(80, Color.White), Color.FromArgb(0, Color.White), LinearGradientMode.Vertical);
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rect.X, rect.Y, rect.Height, rect.Height, 90f, 180f);
			graphicsPath.AddLine(rect.X + rect.Height / 2, rect.Y, rect.Right - rect.Height / 2, rect.Y);
			graphicsPath.AddArc(rect.Right - rect.Height, rect.Y, rect.Height, rect.Height, 270f, 180f);
			graphicsPath.AddLine(rect.Right - rect.Height / 2, rect.Bottom - 1, rect.X + rect.Height / 2, rect.Bottom - 1);
			A_1.FillPath(linearGradientBrush, graphicsPath);
			linearGradientBrush.Dispose();
			rect = new Rectangle(A_2.X - A_2.Width / 8, A_2.Bottom - A_2.Height / 3, A_2.Width + A_2.Width / 4, 2 * A_2.Height / 3);
			GraphicsPath graphicsPath2 = new GraphicsPath();
			graphicsPath2.AddEllipse(rect);
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath2);
			pathGradientBrush.CenterPoint = new PointF((float)(rect.X + rect.Width / 2), (float)(rect.Y + rect.Height / 2));
			pathGradientBrush.CenterColor = Color.FromArgb(255, A_3);
			pathGradientBrush.SurroundColors = new Color[]
			{
				Color.Transparent
			};
			pathGradientBrush.Blend = new Blend
			{
				Positions = new float[]
				{
					0f,
					0.5f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0.4f,
					1f
				}
			};
			A_1.SmoothingMode = SmoothingMode.None;
			A_1.FillRectangle(pathGradientBrush, A_2);
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_2, 1, 1), Color.FromArgb(64, A_4), Color.FromArgb(128, A_4), LinearGradientMode.Vertical);
			Pen pen = new Pen(linearGradientBrush);
			A_1.DrawPath(pen, path);
			pen.Dispose();
			linearGradientBrush.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x000A8904 File Offset: 0x000A6B04
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath path = this.a(A_2);
			Rectangle rect = A_2;
			Rectangle a_ = new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 2, rect.Height - 1);
			GraphicsPath path2 = this.a(a_);
			using (Brush brush = new LinearGradientBrush(rect, Color.FromArgb(64, this.a(this.k, 0.7f)), Color.FromArgb(160, this.a(this.k, 0.6f)), LinearGradientMode.Vertical))
			{
				A_1.FillPath(brush, path2);
			}
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddEllipse(A_2.X + 4, A_2.Y - A_2.Height, A_2.Width - 8, A_2.Height * 2);
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = this.n;
			pathGradientBrush.SurroundColors = new Color[]
			{
				Color.FromArgb(0, this.n)
			};
			pathGradientBrush.CenterPoint = new PointF((float)(A_2.X + A_2.Width / 2), (float)A_2.Y);
			pathGradientBrush.Blend = new Blend
			{
				Positions = new float[]
				{
					0f,
					0.6f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0.75f,
					1f
				}
			};
			A_1.FillPath(pathGradientBrush, path);
			pathGradientBrush.Dispose();
			Rectangle rect2 = new Rectangle(A_2.X + 1, A_2.Y + A_2.Height / 4, A_2.Width - 2, A_2.Height / 2);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect2, Color.Transparent, Color.FromArgb(64, Color.White), LinearGradientMode.Vertical);
			linearGradientBrush.SetSigmaBellShape(0.5f);
			A_1.FillRectangle(linearGradientBrush, rect2);
			linearGradientBrush.Dispose();
			linearGradientBrush = new LinearGradientBrush(A_2, Color.FromArgb(32, Color.White), Color.FromArgb(192, Color.White), LinearGradientMode.Vertical);
			linearGradientBrush.SetSigmaBellShape(0.5f);
			Pen pen = new Pen(linearGradientBrush);
			A_1.DrawLine(pen, A_2.X + 1, A_2.Y + 2, A_2.X + 1, A_2.Bottom - 2);
			A_1.DrawLine(pen, A_2.Right - 2, A_2.Y + 2, A_2.Right - 2, A_2.Bottom - 2);
			A_1.DrawLine(pen, A_2.Right, A_2.Y + 2, A_2.Right, A_2.Bottom - 2);
			pen.Dispose();
			linearGradientBrush.Dispose();
			linearGradientBrush = new LinearGradientBrush(A_2, Color.FromArgb(96, Color.White), Color.FromArgb(160, Color.White), LinearGradientMode.Horizontal);
			linearGradientBrush.SetSigmaBellShape(0.5f);
			pen = new Pen(linearGradientBrush);
			A_1.DrawLine(pen, A_2.X + 2, A_2.Y + 1, A_2.Right - 3, A_2.Y + 1);
			pen.Dispose();
			linearGradientBrush.Dispose();
			Pen pen2 = new Pen(this.d);
			A_1.DrawPath(pen2, path);
			pen2.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x000A8C90 File Offset: 0x000A6E90
		public void b(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			if (!A_3)
			{
				return;
			}
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			Rectangle rectangle = A_2;
			rectangle.Height++;
			Rectangle rect = rectangle;
			rect.Inflate(-1, -1);
			rect.Height += 2;
			rect.Y--;
			if (A_3)
			{
				using (Brush brush = new LinearGradientBrush(rect, this.b, this.c, LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush, rect);
				}
			}
			Color color = this.d;
			Color color2;
			Color color3;
			Color color4;
			if (A_4)
			{
				color2 = this.e;
				color3 = Color.Empty;
				color4 = Color.Empty;
			}
			else
			{
				color2 = this.d;
				color3 = Color.FromArgb(255, this.f);
				color4 = Color.FromArgb(128, this.f);
			}
			Pen pen = new Pen(color);
			A_1.DrawArc(pen, rectangle.X - 5, rectangle.Bottom - 7, 6, 6, 90, -90);
			A_1.DrawArc(pen, rectangle.Right - 1, rectangle.Bottom - 7, 6, 6, 180, -90);
			pen.Dispose();
			pen = new Pen(color2);
			int bottom = rectangle.Bottom;
			A_1.DrawArc(pen, rectangle.X + 1, rectangle.Y, 6, 6, -180, 90);
			A_1.DrawLine(pen, rectangle.X + 3, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			A_1.DrawArc(pen, rectangle.Right - 7, rectangle.Y, 6, 6, -90, 90);
			A_1.DrawLine(pen, rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
			A_1.DrawLine(pen, rectangle.X + 1, rectangle.Bottom - 3, rectangle.X + 1, rectangle.Y + 2);
			pen.Dispose();
			rectangle.Inflate(-1, -1);
			if (!color3.IsEmpty)
			{
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 0, rectangle.Width / 4), Color.Transparent, color3, LinearGradientMode.Vertical);
				linearGradientBrush.Blend = new Blend
				{
					Factors = new float[]
					{
						0f,
						0f,
						1f,
						0.5f
					},
					Positions = new float[]
					{
						0f,
						0.25f,
						0.5f,
						1f
					}
				};
				Pen pen2 = new Pen(linearGradientBrush);
				A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 2);
				A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Bottom - 2, rectangle.Right, rectangle.Bottom - 1);
				pen2.Dispose();
				linearGradientBrush.Dispose();
			}
			if (!color4.IsEmpty)
			{
				Pen pen2 = new Pen(color4);
				A_1.DrawLine(pen2, rectangle.X + 1, rectangle.Y + 2, rectangle.X + 1, rectangle.Bottom - 2);
				A_1.DrawLine(pen2, rectangle.X + 1, rectangle.Bottom - 2, rectangle.X, rectangle.Bottom - 1);
				pen2.Dispose();
			}
			if (A_4)
			{
				rectangle = A_2;
				Color baseColor = this.g;
				Brush brush2 = new LinearGradientBrush(rectangle, Color.FromArgb(64, baseColor), Color.FromArgb(255, baseColor), LinearGradientMode.Vertical);
				Pen pen3 = new Pen(brush2);
				A_1.DrawLine(pen3, rectangle.X + 1, rectangle.Y + 2, rectangle.X + 1, rectangle.Bottom - 1);
				A_1.DrawLine(pen3, rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 1);
				brush2.Dispose();
				pen3.Dispose();
				pen3 = new Pen(Color.FromArgb(127, baseColor));
				A_1.DrawLine(pen3, rectangle.X + 4, rectangle.Y, rectangle.Right - 4, rectangle.Y);
				pen3.Dispose();
				brush2 = new SolidBrush(Color.FromArgb(80, baseColor));
				A_1.SmoothingMode = SmoothingMode.None;
				A_1.FillRectangle(brush2, rectangle.X + 3, rectangle.Y + 1, rectangle.Width - 5, 2);
				A_1.FillRectangle(brush2, rectangle.X + 2, rectangle.Y + 2, 1, rectangle.Height - 2);
				A_1.FillRectangle(brush2, rectangle.Right - 2, rectangle.Y + 2, 1, rectangle.Height - 2);
				brush2.Dispose();
				JNSBQ.a(A_1, A_2.Right, A_2.Y + 3, A_2.Bottom - 2, Color.FromArgb(120, color2), Color.FromArgb(150, color2));
				JNSBQ.a(A_1, A_2.Right + 1, A_2.Y + 5, A_2.Bottom - 1, Color.FromArgb(50, color2), Color.FromArgb(100, color2));
				JNSBQ.a(A_1, A_2.X, A_2.Y + 3, A_2.Bottom - 2, Color.FromArgb(50, color2), Color.FromArgb(100, color2));
				JNSBQ.a(A_1, A_2.X - 1, A_2.Y + 5, A_2.Bottom - 1, Color.FromArgb(50, color2), Color.FromArgb(100, color2));
				rectangle = new Rectangle(A_2.Right, A_2.Y + 4, 2, A_2.Height - 5);
				brush2 = new LinearGradientBrush(rectangle, Color.FromArgb(60, baseColor), Color.FromArgb(140, baseColor), LinearGradientMode.Vertical);
				((LinearGradientBrush)brush2).SetSigmaBellShape(0.5f);
				A_1.FillRectangle(brush2, rectangle);
				rectangle = new Rectangle(A_2.X - 1, rectangle.Y, rectangle.Width, rectangle.Height);
				A_1.FillRectangle(brush2, rectangle);
				brush2.Dispose();
			}
			else
			{
				A_1.SmoothingMode = SmoothingMode.None;
				JNSBQ.a(A_1, A_2.Right, A_2.Y + 3, A_2.Bottom - 2, Color.FromArgb(80, color2), Color.FromArgb(110, color2));
				JNSBQ.a(A_1, A_2.Right + 1, A_2.Y + 5, A_2.Bottom - 1, Color.FromArgb(30, color2), Color.FromArgb(80, color2));
			}
			pen.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x000A9334 File Offset: 0x000A7534
		private static void a(Graphics A_0, int A_1, int A_2, int A_3, Color A_4, Color A_5)
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Rectangle(A_1, A_2 - 1, 1, A_3 + 1), A_4, A_5, LinearGradientMode.Vertical);
			Pen pen = new Pen(linearGradientBrush);
			A_0.DrawLine(pen, A_1, A_2, A_1, A_3);
			pen.Dispose();
			linearGradientBrush.Dispose();
		}

		// Token: 0x04000AB2 RID: 2738
		private Office2007ColorScheme a;

		// Token: 0x04000AB3 RID: 2739
		private Color a;

		// Token: 0x04000AB4 RID: 2740
		private Color b;

		// Token: 0x04000AB5 RID: 2741
		private Color c;

		// Token: 0x04000AB6 RID: 2742
		private Color d;

		// Token: 0x04000AB7 RID: 2743
		private Color e;

		// Token: 0x04000AB8 RID: 2744
		private Color f;

		// Token: 0x04000AB9 RID: 2745
		private Color g;

		// Token: 0x04000ABA RID: 2746
		private Color h;

		// Token: 0x04000ABB RID: 2747
		private Color i;

		// Token: 0x04000ABC RID: 2748
		private Color j;

		// Token: 0x04000ABD RID: 2749
		private Color k;

		// Token: 0x04000ABE RID: 2750
		private Color l;

		// Token: 0x04000ABF RID: 2751
		private Color m;

		// Token: 0x04000AC0 RID: 2752
		private Color n;

		// Token: 0x04000AC1 RID: 2753
		public Color o;

		// Token: 0x04000AC2 RID: 2754
		public Color p;

		// Token: 0x04000AC3 RID: 2755
		public Color q;
	}
}
