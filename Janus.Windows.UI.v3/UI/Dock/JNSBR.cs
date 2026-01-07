using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Windows.UI.Internal;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200005A RID: 90
	internal class JNSBR : JNSAH
	{
		// Token: 0x06000F5D RID: 3933 RVA: 0x00057559 File Offset: 0x00055759
		protected JNSBR(UIPanelManager manager, bool createColorScheme) : base(manager, createColorScheme)
		{
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00057563 File Offset: 0x00055763
		internal JNSBR(UIPanelManager manager) : base(manager, false)
		{
			this.a = new JNSDH(PanelVisualStyle.VS2005, false, this.a, manager.Office2007ColorScheme, manager.Office2007CustomColor);
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x0005758C File Offset: 0x0005578C
		public override int GetCaptionSize(UIPanelBase panel, Font font, UIFormatStyle captionStyle)
		{
			int num = font.Height;
			num += 5;
			JNSH a_ = panel.@as();
			int num2 = base.a().a(a_).Height;
			num2 += 2;
			if (num2 > num)
			{
				num = num2;
			}
			return num;
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x000575D0 File Offset: 0x000557D0
		public override void DrawPanelCaptionBackground(Graphics g, PanelCaptionStyle captionStyle, UIPanelBase panel, Rectangle captionBounds, UIFormatStyle captionFormatStyle)
		{
			if (captionBounds.Width > 0 && captionBounds.Height > 0)
			{
				if (captionFormatStyle.BackgroundGradientMode != BackgroundGradientMode.Empty)
				{
					JNSBD.a(g, captionFormatStyle, captionBounds, captionBounds);
					return;
				}
				if (panel.ContainsFocus)
				{
					this.a(g, captionBounds, captionFormatStyle.BackColor, captionFormatStyle.BackColorGradient);
					return;
				}
				JNSAH.a(g, captionBounds, captionFormatStyle);
			}
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00057631 File Offset: 0x00055831
		public override void DrawBackground(Graphics g, Control sender, Rectangle rect)
		{
			this.a(g, sender, rect, base.a().BackColorSplitter, base.a().BackColorGradientSplitter);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00057652 File Offset: 0x00055852
		internal override void DrawAutoHideStripBackground(Graphics g, Control sender, Rectangle bounds, AutoHideStripDock stripDock)
		{
			this.a(g, sender, bounds, base.a().BackColorAutoHideStrip, base.a().BackColorGradientAutoHideStrip);
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00057673 File Offset: 0x00055873
		internal override void DrawAutoHideStripCorner(Graphics g, Control sender, Rectangle bounds, ContentAlignment cornerAlignment)
		{
			this.a(g, sender, bounds, base.a().BackColorAutoHideStrip, base.a().BackColorGradientAutoHideStrip);
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00057694 File Offset: 0x00055894
		internal override void DrawAutoHideTabVerticalBackground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isLeftStrip)
		{
			if (bounds.Width > 0 && bounds.Height > 0)
			{
				bounds.Inflate(1, 0);
				GraphicsPath graphicsPath;
				if (isLeftStrip)
				{
					graphicsPath = this.a(bounds, TabStripAlignment.Left);
				}
				else
				{
					graphicsPath = this.a(bounds, TabStripAlignment.Right);
				}
				bounds.Inflate(-1, 0);
				Brush brush;
				if (!formatStyle.BackColorGradient.IsEmpty)
				{
					brush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), formatStyle.BackColor, formatStyle.BackColorGradient, LinearGradientMode.Vertical);
				}
				else
				{
					brush = new SolidBrush(formatStyle.BackColor);
				}
				g.FillPath(brush, graphicsPath);
				brush.Dispose();
				Pen pen = new Pen(panel.al());
				g.DrawPath(pen, graphicsPath);
				pen.Dispose();
				graphicsPath.Dispose();
			}
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x00057750 File Offset: 0x00055950
		internal override void DrawAutoHideTabHorizontalBackground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isTopStrip)
		{
			if (bounds.Width > 0 && bounds.Height > 0)
			{
				bounds.Inflate(0, 1);
				GraphicsPath graphicsPath;
				if (isTopStrip)
				{
					graphicsPath = this.a(bounds, TabStripAlignment.Bottom);
				}
				else
				{
					graphicsPath = this.a(bounds, TabStripAlignment.Top);
				}
				bounds.Inflate(0, -1);
				Brush brush;
				if (!formatStyle.BackColorGradient.IsEmpty)
				{
					brush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), formatStyle.BackColor, formatStyle.BackColorGradient, LinearGradientMode.Vertical);
				}
				else
				{
					brush = new SolidBrush(formatStyle.BackColor);
				}
				g.FillPath(brush, graphicsPath);
				brush.Dispose();
				Pen pen = new Pen(panel.al());
				g.DrawPath(pen, graphicsPath);
				pen.Dispose();
				graphicsPath.Dispose();
			}
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x0005780C File Offset: 0x00055A0C
		public override void DrawTabHorizontalBackground(Graphics g, UIPanelBase panel, TabAlignment alignment, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds)
		{
			if (bounds.Width > 0 && bounds.Height > 0)
			{
				if (panel != null && (state == ButtonState.Selected || state == ButtonState.Pressed))
				{
					bounds.Inflate(1, 0);
					GraphicsPath graphicsPath;
					if (alignment == TabAlignment.Top)
					{
						graphicsPath = this.a(bounds, TabStripAlignment.Top);
					}
					else
					{
						graphicsPath = this.a(bounds, TabStripAlignment.Bottom);
					}
					bounds.Inflate(-1, 0);
					Brush brush;
					if (!formatStyle.BackColorGradient.IsEmpty)
					{
						brush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), formatStyle.BackColor, formatStyle.BackColorGradient, LinearGradientMode.Vertical);
					}
					else
					{
						brush = new SolidBrush(formatStyle.BackColor);
					}
					g.FillPath(brush, graphicsPath);
					brush.Dispose();
					Pen pen = new Pen(panel.al());
					g.DrawPath(pen, graphicsPath);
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
				JNSBD.a(g, formatStyle, bounds, bounds);
				this.DrawSeparator(g, base.a().a(PanelColors.TabSeparator), bounds);
			}
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x0005792C File Offset: 0x00055B2C
		public override void DrawResizeBarBackground(Graphics g, UIPanelBase panel, Rectangle bounds)
		{
			this.a(g, bounds, base.a().BackColorResizeBar, base.a().BackColorGradientResizeBar);
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x0005794C File Offset: 0x00055B4C
		public override void DrawFloatingBorder(Graphics g, UIPanelBase panel, Rectangle borderRect)
		{
			this.DrawBackground(g, null, borderRect);
			Pen pen = new Pen(this.a.a(PanelColors.FloatingWindowBorder));
			JNSBD.a(g, pen, borderRect);
			borderRect.Inflate(-1, -1);
			JNSBD.a(g, pen, borderRect);
			pen.Dispose();
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00057998 File Offset: 0x00055B98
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
				if (!color3.IsEmpty)
				{
					brush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), color2, color3, LinearGradientMode.Vertical);
				}
				else
				{
					brush = new SolidBrush(color2);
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

		// Token: 0x06000F6A RID: 3946 RVA: 0x00057AD8 File Offset: 0x00055CD8
		public override void DrawBarGroupButtonBorder(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state)
		{
			Color borderPanelColor = base.a().DefaultPanelSettings.BorderPanelColor;
			Pen pen = new Pen(borderPanelColor);
			JNSBD.a(g, pen, bounds);
			pen.Dispose();
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00057B0C File Offset: 0x00055D0C
		public override void DrawBarGroupButtonBackground(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state, UIFormatStyle formatStyle)
		{
			if (!formatStyle.BackColorGradient.IsEmpty)
			{
				this.a(g, bounds, formatStyle.BackColor, formatStyle.BackColorGradient);
				return;
			}
			Brush brush = new SolidBrush(formatStyle.BackColor);
			g.FillRectangle(brush, bounds);
			brush.Dispose();
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x00057B5C File Offset: 0x00055D5C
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

		// Token: 0x06000F6D RID: 3949 RVA: 0x00057C94 File Offset: 0x00055E94
		internal new GraphicsPath a(Rectangle A_1, TabStripAlignment A_2)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			switch (A_2)
			{
			case TabStripAlignment.Top:
				graphicsPath.AddLine(A_1.X, A_1.Bottom - 1, A_1.X, A_1.Y + 2);
				graphicsPath.AddLine(A_1.X, A_1.Y + 2, A_1.X + 2, A_1.Y);
				graphicsPath.AddLine(A_1.X + 2, A_1.Y, A_1.Right - 3, A_1.Y);
				graphicsPath.AddLine(A_1.Right - 3, A_1.Y, A_1.Right - 1, A_1.Y + 2);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Y + 2, A_1.Right - 1, A_1.Bottom - 1);
				break;
			case TabStripAlignment.Left:
				graphicsPath.AddLine(A_1.X, A_1.Y, A_1.Right - 3, A_1.Y);
				graphicsPath.AddLine(A_1.Right - 3, A_1.Y, A_1.Right - 1, A_1.Y + 2);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Y + 2, A_1.Right - 1, A_1.Bottom - 3);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Bottom - 3, A_1.Right - 3, A_1.Bottom - 1);
				graphicsPath.AddLine(A_1.Right - 3, A_1.Bottom - 1, A_1.X, A_1.Bottom - 1);
				break;
			case TabStripAlignment.Right:
				graphicsPath.AddLine(A_1.Right - 1, A_1.Y, A_1.X + 2, A_1.Y);
				graphicsPath.AddLine(A_1.X + 2, A_1.Y, A_1.X, A_1.Y + 2);
				graphicsPath.AddLine(A_1.X, A_1.Y + 2, A_1.X, A_1.Bottom - 3);
				graphicsPath.AddLine(A_1.X, A_1.Bottom - 3, A_1.X + 2, A_1.Bottom - 1);
				graphicsPath.AddLine(A_1.X + 2, A_1.Bottom - 1, A_1.Right - 1, A_1.Bottom - 1);
				break;
			case TabStripAlignment.Bottom:
				graphicsPath.AddLine(A_1.X, A_1.Y, A_1.X, A_1.Bottom - 3);
				graphicsPath.AddLine(A_1.X, A_1.Bottom - 3, A_1.X + 2, A_1.Bottom - 1);
				graphicsPath.AddLine(A_1.X + 2, A_1.Bottom - 1, A_1.Right - 3, A_1.Bottom - 1);
				graphicsPath.AddLine(A_1.Right - 3, A_1.Bottom - 1, A_1.Right - 1, A_1.Bottom - 3);
				graphicsPath.AddLine(A_1.Right - 1, A_1.Bottom - 3, A_1.Right - 1, A_1.Y);
				break;
			}
			return graphicsPath;
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x00057FEC File Offset: 0x000561EC
		internal new void a(Graphics A_1, Rectangle A_2, Color A_3, Color A_4)
		{
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return;
			}
			Brush brush;
			if (!A_4.IsEmpty)
			{
				brush = new LinearGradientBrush(Rectangle.Inflate(A_2, 1, 1), A_3, A_4, LinearGradientMode.Vertical);
			}
			else
			{
				brush = new SolidBrush(A_3);
			}
			A_1.FillRectangle(brush, A_2);
			brush.Dispose();
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00058044 File Offset: 0x00056244
		internal new void a(Graphics A_1, Control A_2, Rectangle A_3, Color A_4, Color A_5)
		{
			if (A_3.Width <= 0 || A_3.Height <= 0)
			{
				return;
			}
			Brush brush;
			if (!A_5.IsEmpty)
			{
				int num = base.a().ContainerControl.Width;
				if (num < 700)
				{
					num = 700;
				}
				Point point = Point.Empty;
				if (A_2 != null)
				{
					point = base.a().a(A_2, A_3.Location);
				}
				Rectangle rect = new Rectangle(-point.X, 0, num, A_3.Height);
				brush = new LinearGradientBrush(rect, A_4, A_5, LinearGradientMode.Horizontal);
				Blend blend = new Blend(3);
				blend.Positions = new float[]
				{
					0f,
					700f / (float)num,
					1f
				};
				blend.Factors = new float[]
				{
					0f,
					1f,
					1f
				};
				((LinearGradientBrush)brush).Blend = blend;
			}
			else
			{
				brush = new SolidBrush(A_4);
			}
			A_1.FillRectangle(brush, A_3);
			brush.Dispose();
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x0005814C File Offset: 0x0005634C
		public override void DrawTabStrip(Graphics g, Control sender, Rectangle bounds, UIFormatStyle formatStyle, Color borderColor, PanelDockStyle dockStyle)
		{
			if (!formatStyle.BackColorGradient.IsEmpty)
			{
				this.a(g, sender, bounds, formatStyle.BackColor, formatStyle.BackColorGradient);
			}
			else
			{
				JNSBD.a(g, formatStyle, bounds, bounds);
			}
			Pen pen = new Pen(borderColor);
			if (dockStyle == PanelDockStyle.Top)
			{
				g.DrawLine(pen, new Point(bounds.X, bounds.Bottom - 1), new Point(bounds.Right - 1, bounds.Bottom - 1));
			}
			else
			{
				g.DrawLine(pen, bounds.Location, new Point(bounds.Right - 1, bounds.Top));
			}
			pen.Dispose();
		}
	}
}
