using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000070 RID: 112
	internal class JNSAY : JNSD
	{
		// Token: 0x06000AAD RID: 2733 RVA: 0x00047FF5 File Offset: 0x000461F5
		public JNSAY(RibbonTab tab, Ribbon ribbon, bool contextualTab) : base(null, ribbon, null)
		{
			this.a = tab;
			this.a = contextualTab;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0004800E File Offset: 0x0004620E
		public JNSAY(RibbonTab tab, Ribbon ribbon) : base(null, ribbon, null)
		{
			this.a = tab;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00048020 File Offset: 0x00046220
		public new RibbonTab a()
		{
			return this.a;
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x00048028 File Offset: 0x00046228
		public override bool Selected
		{
			get
			{
				return this.a() != null && this.a().Ribbon != null && (!this.a().Ribbon.Minimized || this.a().Ribbon.u()) && this.a().Selected;
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0004807C File Offset: 0x0004627C
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			int num = (int)textRenderer.a(g, keyTip, font, 0, 0).Width;
			int x = this.a.X + (this.a.Width - num) / 2;
			int y = this.a.Y + (this.a.Height - font.Height) / 2 + font.Height;
			return new Point(x, y);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x000480EC File Offset: 0x000462EC
		public override void CalculateFullItemWidth(Graphics g, JNSF textRender, Font font)
		{
			this.a = JNSDL.a(this.a().Icon, this.a().Image, base.a().GetImageList(base.a()), this.a().ImageIndex, this.a().ImageKey);
			this.a = (int)textRender.a(g, this.a().Text, this.a().ForegroundStyle, font, 0, 0).Width + 1;
			if (this.a)
			{
				this.a += base.a().SmallImageSize.Width + 4;
			}
			this.a += 13;
			if (this.a.d() is RibbonContextualTab)
			{
				RibbonContextualTab ribbonContextualTab = this.a.d() as RibbonContextualTab;
				if (ribbonContextualTab.o() == 1)
				{
					JNSX jnsx = new JNSX(this.a.d() as RibbonContextualTab, base.a());
					jnsx.CalculateFullItemWidth(g, textRender, font);
					int num = jnsx.a;
					if (num > this.a)
					{
						this.b = num;
						this.a = num;
					}
					else
					{
						this.b = num;
					}
				}
			}
			this.a = 0;
			this.b = this.a;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00048238 File Offset: 0x00046438
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			int num = 0;
			if (this.a)
			{
				this.c = new Rectangle(left, top + (itemHeight - base.a().SmallImageSize.Height) / 2, base.a().SmallImageSize.Width, base.a().SmallImageSize.Height);
				num += base.a().SmallImageSize.Width + 4;
			}
			else
			{
				this.c = Rectangle.Empty;
			}
			int num2 = width + this.a + 8;
			int num3 = (int)textRenderer.a(g, this.a().Text, this.a().ForegroundStyle, base.a().Font, 0, 0).Width + 1;
			if (num3 > num2)
			{
				this.b = new Rectangle(left + num, top, num2, itemHeight);
			}
			else
			{
				this.b = new Rectangle(left + num, top, num3, itemHeight);
			}
			int num4 = this.b.Right + 8 + this.a - left;
			if (width > 0 && num4 > width + this.a)
			{
				num4 = width;
			}
			if (num4 < this.b)
			{
				num4 = this.b;
			}
			this.a = new Rectangle(left, top, num4, itemHeight);
			this.a();
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00048388 File Offset: 0x00046588
		private new void a()
		{
			int width = this.a.Width;
			int width2 = this.b.Width;
			if (this.a)
			{
				int num = (width - this.c.Width - width2) / 2 + 2;
				if (num < 2)
				{
					num = 2;
				}
				num += this.a.X;
				this.c.X = num;
				this.b.X = this.c.Right + 2;
				if (width2 + this.c.Width + 4 > width)
				{
					this.b.Width = width - this.c.Width - 4;
					return;
				}
			}
			else
			{
				int num = (width - width2) / 2 + 2;
				if (num < 2)
				{
					num = 2;
				}
				num += this.a.X;
				this.b.X = num;
				if (width2 > width - 4)
				{
					this.b.Width = width - 4;
				}
			}
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0004846C File Offset: 0x0004666C
		private new void a(Graphics A_1, Color A_2, Rectangle A_3)
		{
			Point[] points = new Point[]
			{
				new Point(A_3.X, A_3.Y),
				new Point(A_3.Right, A_3.Y),
				new Point(A_3.Right, A_3.Y + A_3.Height / 3),
				new Point(A_3.Right, A_3.Y + A_3.Height / 2),
				new Point(A_3.Right, A_3.Bottom - A_3.Height / 3),
				new Point(A_3.Right, A_3.Bottom),
				new Point(A_3.Right - A_3.Width / 10, A_3.Bottom),
				new Point(A_3.X + A_3.Width / 2, A_3.Bottom),
				new Point(A_3.X + A_3.Width / 10, A_3.Bottom),
				new Point(A_3.X, A_3.Bottom),
				new Point(A_3.X, A_3.Bottom - A_3.Height / 3),
				new Point(A_3.X, A_3.Y + A_3.Height / 3)
			};
			PathGradientBrush pathGradientBrush = new PathGradientBrush(points);
			Color color = Color.FromArgb(32, Color.White);
			Color color2 = color;
			Color color3 = Color.FromArgb(198, A_2);
			Color color4 = Color.FromArgb(128, A_2);
			Color color5 = Color.FromArgb(64, A_2);
			pathGradientBrush.SurroundColors = new Color[]
			{
				color2,
				color2,
				color2,
				color,
				color,
				color5,
				color4,
				color3,
				color4,
				color5,
				color,
				color2
			};
			pathGradientBrush.CenterPoint = new Point((A_3.X + A_3.Right) / 2, A_3.Y + A_3.Height / 2);
			pathGradientBrush.CenterColor = color;
			A_1.FillRectangle(pathGradientBrush, A_3);
			pathGradientBrush.Dispose();
			GraphicsPath graphicsPath = new GraphicsPath();
			int num = A_3.Height / 2;
			graphicsPath.AddLine(A_3.X + num / 2, A_3.Y, A_3.Right - num / 2, A_3.Y);
			graphicsPath.AddArc(A_3.Right - num, A_3.Y, num, num, 270f, 180f);
			graphicsPath.AddLine(A_3.Right - num / 2, A_3.Y + num, A_3.X + num / 2, A_3.Y + num);
			graphicsPath.AddArc(A_3.X - 1, A_3.Y, num, num, 90f, 180f);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Rectangle(A_3.X, A_3.Y, A_3.Width, num), Color.FromArgb(128, Color.White), Color.FromArgb(16, Color.White), LinearGradientMode.Vertical);
			A_1.FillPath(linearGradientBrush, graphicsPath);
			graphicsPath.Dispose();
			linearGradientBrush.Dispose();
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x000488B0 File Offset: 0x00046AB0
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			if (this.Selected)
			{
				if (this.a)
				{
					Color a_ = Color.Empty;
					if (this.a.d() is RibbonContextualTab)
					{
						a_ = ((RibbonContextualTab)this.a.d()).BackColor;
					}
					this.a(g, this.a, a_, colorScheme.z);
				}
				else
				{
					this.a(g, colorScheme);
				}
			}
			else if (this.Hot)
			{
				if (!this.a)
				{
					if (this.a().Ribbon.o())
					{
						this.a(g, this.a, colorScheme.A, colorScheme.x, colorScheme.y);
					}
					else
					{
						this.b(g, this.a, colorScheme.A, colorScheme.x, colorScheme.y);
					}
				}
				else
				{
					Color a_2 = Color.Empty;
					if (this.a.d() is RibbonContextualTab)
					{
						a_2 = ((RibbonContextualTab)this.a.d()).BackColor;
					}
					if (this.a().Ribbon.o())
					{
						this.a(g, this.a, a_2, colorScheme.x, colorScheme.z);
					}
					else
					{
						this.b(g, this.a, a_2, colorScheme.x, colorScheme.z);
					}
				}
			}
			if (this.Active)
			{
				this.a(g, this.a, colorScheme.A, colorScheme.z);
			}
			if (this.a)
			{
				JNSDL.a(g, this.a.Icon, this.a.Image, this.a.ImageIndex, this.a.ImageKey, base.a().GetImageList(base.a()), this.c, this.a.f(), false);
			}
			textRenderer.a(g, this.a().Text, this.b, this.a().ForegroundStyle, font, foreColor, colorScheme.ei, this.a().f());
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00048AB8 File Offset: 0x00046CB8
		private new void a(Graphics A_1, JNSDG A_2)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			Rectangle rectangle = this.a;
			rectangle.Height++;
			Rectangle rect = rectangle;
			rect.Inflate(-1, -1);
			rect.Height += 2;
			rect.Y--;
			if (this.Selected && rect.Height > 0 && rect.Width > 0)
			{
				using (Brush brush = new LinearGradientBrush(rect, A_2.ak, A_2.al, LinearGradientMode.ForwardDiagonal))
				{
					A_1.FillRectangle(brush, rect);
				}
			}
			Color y = A_2.y;
			Color color;
			Color color2;
			Color color3;
			if (this.Hot)
			{
				color = A_2.cF;
				color2 = Color.Empty;
				color3 = Color.Empty;
			}
			else
			{
				color = A_2.y;
				color2 = Color.FromArgb(255, A_2.dl);
				color3 = Color.FromArgb(128, A_2.dl);
			}
			Pen pen = new Pen(y);
			A_1.DrawArc(pen, rectangle.X - 5, rectangle.Bottom - 7, 6, 6, 90, -90);
			A_1.DrawArc(pen, rectangle.Right - 1, rectangle.Bottom - 7, 6, 6, 180, -90);
			pen.Dispose();
			pen = new Pen(color);
			int bottom = rectangle.Bottom;
			A_1.DrawArc(pen, rectangle.X + 1, rectangle.Y, 6, 6, -180, 90);
			A_1.DrawLine(pen, rectangle.X + 3, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			A_1.DrawArc(pen, rectangle.Right - 7, rectangle.Y, 6, 6, -90, 90);
			A_1.DrawLine(pen, rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
			A_1.DrawLine(pen, rectangle.X + 1, rectangle.Bottom - 3, rectangle.X + 1, rectangle.Y + 2);
			pen.Dispose();
			rectangle.Inflate(-1, -1);
			if (!color2.IsEmpty)
			{
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 0, rectangle.Width / 4), Color.Transparent, color2, LinearGradientMode.Vertical);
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
			if (!color3.IsEmpty)
			{
				Pen pen2 = new Pen(color3);
				A_1.DrawLine(pen2, rectangle.X + 1, rectangle.Y + 2, rectangle.X + 1, rectangle.Bottom - 2);
				A_1.DrawLine(pen2, rectangle.X + 1, rectangle.Bottom - 2, rectangle.X, rectangle.Bottom - 1);
				pen2.Dispose();
			}
			if (this.Hot)
			{
				rectangle = this.a;
				Color cG = A_2.cG;
				Brush brush2 = new LinearGradientBrush(rectangle, Color.FromArgb(64, cG), Color.FromArgb(255, cG), LinearGradientMode.Vertical);
				Pen pen3 = new Pen(brush2);
				A_1.DrawLine(pen3, rectangle.X + 1, rectangle.Y + 2, rectangle.X + 1, rectangle.Bottom - 1);
				A_1.DrawLine(pen3, rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 1);
				brush2.Dispose();
				pen3.Dispose();
				pen3 = new Pen(Color.FromArgb(127, cG));
				A_1.DrawLine(pen3, rectangle.X + 4, rectangle.Y, rectangle.Right - 4, rectangle.Y);
				pen3.Dispose();
				brush2 = new SolidBrush(Color.FromArgb(80, cG));
				A_1.SmoothingMode = SmoothingMode.None;
				A_1.FillRectangle(brush2, rectangle.X + 3, rectangle.Y + 1, rectangle.Width - 5, 2);
				A_1.FillRectangle(brush2, rectangle.X + 2, rectangle.Y + 2, 1, rectangle.Height - 2);
				A_1.FillRectangle(brush2, rectangle.Right - 2, rectangle.Y + 2, 1, rectangle.Height - 2);
				brush2.Dispose();
				this.a(A_1, this.a.Right, this.a.Y + 3, this.a.Bottom - 2, Color.FromArgb(120, color), Color.FromArgb(150, color));
				this.a(A_1, this.a.Right + 1, this.a.Y + 5, this.a.Bottom - 1, Color.FromArgb(50, color), Color.FromArgb(100, color));
				this.a(A_1, this.a.X, this.a.Y + 3, this.a.Bottom - 2, Color.FromArgb(50, color), Color.FromArgb(100, color));
				this.a(A_1, this.a.X - 1, this.a.Y + 5, this.a.Bottom - 1, Color.FromArgb(50, color), Color.FromArgb(100, color));
				rectangle = new Rectangle(this.a.Right, this.a.Y + 4, 2, this.a.Height - 5);
				brush2 = new LinearGradientBrush(rectangle, Color.FromArgb(60, cG), Color.FromArgb(140, cG), LinearGradientMode.Vertical);
				((LinearGradientBrush)brush2).SetSigmaBellShape(0.5f);
				A_1.FillRectangle(brush2, rectangle);
				rectangle = new Rectangle(this.a.X - 1, rectangle.Y, rectangle.Width, rectangle.Height);
				A_1.FillRectangle(brush2, rectangle);
				brush2.Dispose();
			}
			else
			{
				A_1.SmoothingMode = SmoothingMode.None;
				this.a(A_1, this.a.Right, this.a.Y + 3, this.a.Bottom - 2, Color.FromArgb(80, color), Color.FromArgb(110, color));
				this.a(A_1, this.a.Right + 1, this.a.Y + 5, this.a.Bottom - 1, Color.FromArgb(30, color), Color.FromArgb(80, color));
			}
			pen.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x000491E4 File Offset: 0x000473E4
		private new void a(Graphics A_1, int A_2, int A_3, int A_4, Color A_5, Color A_6)
		{
			Rectangle rect = new Rectangle(A_2, A_3 - 1, 1, A_4 + 1);
			if (rect.Width <= 0 || rect.Height <= 0)
			{
				return;
			}
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, A_5, A_6, LinearGradientMode.Vertical);
			Pen pen = new Pen(linearGradientBrush);
			A_1.DrawLine(pen, A_2, A_3, A_2, A_4);
			pen.Dispose();
			linearGradientBrush.Dispose();
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00049244 File Offset: 0x00047444
		private new void a(Graphics A_1, Rectangle A_2, Color A_3, Color A_4, Color A_5)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath path = this.b(A_2);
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
			linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_2, 1, 1), Color.FromArgb(64, A_5), Color.FromArgb(128, A_5), LinearGradientMode.Vertical);
			Pen pen = new Pen(linearGradientBrush);
			A_1.DrawPath(pen, path);
			pen.Dispose();
			linearGradientBrush.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00049544 File Offset: 0x00047744
		private new void b(Graphics A_1, Rectangle A_2, Color A_3, Color A_4, Color A_5)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath path = this.b(A_2);
			Rectangle rect = A_2;
			Rectangle a_ = new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 2, rect.Height - 1);
			GraphicsPath path2 = this.b(a_);
			using (Brush brush = new LinearGradientBrush(rect, Color.FromArgb(64, this.a(A_3, 0.7f)), Color.FromArgb(160, this.a(A_3, 0.6f)), LinearGradientMode.Vertical))
			{
				A_1.FillPath(brush, path2);
			}
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddEllipse(A_2.X + 4, A_2.Y - A_2.Height, A_2.Width - 8, A_2.Height * 2);
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = A_4;
			pathGradientBrush.SurroundColors = new Color[]
			{
				Color.FromArgb(0, A_4)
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
			Pen pen2 = new Pen(A_5);
			A_1.DrawPath(pen2, path);
			pen2.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x000498B8 File Offset: 0x00047AB8
		private new void a(Graphics A_1, Rectangle A_2, Color A_3, Color A_4)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath path = this.a(A_2);
			Rectangle rect = A_2;
			rect.Height++;
			rect.Inflate(-1, 0);
			using (Brush brush = new LinearGradientBrush(rect, this.a(A_3, 0.5f), this.a(A_3, 0.2f), LinearGradientMode.Vertical))
			{
				A_1.FillRectangle(brush, rect);
			}
			Pen pen = new Pen(Color.FromArgb(120, A_3));
			A_1.DrawLine(pen, A_2.X + 1, A_2.Y + 2, A_2.X + 1, A_2.Bottom - 2);
			A_1.DrawLine(pen, A_2.X + 1, A_2.Bottom - 2, A_2.X, A_2.Bottom - 1);
			pen.Dispose();
			pen = new Pen(Color.FromArgb(160, this.a(A_3, 0.75f)));
			A_1.DrawLine(pen, A_2.Right - 2, A_2.Y + 2, A_2.Right - 2, A_2.Bottom - 2);
			A_1.DrawLine(pen, A_2.Right - 2, A_2.Bottom - 2, A_2.Right - 1, A_2.Bottom - 1);
			pen.Dispose();
			Rectangle rect2 = new Rectangle(A_2.X + 1, A_2.Y + 1, A_2.Width - 1, 3);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect2, Color.Transparent, Color.FromArgb(160, Color.White), LinearGradientMode.Vertical);
			A_1.FillRectangle(linearGradientBrush, rect2);
			linearGradientBrush.Dispose();
			Pen pen2 = new Pen(A_4);
			A_1.DrawPath(pen2, path);
			pen2.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00049A94 File Offset: 0x00047C94
		private new Color a(Color A_1, float A_2)
		{
			int num = (int)(255f * (1f - A_2));
			return Color.FromArgb((int)((float)A_1.R * A_2) + num, (int)((float)A_1.G * A_2) + num, (int)((float)A_1.B * A_2) + num);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00049ADC File Offset: 0x00047CDC
		private new GraphicsPath a(Rectangle A_1)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(A_1.X - 6, A_1.Bottom - 6, 6, 6, 90f, -90f);
			graphicsPath.AddLine(A_1.X, A_1.Bottom - 2, A_1.X, A_1.Y + 2);
			graphicsPath.AddArc(A_1.X, A_1.Y, 6, 6, 180f, 90f);
			graphicsPath.AddLine(A_1.X + 2, A_1.Y, A_1.Right - 3, A_1.Y);
			graphicsPath.AddArc(A_1.Right - 7, A_1.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(A_1.Right - 1, A_1.Y + 2, A_1.Right - 1, A_1.Bottom - 2);
			graphicsPath.AddArc(A_1.Right - 1, A_1.Bottom - 6, 6, 6, 180f, -90f);
			return graphicsPath;
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00049BF0 File Offset: 0x00047DF0
		private new GraphicsPath b(Rectangle A_1)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_1.X, A_1.Bottom, A_1.X, A_1.Y + 2);
			graphicsPath.AddArc(A_1.X, A_1.Y, 6, 6, 180f, 90f);
			graphicsPath.AddLine(A_1.X + 2, A_1.Y, A_1.Right - 3, A_1.Y);
			graphicsPath.AddArc(A_1.Right - 7, A_1.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(A_1.Right - 1, A_1.Y + 2, A_1.Right - 1, A_1.Bottom);
			return graphicsPath;
		}

		// Token: 0x040005E7 RID: 1511
		private new bool a;

		// Token: 0x040005E8 RID: 1512
		public new int a;

		// Token: 0x040005E9 RID: 1513
		private new int b;

		// Token: 0x040005EA RID: 1514
		private new RibbonTab a;
	}
}
