using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000059 RID: 89
	internal class JNSBS : JNSBR
	{
		// Token: 0x06000F4E RID: 3918 RVA: 0x00056FD8 File Offset: 0x000551D8
		internal JNSBS(UIPanelManager manager) : base(manager, false)
		{
			this.a = new JNSDH(PanelVisualStyle.VS2005, true, this.a, manager.Office2007ColorScheme, manager.Office2007CustomColor);
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00057004 File Offset: 0x00055204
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

		// Token: 0x06000F50 RID: 3920 RVA: 0x000570DA File Offset: 0x000552DA
		public override void DrawBackground(Graphics g, Control sender, Rectangle rect)
		{
			base.a(g, sender, rect, base.a().a(PanelColors.Splitter), base.a().a(PanelColors.SplitterGradient));
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x000570FF File Offset: 0x000552FF
		internal override void DrawAutoHideStripBackground(Graphics g, Control sender, Rectangle bounds, AutoHideStripDock stripDock)
		{
			base.a(g, sender, bounds, base.a().a(PanelColors.AutoHideStrip), base.a().a(PanelColors.AutoHideStripGradient));
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x00057124 File Offset: 0x00055324
		internal override void DrawAutoHideStripCorner(Graphics g, Control sender, Rectangle bounds, ContentAlignment cornerAlignment)
		{
			base.a(g, sender, bounds, base.a().a(PanelColors.AutoHideStrip), base.a().a(PanelColors.AutoHideStripGradient));
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x0005714C File Offset: 0x0005534C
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

		// Token: 0x06000F54 RID: 3924 RVA: 0x00057228 File Offset: 0x00055428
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
						graphicsPath = base.a(bounds, TabStripAlignment.Top);
					}
					else
					{
						graphicsPath = base.a(bounds, TabStripAlignment.Bottom);
					}
					bounds.Inflate(-1, 0);
					Brush brush = new SolidBrush(base.a().a(PanelColors.SelectedTab));
					g.FillPath(brush, graphicsPath);
					brush.Dispose();
					Pen pen = new Pen(base.a().a(PanelColors.Border));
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
				this.DrawSeparator(g, base.a().a(PanelColors.TabSeparator), bounds);
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x00057315 File Offset: 0x00055515
		internal override void DrawAutoHideTabHorizontalBackground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isTopStrip)
		{
			formatStyle.BackColor = this.a.a(PanelColors.AutoHideTab);
			formatStyle.BackColor = this.a.a(PanelColors.AutoHideTabGradient);
			base.DrawAutoHideTabHorizontalBackground(g, panel, formatStyle, state, bounds, isTopStrip);
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x0005734C File Offset: 0x0005554C
		internal override void DrawAutoHideTabVerticalBackground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isLeftStrip)
		{
			formatStyle.BackColor = this.a.a(PanelColors.AutoHideTab);
			formatStyle.BackColor = this.a.a(PanelColors.AutoHideTabGradient);
			base.DrawAutoHideTabVerticalBackground(g, panel, formatStyle, state, bounds, isLeftStrip);
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00057384 File Offset: 0x00055584
		public override void DrawBarGroupButtonBorder(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state)
		{
			Color color = base.a().a(PanelColors.Border);
			Pen pen = new Pen(color);
			JNSBD.a(g, pen, bounds);
			pen.Dispose();
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x000573B8 File Offset: 0x000555B8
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

		// Token: 0x06000F59 RID: 3929 RVA: 0x000574AC File Offset: 0x000556AC
		public override void DrawTabStrip(Graphics g, Control sender, Rectangle bounds, UIFormatStyle formatStyle, Color borderColor, PanelDockStyle dockStyle)
		{
			formatStyle.BackColor = this.a.a(PanelColors.TabStrip);
			formatStyle.BackColorGradient = this.a.a(PanelColors.TabStripGradient);
			base.DrawTabStrip(g, sender, bounds, formatStyle, this.a.a(PanelColors.Border), dockStyle);
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x000574FC File Offset: 0x000556FC
		public override void DrawCaptionBorder(Graphics g, UIPanelBase panel, Rectangle captionBounds)
		{
			Color a_ = base.a().a(PanelColors.Border);
			JNSAH.a(g, captionBounds, a_);
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x0005751F File Offset: 0x0005571F
		public override void DrawPanelBorder(Graphics g, UIPanelBase panel, Rectangle borderRect)
		{
			JNSAH.b(g, borderRect, base.a().a(PanelColors.Border));
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00057535 File Offset: 0x00055735
		public override void DrawResizeBarBackground(Graphics g, UIPanelBase panel, Rectangle bounds)
		{
			base.a(g, bounds, base.a().a(PanelColors.OutlookResizeBar), base.a().a(PanelColors.OutlookResizeBarGradient));
		}
	}
}
