using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000058 RID: 88
	internal class JNSAI : JNSAH
	{
		// Token: 0x06000F30 RID: 3888 RVA: 0x00055B47 File Offset: 0x00053D47
		protected JNSAI(UIPanelManager manager, bool createColorScheme) : base(manager, createColorScheme)
		{
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00055B51 File Offset: 0x00053D51
		internal JNSAI(UIPanelManager manager) : base(manager, false)
		{
			this.a = new JNSDH(PanelVisualStyle.Office2003, false, this.a, manager.Office2007ColorScheme, manager.Office2007CustomColor);
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00055B7A File Offset: 0x00053D7A
		public override void ResetDefaultColors()
		{
			this.a.a();
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00055B88 File Offset: 0x00053D88
		public override void DrawFloatingBorder(Graphics g, UIPanelBase panel, Rectangle borderRect)
		{
			this.DrawBackground(g, null, borderRect);
			Pen pen = new Pen(this.a.a(PanelColors.FloatingWindowBorder));
			JNSBD.a(g, pen, borderRect);
			borderRect.Inflate(-1, -1);
			JNSBD.a(g, pen, borderRect);
			pen.Dispose();
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00055BD4 File Offset: 0x00053DD4
		public override void DrawMdiBackground(Graphics g, Rectangle bounds, UIFormatStyle style)
		{
			if (bounds.Width <= 0 || bounds.Height <= 0)
			{
				return;
			}
			Color color = style.BackColorGradient;
			if (style.c() != 0f)
			{
				color = JNSBD.a(color, Color.White, style.c());
			}
			Color color2 = style.BackColor;
			if (style.b() != 0f)
			{
				color2 = JNSBD.a(color2, Color.White, style.b());
			}
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), color, color2, LinearGradientMode.Vertical);
			g.FillRectangle(linearGradientBrush, bounds);
			linearGradientBrush.Dispose();
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x00055C64 File Offset: 0x00053E64
		public override void DrawPanelCaptionBackground(Graphics g, PanelCaptionStyle captionStyle, UIPanelBase panel, Rectangle captionBounds, UIFormatStyle captionFormatStyle)
		{
			if (captionBounds.Width > 0 && captionBounds.Height > 0)
			{
				if (captionFormatStyle.BackgroundGradientMode != BackgroundGradientMode.Empty)
				{
					JNSBD.a(g, captionFormatStyle, captionBounds, captionBounds);
					return;
				}
				switch (captionStyle)
				{
				case PanelCaptionStyle.Dark:
					this.a(g, captionBounds, captionFormatStyle.BackColor, captionFormatStyle.BackColorGradient);
					return;
				case PanelCaptionStyle.Light:
					this.a(g, captionBounds, captionFormatStyle.BackColor, captionFormatStyle.BackColorGradient);
					return;
				default:
					this.DrawGradientBackground2(g, captionBounds, captionFormatStyle.BackColor, captionFormatStyle.BackColorGradient, LinearGradientMode.Vertical);
					break;
				}
			}
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x00055CF8 File Offset: 0x00053EF8
		internal new LinearGradientBrush a(Rectangle A_1, Color A_2, Color A_3, LinearGradientMode A_4)
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_1, 1, 1), A_2, A_3, A_4);
			Blend blend = JNSBD.a(A_1.Height);
			if (!this.a.b())
			{
				blend.Factors = new float[]
				{
					0f,
					0.17f,
					0.19f,
					1f,
					1f
				};
			}
			else
			{
				blend.Factors = new float[]
				{
					0f,
					0.5f,
					0.5f,
					1f,
					1f
				};
			}
			linearGradientBrush.Blend = blend;
			return linearGradientBrush;
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x00055D6C File Offset: 0x00053F6C
		internal virtual void DrawGradientBackground2(Graphics g, Rectangle bounds, Color color1, Color color2, LinearGradientMode mode)
		{
			LinearGradientBrush linearGradientBrush = this.a(bounds, color1, color2, mode);
			g.FillRectangle(linearGradientBrush, bounds);
			linearGradientBrush.Dispose();
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00055D98 File Offset: 0x00053F98
		internal new GraphicsPath a(Rectangle A_1, TabAlignment A_2)
		{
			int num = 5;
			GraphicsPath graphicsPath = new GraphicsPath();
			if (A_2 == TabAlignment.Bottom)
			{
				graphicsPath.AddLine(A_1.X, A_1.Y, A_1.X, A_1.Bottom - num);
				graphicsPath.AddArc(A_1.X, A_1.Bottom - num * 2, num * 2, num * 2, 180f, -90f);
				graphicsPath.AddLine(A_1.X + num, A_1.Bottom, A_1.Right - num, A_1.Bottom);
				graphicsPath.AddArc(A_1.Right - num * 2, A_1.Bottom - num * 2, num * 2, num * 2, 90f, -90f);
				graphicsPath.AddLine(A_1.Right, A_1.Bottom - num, A_1.Right, A_1.Top);
			}
			else
			{
				graphicsPath.AddLine(A_1.X, A_1.Bottom, A_1.X, A_1.Y + num);
				graphicsPath.AddArc(A_1.X, A_1.Y, num * 2, num * 2, -180f, 90f);
				graphicsPath.AddLine(A_1.X + num, A_1.Y, A_1.Right - num, A_1.Y);
				graphicsPath.AddArc(A_1.Right - num * 2, A_1.Y, num * 2, num * 2, -90f, 90f);
				graphicsPath.AddLine(A_1.Right, A_1.Y + num, A_1.Right, A_1.Bottom);
			}
			return graphicsPath;
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x00055F38 File Offset: 0x00054138
		internal new GraphicsPath a(Rectangle A_1)
		{
			int num = 3;
			GraphicsPath graphicsPath = new GraphicsPath();
			float value = (float)A_1.Height / 4f;
			int num2 = Convert.ToInt32(value);
			graphicsPath.AddLine(A_1.X - 2, A_1.Bottom, A_1.X + 2, A_1.Bottom - 2);
			graphicsPath.AddLine(A_1.X + 2, A_1.Bottom - 2, A_1.X + A_1.Height - 3, A_1.Top + 3);
			graphicsPath.AddLine(A_1.X + A_1.Height - 3, A_1.Top + 3, A_1.X + A_1.Height + 2, A_1.Top);
			graphicsPath.AddLine(A_1.X + A_1.Height + num2, A_1.Top, A_1.Right - num, A_1.Top);
			graphicsPath.AddArc(A_1.Right - num * 2, A_1.Y, num * 2, num * 2, 270f, 90f);
			graphicsPath.AddLine(A_1.Right, A_1.Y + num, A_1.Right, A_1.Bottom);
			return graphicsPath;
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x00056070 File Offset: 0x00054270
		public override void DrawMdiTabBackground(Graphics g, UIMdiTabGroup tabControl, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isSelected)
		{
			if (bounds.Width > 0 && bounds.Height > 0)
			{
				Color color = base.a().a(PanelColors.Border);
				Color color2 = formatStyle.BackColor;
				if (formatStyle.b() != 0f)
				{
					color2 = JNSBD.a(color2, Color.White, formatStyle.Blend);
				}
				Color color3 = formatStyle.BackColorGradient;
				if (formatStyle.c() != 0f)
				{
					color3 = JNSBD.a(color3, Color.White, formatStyle.c());
				}
				if (isSelected)
				{
					bounds.Height++;
				}
				bounds.Inflate(1, 1);
				bounds.Height--;
				GraphicsPath graphicsPath = this.a(bounds);
				bounds.Height++;
				bounds.Inflate(-1, -1);
				Brush brush;
				if (state == ButtonState.Normal)
				{
					brush = this.a(bounds, color2, color3, LinearGradientMode.Vertical);
				}
				else
				{
					brush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), color2, color3, LinearGradientMode.Vertical);
				}
				g.FillPath(brush, graphicsPath);
				brush.Dispose();
				SmoothingMode smoothingMode = g.SmoothingMode;
				g.SmoothingMode = SmoothingMode.AntiAlias;
				Pen pen = new Pen(color, 1f);
				g.DrawPath(pen, graphicsPath);
				pen.Dispose();
				graphicsPath.Dispose();
				g.SmoothingMode = smoothingMode;
			}
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x000561B0 File Offset: 0x000543B0
		internal override void DrawSeparator(Graphics g, Color borderColor, Rectangle bounds)
		{
			Pen pen = new Pen(base.a().a(PanelColors.TabSeparator));
			g.DrawLine(pen, new Point(bounds.Right - 1, bounds.Y + 3), new Point(bounds.Right - 1, bounds.Bottom - 4));
			pen.Dispose();
			pen = new Pen(Color.White);
			g.DrawLine(pen, new Point(bounds.Right, bounds.Y + 4), new Point(bounds.Right, bounds.Bottom - 3));
			pen.Dispose();
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x00056250 File Offset: 0x00054450
		internal override void DrawAutoHideTabHorizontalBackground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isTopStrip)
		{
			if (bounds.Width > 0 && bounds.Height > 0)
			{
				LinearGradientBrush linearGradientBrush;
				if (state != ButtonState.Normal)
				{
					if (isTopStrip)
					{
						linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), formatStyle.BackColor, formatStyle.BackColorGradient, 90f);
					}
					else
					{
						linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), formatStyle.BackColorGradient, formatStyle.BackColor, 270f);
					}
					g.FillRectangle(linearGradientBrush, bounds);
					linearGradientBrush.Dispose();
					Color color = base.a().a(PanelColors.HotElementBorder);
					Pen pen = new Pen(color);
					JNSBD.a(g, pen, bounds);
					pen.Dispose();
					return;
				}
				if (isTopStrip)
				{
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), base.a().a(PanelColors.Caption), base.a().a(PanelColors.CaptionGradient), 90f);
				}
				else
				{
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), base.a().a(PanelColors.Caption), base.a().a(PanelColors.CaptionGradient), 270f);
				}
				Blend blend = JNSBD.a(bounds.Height);
				if (!this.a.b())
				{
					blend.Factors = new float[]
					{
						0f,
						0.17f,
						0.19f,
						1f,
						1f
					};
				}
				else
				{
					blend.Factors = new float[]
					{
						0f,
						0.5f,
						0.5f,
						1f,
						1f
					};
				}
				linearGradientBrush.Blend = blend;
				g.FillRectangle(linearGradientBrush, bounds);
				linearGradientBrush.Dispose();
				Color color2 = base.a().a(PanelColors.Border);
				Pen pen2 = new Pen(color2);
				JNSBD.a(g, pen2, bounds);
				pen2.Dispose();
			}
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x000563E4 File Offset: 0x000545E4
		internal override void DrawAutoHideTabVerticalBackground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isLeftStrip)
		{
			if (bounds.Width > 0 && bounds.Height > 0)
			{
				LinearGradientBrush linearGradientBrush;
				if (state != ButtonState.Normal)
				{
					if (isLeftStrip)
					{
						linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), formatStyle.BackColor, formatStyle.BackColorGradient, LinearGradientMode.Horizontal);
					}
					else
					{
						linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), formatStyle.BackColorGradient, formatStyle.BackColor, LinearGradientMode.Horizontal);
					}
					g.FillRectangle(linearGradientBrush, bounds);
					linearGradientBrush.Dispose();
					Color color = base.a().a(PanelColors.HotElementBorder);
					Pen pen = new Pen(color);
					JNSBD.a(g, pen, bounds);
					pen.Dispose();
					return;
				}
				if (isLeftStrip)
				{
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), base.a().a(PanelColors.Caption), base.a().a(PanelColors.CaptionGradient), LinearGradientMode.Horizontal);
				}
				else
				{
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), base.a().a(PanelColors.Caption), base.a().a(PanelColors.CaptionGradient), 180f);
				}
				Blend blend = JNSBD.a(bounds.Width);
				if (!this.a.b())
				{
					blend.Factors = new float[]
					{
						0f,
						0.17f,
						0.19f,
						1f,
						1f
					};
				}
				else
				{
					blend.Factors = new float[]
					{
						0f,
						0.5f,
						0.5f,
						1f,
						1f
					};
				}
				linearGradientBrush.Blend = blend;
				g.FillRectangle(linearGradientBrush, bounds);
				linearGradientBrush.Dispose();
				Color color2 = base.a().a(PanelColors.Border);
				Pen pen2 = new Pen(color2);
				JNSBD.a(g, pen2, bounds);
				g.DrawLine(pen2, new Point(bounds.Right - 1, bounds.Y + 3), new Point(bounds.Right - 1, bounds.Bottom - 3));
				pen2.Dispose();
			}
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000565A4 File Offset: 0x000547A4
		internal override void DrawAutoHideStripBackground(Graphics g, Control sender, Rectangle bounds, AutoHideStripDock stripDock)
		{
			Color backColorAutoHideStrip = base.a().BackColorAutoHideStrip;
			Color backColorGradientAutoHideStrip = base.a().BackColorGradientAutoHideStrip;
			if (stripDock == AutoHideStripDock.Top)
			{
				this.a(g, bounds, backColorAutoHideStrip, backColorGradientAutoHideStrip);
				return;
			}
			if (stripDock == AutoHideStripDock.Bottom)
			{
				this.a(g, bounds, backColorGradientAutoHideStrip, backColorAutoHideStrip);
				return;
			}
			if (stripDock == AutoHideStripDock.Left)
			{
				this.b(g, bounds, backColorAutoHideStrip, backColorGradientAutoHideStrip);
				return;
			}
			this.b(g, bounds, backColorGradientAutoHideStrip, backColorAutoHideStrip);
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00056604 File Offset: 0x00054804
		public override void DrawTabHorizontalBackground(Graphics g, UIPanelBase panel, TabAlignment alignment, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds)
		{
			if (bounds.Width > 0 && bounds.Height > 0)
			{
				if (panel != null && (state == ButtonState.Selected || state == ButtonState.Pressed))
				{
					bounds.Inflate(1, 0);
					GraphicsPath graphicsPath = this.a(bounds, alignment);
					bounds.Inflate(-1, 0);
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), formatStyle.BackColor, formatStyle.BackColorGradient, LinearGradientMode.Vertical);
					g.FillPath(linearGradientBrush, graphicsPath);
					linearGradientBrush.Dispose();
					Pen pen = new Pen(panel.al());
					SmoothingMode smoothingMode = g.SmoothingMode;
					g.SmoothingMode = SmoothingMode.AntiAlias;
					g.DrawPath(pen, graphicsPath);
					g.SmoothingMode = smoothingMode;
					pen.Dispose();
					graphicsPath.Dispose();
					formatStyle.b();
					return;
				}
				if (alignment != TabAlignment.Top)
				{
					bounds.Y++;
				}
				else
				{
					bounds.Y--;
				}
				this.DrawSeparator(g, Color.Empty, bounds);
			}
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x000566F8 File Offset: 0x000548F8
		public override void DrawTabStrip(Graphics g, Control sender, Rectangle bounds, UIFormatStyle formatStyle, Color borderColor, PanelDockStyle dockStyle)
		{
			Pen pen = new Pen(borderColor);
			if (dockStyle == PanelDockStyle.Top)
			{
				this.a(g, bounds, formatStyle.BackColorGradient, formatStyle.BackColor);
				g.DrawLine(pen, new Point(bounds.X, bounds.Bottom - 1), new Point(bounds.Right - 1, bounds.Bottom - 1));
			}
			else
			{
				this.a(g, bounds, formatStyle.BackColor, formatStyle.BackColorGradient);
				g.DrawLine(pen, bounds.Location, new Point(bounds.Right - 1, bounds.Top));
			}
			pen.Dispose();
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0005679C File Offset: 0x0005499C
		public override void DrawCaptionBorder(Graphics g, UIPanelBase panel, Rectangle captionBounds)
		{
			Color a_ = panel.q();
			JNSAH.a(g, captionBounds, a_);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x000567B8 File Offset: 0x000549B8
		internal override void DrawAutoHideStripCorner(Graphics g, Control sender, Rectangle bounds, ContentAlignment cornerAlignment)
		{
			Color backColorAutoHideStrip = base.a().BackColorAutoHideStrip;
			Color backColorGradientAutoHideStrip = base.a().BackColorGradientAutoHideStrip;
			Region region;
			if (cornerAlignment == ContentAlignment.TopLeft || cornerAlignment == ContentAlignment.BottomRight)
			{
				region = this.a(bounds);
			}
			else
			{
				region = this.c(bounds);
			}
			Region clip = g.Clip;
			g.Clip = region;
			LinearGradientBrush linearGradientBrush = null;
			if (bounds.Width > 0 && bounds.Height > 0)
			{
				if (cornerAlignment <= ContentAlignment.TopRight)
				{
					if (cornerAlignment != ContentAlignment.TopLeft)
					{
						if (cornerAlignment == ContentAlignment.TopRight)
						{
							linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), backColorAutoHideStrip, backColorGradientAutoHideStrip, LinearGradientMode.Vertical);
						}
					}
					else
					{
						linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), backColorAutoHideStrip, backColorGradientAutoHideStrip, LinearGradientMode.Vertical);
					}
				}
				else if (cornerAlignment != ContentAlignment.BottomLeft)
				{
					if (cornerAlignment == ContentAlignment.BottomRight)
					{
						linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), backColorGradientAutoHideStrip, backColorAutoHideStrip, LinearGradientMode.Horizontal);
					}
				}
				else
				{
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), backColorAutoHideStrip, backColorGradientAutoHideStrip, LinearGradientMode.Horizontal);
				}
			}
			if (linearGradientBrush != null)
			{
				g.FillRectangle(linearGradientBrush, bounds);
				linearGradientBrush.Dispose();
				linearGradientBrush = null;
			}
			region.Dispose();
			if (cornerAlignment == ContentAlignment.TopLeft || cornerAlignment == ContentAlignment.BottomRight)
			{
				region = this.b(bounds);
			}
			else
			{
				region = this.d(bounds);
			}
			g.Clip = region;
			if (bounds.Width > 0 && bounds.Height > 0)
			{
				if (cornerAlignment <= ContentAlignment.TopRight)
				{
					if (cornerAlignment != ContentAlignment.TopLeft)
					{
						if (cornerAlignment == ContentAlignment.TopRight)
						{
							linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), backColorGradientAutoHideStrip, backColorAutoHideStrip, LinearGradientMode.Horizontal);
						}
					}
					else
					{
						linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), backColorAutoHideStrip, backColorGradientAutoHideStrip, LinearGradientMode.Horizontal);
					}
				}
				else if (cornerAlignment != ContentAlignment.BottomLeft)
				{
					if (cornerAlignment == ContentAlignment.BottomRight)
					{
						linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), backColorGradientAutoHideStrip, backColorAutoHideStrip, LinearGradientMode.Vertical);
					}
				}
				else
				{
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), backColorGradientAutoHideStrip, backColorAutoHideStrip, LinearGradientMode.Vertical);
				}
			}
			if (linearGradientBrush != null)
			{
				g.FillRectangle(linearGradientBrush, bounds);
				linearGradientBrush.Dispose();
			}
			g.Clip = clip;
			region.Dispose();
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x0005699C File Offset: 0x00054B9C
		private new Region a(Rectangle A_1)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.StartFigure();
			graphicsPath.AddLine(A_1.X, A_1.Y, A_1.Right, A_1.Top);
			graphicsPath.AddLine(A_1.Right, A_1.Top, A_1.Right, A_1.Bottom);
			graphicsPath.AddLine(A_1.Right, A_1.Bottom, A_1.X, A_1.Y);
			graphicsPath.CloseFigure();
			Region result = new Region(graphicsPath);
			graphicsPath.Dispose();
			return result;
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00056A30 File Offset: 0x00054C30
		private Region b(Rectangle A_1)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.StartFigure();
			graphicsPath.AddLine(A_1.X, A_1.Y, A_1.X, A_1.Bottom);
			graphicsPath.AddLine(A_1.X, A_1.Bottom, A_1.Right, A_1.Bottom);
			graphicsPath.AddLine(A_1.Right, A_1.Bottom, A_1.X, A_1.Y);
			graphicsPath.CloseFigure();
			Region result = new Region(graphicsPath);
			graphicsPath.Dispose();
			return result;
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00056AC4 File Offset: 0x00054CC4
		private Region c(Rectangle A_1)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.StartFigure();
			graphicsPath.AddLine(A_1.X, A_1.Y, A_1.Right, A_1.Y);
			graphicsPath.AddLine(A_1.Right, A_1.Y, A_1.X, A_1.Bottom);
			graphicsPath.AddLine(A_1.X, A_1.Bottom, A_1.X, A_1.Y);
			graphicsPath.CloseFigure();
			Region result = new Region(graphicsPath);
			graphicsPath.Dispose();
			return result;
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00056B58 File Offset: 0x00054D58
		private Region d(Rectangle A_1)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.StartFigure();
			graphicsPath.AddLine(A_1.Right, A_1.Y, A_1.Right, A_1.Bottom);
			graphicsPath.AddLine(A_1.Right, A_1.Bottom, A_1.X, A_1.Bottom);
			graphicsPath.AddLine(A_1.X, A_1.Bottom, A_1.Right, A_1.Y);
			graphicsPath.CloseFigure();
			Region result = new Region(graphicsPath);
			graphicsPath.Dispose();
			return result;
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00056BEC File Offset: 0x00054DEC
		public override void DrawPanelButton(Graphics g, PanelCaptionStyle titleStyle, UIPanelBase panel, PanelButtonType buttonType, Rectangle buttonBounds, ButtonState state, Font font, UIFormatStyle captionFormatStyle, Image buttonImage)
		{
			bool flag = state == ButtonState.Pressed;
			Color a_2;
			if (state == ButtonState.Hot || flag)
			{
				Color backColor = captionFormatStyle.BackColor;
				Color a_ = captionFormatStyle.BackColorGradient;
				if (a_.IsEmpty)
				{
					a_ = backColor;
				}
				this.a(g, buttonBounds, backColor, a_);
				Pen pen = new Pen(this.a.a(PanelColors.HotElementBorder));
				JNSBD.a(g, pen, buttonBounds);
				pen.Dispose();
				a_2 = captionFormatStyle.ForeColor;
			}
			else if (panel != null && panel.g())
			{
				a_2 = captionFormatStyle.ForeColor;
			}
			else
			{
				switch (titleStyle)
				{
				case PanelCaptionStyle.Dark:
					a_2 = this.a.a(PanelColors.DarkCaptionText);
					break;
				case PanelCaptionStyle.Light:
					a_2 = this.a.a(PanelColors.LightCaptionText);
					break;
				default:
					a_2 = this.a.a(PanelColors.CaptionText);
					break;
				}
			}
			if (buttonType == PanelButtonType.CaptionButton)
			{
				if (buttonImage != null)
				{
					Rectangle a_3 = buttonBounds;
					a_3.X = a_3.Right - buttonImage.Width;
					a_3.Width = buttonImage.Width;
					JNSBD.a(g, buttonImage, a_3, a_2);
					buttonBounds.Width -= buttonImage.Width + 2;
				}
				buttonBounds.X += 2;
				UIFormatStyle infoTextStyle = null;
				if (panel != null && panel.InfoText.Length > 0)
				{
					infoTextStyle = panel.b(panel.H());
				}
				this.DrawPanelCaptionForeground(g, titleStyle, panel, buttonBounds, font, captionFormatStyle, infoTextStyle);
				return;
			}
			if (buttonType == PanelButtonType.ScrollLeft)
			{
				Pen pen2 = new Pen(captionFormatStyle.ForeColor);
				buttonBounds.Height--;
				JNSBD.a(g, buttonBounds.Height, buttonBounds, -1, pen2);
				pen2.Dispose();
				return;
			}
			if (buttonType == PanelButtonType.ScrollRight)
			{
				Pen pen3 = new Pen(captionFormatStyle.ForeColor);
				buttonBounds.Height--;
				JNSBD.a(g, buttonBounds.Height, buttonBounds, 1, pen3);
				pen3.Dispose();
				return;
			}
			if (buttonImage != null)
			{
				JNSBD.a(g, buttonImage, buttonBounds, a_2);
			}
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00056DDA File Offset: 0x00054FDA
		public override void DrawResizeBarBackground(Graphics g, UIPanelBase panel, Rectangle bounds)
		{
			this.a(g, bounds, base.a().BackColorResizeBar, base.a().BackColorGradientResizeBar);
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00056DFC File Offset: 0x00054FFC
		public override void DrawGrabItem(Graphics g, Rectangle bounds)
		{
			Brush brush = new SolidBrush(Color.FromArgb(40, 50, 71));
			Brush brush2 = new SolidBrush(Color.FromArgb(249, 249, 251));
			Brush brush3 = new SolidBrush(Color.FromArgb(97, 116, 142));
			Rectangle rectangle = bounds;
			rectangle.X += (rectangle.Width - 4) / 2;
			rectangle.Inflate(0, -5);
			while (rectangle.Height > 4)
			{
				Rectangle rect = new Rectangle(rectangle.Left + 1, rectangle.Top + 2, 2, 2);
				g.FillRectangle(brush, rect);
				rect.Offset(1, 1);
				g.FillRectangle(brush2, rect);
				rect.Size = new Size(1, 1);
				g.FillRectangle(brush3, rect);
				rectangle.Y += 4;
				rectangle.Height -= 4;
			}
			brush.Dispose();
			brush2.Dispose();
			brush3.Dispose();
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x00056F04 File Offset: 0x00055104
		public override void DrawBarGroupButtonBorder(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state)
		{
			Color borderPanelColor = base.a().DefaultPanelSettings.BorderPanelColor;
			Pen pen = new Pen(borderPanelColor);
			JNSBD.a(g, pen, bounds);
			pen.Dispose();
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00056F38 File Offset: 0x00055138
		public override void DrawBarGroupButtonBackground(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state, UIFormatStyle formatStyle)
		{
			this.a(g, bounds, formatStyle.BackColor, formatStyle.BackColorGradient);
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00056F50 File Offset: 0x00055150
		internal new void a(Graphics A_1, Rectangle A_2, Color A_3, Color A_4)
		{
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return;
			}
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_2, 1, 1), A_3, A_4, LinearGradientMode.Vertical);
			A_1.FillRectangle(linearGradientBrush, A_2);
			linearGradientBrush.Dispose();
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00056F94 File Offset: 0x00055194
		internal void b(Graphics A_1, Rectangle A_2, Color A_3, Color A_4)
		{
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return;
			}
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(A_2, 1, 1), A_3, A_4, LinearGradientMode.Horizontal);
			A_1.FillRectangle(linearGradientBrush, A_2);
			linearGradientBrush.Dispose();
		}
	}
}
