using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000057 RID: 87
	internal class JNSCQ : JNSAI
	{
		// Token: 0x06000F24 RID: 3876 RVA: 0x00055575 File Offset: 0x00053775
		internal JNSCQ(UIPanelManager manager) : base(manager, false)
		{
			this.a = new JNSDH(PanelVisualStyle.Office2003, true, this.a, manager.Office2007ColorScheme, manager.Office2007CustomColor);
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x000555A0 File Offset: 0x000537A0
		public override void DrawPanelCaptionBackground(Graphics g, PanelCaptionStyle captionStyle, UIPanelBase panel, Rectangle captionBounds, UIFormatStyle captionFormatStyle)
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			if (panel.g())
			{
				uiformatStyle.BackColor = base.a().a(PanelColors.ActiveCaption);
				uiformatStyle.BackColorGradient = base.a().a(PanelColors.ActiveCaptionGradient);
			}
			else
			{
				switch (captionStyle)
				{
				case PanelCaptionStyle.Dark:
					uiformatStyle.BackColor = base.a().a(PanelColors.DarkCaption);
					uiformatStyle.BackColorGradient = base.a().a(PanelColors.DarkCaptionGradient);
					break;
				case PanelCaptionStyle.Light:
					uiformatStyle.BackColor = base.a().a(PanelColors.LightCaption);
					uiformatStyle.BackColorGradient = base.a().a(PanelColors.LightCaptionGradient);
					break;
				default:
					uiformatStyle.BackColor = base.a().a(PanelColors.Caption);
					uiformatStyle.BackColorGradient = base.a().a(PanelColors.CaptionGradient);
					break;
				}
			}
			base.DrawPanelCaptionBackground(g, captionStyle, panel, captionBounds, uiformatStyle);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x00055678 File Offset: 0x00053878
		public override void DrawPanelButton(Graphics g, PanelCaptionStyle titleStyle, UIPanelBase panel, PanelButtonType buttonType, Rectangle buttonBounds, ButtonState state, Font font, UIFormatStyle captionFormatStyle, Image buttonImage)
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			bool flag = (state & ButtonState.Pressed) == ButtonState.Pressed;
			bool flag2 = (state & ButtonState.Hot) == ButtonState.Hot;
			bool flag3 = (state & ButtonState.Disabled) == ButtonState.Disabled;
			if (flag)
			{
				uiformatStyle.ForeColor = base.a().a(PanelColors.PressedElementText);
				uiformatStyle.BackColor = base.a().a(PanelColors.PressedElement);
				uiformatStyle.BackColorGradient = base.a().a(PanelColors.PressedElementGradient);
			}
			else if (flag2)
			{
				uiformatStyle.ForeColor = base.a().a(PanelColors.HotElementText);
				uiformatStyle.BackColor = base.a().a(PanelColors.HotElement);
				uiformatStyle.BackColorGradient = base.a().a(PanelColors.HotElementGradient);
			}
			else if (flag3)
			{
				uiformatStyle.ForeColor = base.a().a(PanelColors.DisabledText);
			}
			uiformatStyle = captionFormatStyle.a(uiformatStyle);
			base.DrawPanelButton(g, titleStyle, panel, buttonType, buttonBounds, state, font, uiformatStyle, buttonImage);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00055754 File Offset: 0x00053954
		public override void DrawBarGroupButtonBackground(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state, UIFormatStyle formatStyle)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			if ((state & ButtonState.Selected) != ButtonState.Normal)
			{
				if ((state & ButtonState.Hot) != ButtonState.Normal)
				{
					flag3 = true;
				}
				else
				{
					flag = true;
				}
			}
			else if ((state & ButtonState.Hot) != ButtonState.Normal)
			{
				flag2 = true;
			}
			else if ((state & ButtonState.Pressed) != ButtonState.Normal)
			{
				flag3 = true;
			}
			if (flag3)
			{
				uiformatStyle.BackColor = base.a().a(PanelColors.PressedElement);
				uiformatStyle.BackColorGradient = base.a().a(PanelColors.PressedElementGradient);
			}
			else if (flag)
			{
				uiformatStyle.BackColor = base.a().a(PanelColors.SelectedElement);
				uiformatStyle.BackColorGradient = base.a().a(PanelColors.SelectedElementGradient);
			}
			else if (flag2)
			{
				uiformatStyle.BackColor = base.a().a(PanelColors.HotElement);
				uiformatStyle.BackColorGradient = base.a().a(PanelColors.HotElementGradient);
			}
			else
			{
				uiformatStyle.BackColor = base.a().a(PanelColors.OutlookButton);
				uiformatStyle.BackColorGradient = base.a().a(PanelColors.OutlookButtonGradient);
			}
			base.DrawBarGroupButtonBackground(g, panel, bounds, state, uiformatStyle);
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00055848 File Offset: 0x00053A48
		internal override void DrawAutoHideStripBackground(Graphics g, Control sender, Rectangle bounds, AutoHideStripDock stripDock)
		{
			Color color = this.a.a(PanelColors.AutoHideStrip);
			Color color2 = this.a.a(PanelColors.AutoHideStripGradient);
			if (stripDock == AutoHideStripDock.Top)
			{
				base.a(g, bounds, color, color2);
				return;
			}
			if (stripDock == AutoHideStripDock.Bottom)
			{
				base.a(g, bounds, color2, color);
				return;
			}
			if (stripDock == AutoHideStripDock.Left)
			{
				base.b(g, bounds, color, color2);
				return;
			}
			base.b(g, bounds, color2, color);
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x000558AA File Offset: 0x00053AAA
		public override void DrawResizeBarBackground(Graphics g, UIPanelBase panel, Rectangle bounds)
		{
			base.a(g, bounds, base.a().a(PanelColors.OutlookResizeBar), base.a().a(PanelColors.OutlookResizeBarGradient));
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x000558D0 File Offset: 0x00053AD0
		public override void DrawBackground(Graphics g, Control sender, Rectangle rect)
		{
			Brush brush = new SolidBrush(base.a().a(PanelColors.Splitter));
			g.FillRectangle(brush, rect);
			brush.Dispose();
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x00055900 File Offset: 0x00053B00
		public override void DrawTabHorizontalBackground(Graphics g, UIPanelBase panel, TabAlignment alignment, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds)
		{
			if (bounds.Width > 0 && bounds.Height > 0)
			{
				if (panel != null && (state == ButtonState.Selected || state == ButtonState.Pressed))
				{
					bounds.Inflate(1, 0);
					bounds.Height--;
					GraphicsPath graphicsPath = base.a(bounds, alignment);
					bounds.Height++;
					bounds.Inflate(-1, 0);
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(bounds, 1, 1), base.a().a(PanelColors.CaptionGradient), base.a().a(PanelColors.Caption), LinearGradientMode.Vertical);
					g.FillPath(linearGradientBrush, graphicsPath);
					linearGradientBrush.Dispose();
					Pen pen = new Pen(base.a().a(PanelColors.Border));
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

		// Token: 0x06000F2C RID: 3884 RVA: 0x00055A20 File Offset: 0x00053C20
		public override void DrawCaptionBorder(Graphics g, UIPanelBase panel, Rectangle captionBounds)
		{
			Color a_ = base.a().a(PanelColors.Border);
			JNSAH.a(g, captionBounds, a_);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00055A44 File Offset: 0x00053C44
		public override void DrawTabStrip(Graphics g, Control sender, Rectangle bounds, UIFormatStyle formatStyle, Color borderColor, PanelDockStyle dockStyle)
		{
			if (borderColor.IsEmpty)
			{
				borderColor = base.a().a(PanelColors.Border);
			}
			formatStyle.BackgroundGradientMode = BackgroundGradientMode.Vertical;
			if (formatStyle.BackColor.IsEmpty)
			{
				if (dockStyle == PanelDockStyle.Top)
				{
					formatStyle.BackColor = base.a().a(PanelColors.TabStripGradient);
				}
				else
				{
					formatStyle.BackColor = base.a().a(PanelColors.TabStrip);
				}
			}
			if (formatStyle.BackColorGradient.IsEmpty)
			{
				if (dockStyle == PanelDockStyle.Top)
				{
					formatStyle.BackColorGradient = base.a().a(PanelColors.TabStrip);
				}
				else
				{
					formatStyle.BackColorGradient = base.a().a(PanelColors.TabStripGradient);
				}
			}
			base.DrawTabStrip(g, sender, bounds, formatStyle, borderColor, dockStyle);
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00055B00 File Offset: 0x00053D00
		public override void DrawBarGroupButtonBorder(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state)
		{
			Color color = base.a().a(PanelColors.Border);
			Pen pen = new Pen(color);
			JNSBD.a(g, pen, bounds);
			pen.Dispose();
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x00055B31 File Offset: 0x00053D31
		public override void DrawPanelBorder(Graphics g, UIPanelBase panel, Rectangle borderRect)
		{
			JNSAH.b(g, borderRect, base.a().a(PanelColors.Border));
		}
	}
}
