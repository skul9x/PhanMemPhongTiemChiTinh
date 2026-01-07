using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000EB RID: 235
	internal class JNSDM : JNSCV
	{
		// Token: 0x06000FB5 RID: 4021 RVA: 0x0006A977 File Offset: 0x00068B77
		public JNSDM(Ribbon ribbon, JNSCP headerLayoutHandler) : base(ribbon)
		{
			this.a = headerLayoutHandler;
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0006A988 File Offset: 0x00068B88
		public override void Shrink(Graphics g)
		{
			if (this.a != null && this.a.a)
			{
				this.a.a = false;
			}
			if (this.a == null)
			{
				this.a = new JNSCD(this.a, this);
			}
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				JNSD jnsd = this.a[i];
				if (jnsd.a)
				{
					jnsd.a = false;
					break;
				}
			}
			int num = 0;
			new JNSF(!this.a.UseCompatibleTextRendering);
			foreach (JNSD jnsd2 in this.a)
			{
				if (jnsd2.a)
				{
					num += jnsd2.a;
				}
			}
			this.a = new Rectangle(this.a.X, this.a.Y, num, this.a.Height);
			if (num > 0)
			{
				num += 14;
			}
			if (this.a != null && this.a.a)
			{
				num += this.a.a;
			}
			if (this.a != null)
			{
				this.a.CalculateFullItemWidth(g, null, null);
				this.a.ComputeLayout(g, null, this.a.X + num, this.a.Y, this.a.a, this.a.Height);
				num += this.a.a;
			}
			this.a.Width = num;
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0006AB30 File Offset: 0x00068D30
		public override void ComputeLayout(Graphics g, int x, int y)
		{
			if (this.a)
			{
				base.a();
			}
			if (this.a.Count > 0 || this.a.ShowCustomizeButton)
			{
				int num = 0;
				int num2 = 22;
				this.a = null;
				JNSF textRenderer = new JNSF(!this.a.UseCompatibleTextRendering);
				foreach (JNSD jnsd in this.a)
				{
					jnsd.CalculateFullItemWidth(g, textRenderer, this.a.Font);
					num += jnsd.a;
				}
				this.a = new Rectangle(x, y, num, num2);
				if (num > 0)
				{
					num += 14;
				}
				if (this.a != null)
				{
					this.a.CalculateFullItemWidth(g, textRenderer, this.a.Font);
					num += this.a.a;
				}
				if (num > 0)
				{
					num += 2;
					x += 2;
				}
				this.a = new Rectangle(x, y, num, num2);
				x += 2;
				foreach (JNSD jnsd2 in this.a)
				{
					jnsd2.ComputeLayout(g, null, x, y, jnsd2.a, num2);
					jnsd2.a = true;
					x += jnsd2.a.Width;
				}
				x += 14;
				if (this.a != null)
				{
					this.a.ComputeLayout(g, null, x, y, this.a.a, num2);
					this.a.a = true;
				}
				int num3 = this.a.Count;
				if (this.a != null)
				{
					num3++;
				}
				for (int i = 18; i < num3; i++)
				{
					this.Shrink(g);
				}
				return;
			}
			this.a = Rectangle.Empty;
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0006AD28 File Offset: 0x00068F28
		internal override JNSD GetItemAt(Point pt)
		{
			if (this.a != null && this.a.a && this.a.a.Contains(pt))
			{
				return this.a;
			}
			if (this.a != null && this.a.a.Contains(pt))
			{
				return this.a;
			}
			if (this.a != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a && jnsd.a.Contains(pt))
					{
						return jnsd;
					}
				}
			}
			return null;
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0006ADE4 File Offset: 0x00068FE4
		private new GraphicsPath a(Rectangle A_1, int A_2)
		{
			Rectangle rect = new Rectangle(A_1.X - A_2 + 1, 0, A_2, A_2);
			Point point = new Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
			float num = -90f;
			GraphicsPath graphicsPath = new GraphicsPath();
			Point point2;
			Point point3;
			if (A_1.Height < A_2 / 2)
			{
				double num2 = Math.Asin((double)(A_1.Bottom - point.Y) / ((double)A_2 / 2.0));
				point2 = new Point(0);
				point2.X = point.X + Convert.ToInt32(Math.Cos(num2) * (double)A_2 / 2.0);
				point2.Y = point.Y + Convert.ToInt32(Math.Sin(num2) * (double)A_2 / 2.0);
				num2 = Math.Asin((double)(A_1.Y - point.Y) / ((double)A_2 / 2.0));
				point3 = new Point(0);
				point3.X = point.X + Convert.ToInt32(Math.Cos(num2) * (double)A_2 / 2.0);
				point3.Y = point.Y + Convert.ToInt32(Math.Sin(num2) * (double)A_2 / 2.0);
				num = (float)(num2 / 6.283185307179586);
				num *= 360f;
			}
			else
			{
				point3 = new Point(point.X, A_1.Y);
				point2 = new Point(A_1.X, A_1.Bottom);
				graphicsPath.AddLine(point.X, A_1.Y, point.X, A_1.Bottom - A_2 / 2);
			}
			graphicsPath.AddArc(rect, num, 0f - num);
			graphicsPath.AddLine(point2.X, point2.Y, A_1.Right - 1, point2.Y);
			graphicsPath.AddArc(A_1.Right - A_1.Height / 2, A_1.Top, A_1.Height, A_1.Height, 90f, -180f);
			graphicsPath.AddLine(A_1.Right - 1, A_1.Y, point3.X, A_1.Y);
			return graphicsPath;
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0006B040 File Offset: 0x00069240
		public override void OnPaint(Graphics g, JNSDG colorScheme, Rectangle clipRectangle)
		{
			if (this.a.Width <= 0 || this.a.Height <= 0)
			{
				return;
			}
			bool flag = this.a.l();
			if (this.a.Width > 0 && this.a.Height > 0)
			{
				SmoothingMode smoothingMode = g.SmoothingMode;
				g.SmoothingMode = SmoothingMode.AntiAlias;
				Rectangle a_ = this.a;
				a_.Inflate(0, 1);
				a_.Height--;
				Pen pen = new Pen(colorScheme.di);
				a_.X--;
				a_.Width++;
				GraphicsPath path = this.a(a_, this.a.X);
				a_.X++;
				a_.Width--;
				g.DrawPath(pen, path);
				pen.Dispose();
				a_ = this.a;
				a_.Height--;
				GraphicsPath graphicsPath = this.a(a_, this.a.X);
				Blend blend = new Blend();
				LinearGradientBrush linearGradientBrush;
				if (flag)
				{
					linearGradientBrush = new LinearGradientBrush(this.a, colorScheme.ae, colorScheme.af, LinearGradientMode.Vertical);
					blend.Positions = new float[]
					{
						0f,
						0.5f,
						1f
					};
					blend.Factors = new float[]
					{
						0f,
						1f,
						0.75f
					};
					linearGradientBrush.Blend = blend;
				}
				else
				{
					linearGradientBrush = new LinearGradientBrush(this.a, colorScheme.dj, colorScheme.dk, LinearGradientMode.Vertical);
					blend.Positions = new float[]
					{
						0f,
						0.75f,
						1f
					};
					blend.Factors = new float[]
					{
						0f,
						1f,
						0.25f
					};
					linearGradientBrush.Blend = blend;
				}
				graphicsPath.GetBounds();
				g.FillPath(linearGradientBrush, graphicsPath);
				pen = new Pen(Color.FromArgb(64, colorScheme.di));
				g.DrawLine(pen, a_.X - this.a.X / 7, a_.Y + 2, a_.Right + this.a.X / 8, a_.Y + 2);
				pen.Dispose();
				Brush brush = new LinearGradientBrush(this.a, colorScheme.ac, colorScheme.ad, LinearGradientMode.Vertical);
				Pen pen2 = new Pen(brush);
				g.DrawPath(pen2, graphicsPath);
				g.SmoothingMode = smoothingMode;
				JNSF textRenderer = new JNSF(!this.a.UseCompatibleTextRendering);
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a)
					{
						jnsd.Paint(g, textRenderer, this.a.a, this.a.Font, this.a.ForeColorDark, clipRectangle);
					}
				}
			}
			if (this.a != null && this.a.a)
			{
				this.a.Paint(g, null, this.a.a, null, Color.Empty, clipRectangle);
			}
			if (this.a != null)
			{
				this.a.Paint(g, null, this.a.a, null, Color.Empty, clipRectangle);
			}
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0006B3C0 File Offset: 0x000695C0
		internal override void Invalidate()
		{
			if (this.a != null && !this.a.H)
			{
				this.a.f();
			}
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0006B3E4 File Offset: 0x000695E4
		internal override Point PointToScreen(JNSD item, Point clientPt)
		{
			if (item.a() is JNSAM)
			{
				return item.a().PointToScreen(clientPt);
			}
			if (!this.a.h())
			{
				clientPt.Y -= this.a.a().Height;
				clientPt.X -= this.a.a().Width;
			}
			Point result = base.PointToScreen(item, clientPt);
			if (this.a.j())
			{
				result = new Point(result.X - this.a.a().Width, result.Y);
			}
			return result;
		}

		// Token: 0x04000831 RID: 2097
		private new JNSCP a;

		// Token: 0x04000832 RID: 2098
		private new Rectangle a;
	}
}
