using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200005B RID: 91
	internal class JNSAY : JNSAI
	{
		// Token: 0x06000F71 RID: 3953 RVA: 0x000581F8 File Offset: 0x000563F8
		internal JNSAY(UIPanelManager manager) : base(manager, false)
		{
			this.a = new JNSDH(PanelVisualStyle.Office2007, true, this.a, manager.Office2007ColorScheme, manager.Office2007CustomColor);
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x00058224 File Offset: 0x00056424
		public override void DrawPanelCaptionBackground(Graphics g, PanelCaptionStyle captionStyle, UIPanelBase panel, Rectangle captionBounds, UIFormatStyle captionFormatStyle)
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle();
			if (panel.g())
			{
				uiformatStyle.BackColor = base.a().a(PanelColors.ActiveCaption);
				uiformatStyle.BackColorGradient = base.a().a(PanelColors.ActiveCaptionGradient);
				captionBounds.Inflate(0, -1);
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

		// Token: 0x06000F73 RID: 3955 RVA: 0x00058304 File Offset: 0x00056504
		internal override void DrawGradientBackground2(Graphics g, Rectangle bounds, Color color1, Color color2, LinearGradientMode mode)
		{
			using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(bounds, color1, color2, mode))
			{
				g.FillRectangle(linearGradientBrush, bounds);
			}
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x00058344 File Offset: 0x00056544
		public override void DrawCaptionBorder(Graphics g, UIPanelBase panel, Rectangle captionBounds)
		{
			Color a_ = panel.q();
			JNSAH.a(g, captionBounds, a_);
			Rectangle rectangle = captionBounds;
			rectangle.Inflate(-1, -1);
			if (panel.h() != PanelCaptionStyle.Dark)
			{
				using (Pen pen = new Pen(Color.White))
				{
					g.DrawLine(pen, rectangle.X, rectangle.Y, rectangle.X, rectangle.Bottom - 1);
					g.DrawLine(pen, rectangle.X, rectangle.Y, rectangle.Right - 1, rectangle.Y);
				}
			}
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x000583E8 File Offset: 0x000565E8
		internal override void DrawAutoHideStripBackground(Graphics g, Control sender, Rectangle bounds, AutoHideStripDock stripDock)
		{
			Color a_ = this.a.a(PanelColors.AutoHideStrip);
			Color a_2 = this.a.a(PanelColors.AutoHideStripGradient);
			this.a(g, sender, bounds, a_, a_2);
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x0005841C File Offset: 0x0005661C
		public override void DrawBackground(Graphics g, Control sender, Rectangle rect)
		{
			this.a(g, sender, rect, base.a().a(PanelColors.Splitter), base.a().a(PanelColors.SplitterGradient));
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x00058444 File Offset: 0x00056644
		internal new void a(Graphics A_1, Control A_2, Rectangle A_3, Color A_4, Color A_5)
		{
			if (A_3.Width <= 0 || A_3.Height <= 0)
			{
				return;
			}
			Brush brush;
			if (!A_5.IsEmpty)
			{
				int height = base.a().ContainerControl.Height;
				Point point = Point.Empty;
				if (A_2 != null)
				{
					point = base.a().a(A_2, A_3.Location);
					point.Y -= A_3.Y;
				}
				Rectangle rect = new Rectangle(0, -point.Y, A_3.Width, height);
				brush = new LinearGradientBrush(rect, A_4, A_5, LinearGradientMode.Vertical);
			}
			else
			{
				brush = new SolidBrush(A_4);
			}
			A_1.FillRectangle(brush, A_3);
			brush.Dispose();
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x000584F0 File Offset: 0x000566F0
		public override void DrawBarGroupButtonBackground(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state, UIFormatStyle formatStyle)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			new UIFormatStyle();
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
			Color color = Color.Empty;
			Color color2 = Color.Empty;
			Color color3 = Color.Empty;
			Color color4 = Color.Empty;
			if (flag3)
			{
				color = Color.FromArgb(255, 189, 105);
				color2 = Color.FromArgb(255, 172, 66);
				color3 = Color.FromArgb(251, 140, 60);
				color4 = Color.FromArgb(254, 217, 105);
			}
			else if (flag)
			{
				color = Color.FromArgb(255, 217, 170);
				color2 = Color.FromArgb(255, 187, 110);
				color3 = Color.FromArgb(255, 171, 63);
				color4 = Color.FromArgb(254, 225, 122);
			}
			else if (flag2)
			{
				color = Color.FromArgb(255, 254, 228);
				color2 = Color.FromArgb(255, 232, 167);
				color3 = Color.FromArgb(255, 215, 103);
				color4 = Color.FromArgb(255, 230, 158);
			}
			else
			{
				color = base.a().a(PanelColors.OutlookButton);
				color2 = base.a().a(PanelColors.OutlookButtonLightGradient);
				color3 = base.a().a(PanelColors.OutlookButtonGradient);
				color4 = base.a().a(PanelColors.OutlookButtonDarkGradient);
			}
			int num = (int)((double)bounds.Height * 0.4);
			Rectangle rect = new Rectangle(bounds.X, bounds.Y, bounds.Width, num);
			Rectangle rect2 = new Rectangle(bounds.X, rect.Bottom, bounds.Width, bounds.Height - num);
			using (Brush brush = new LinearGradientBrush(rect, color, color2, LinearGradientMode.Vertical))
			{
				g.FillRectangle(brush, rect);
			}
			rect2.Y--;
			using (Brush brush2 = new LinearGradientBrush(rect2, color3, color4, LinearGradientMode.Vertical))
			{
				rect2.Y++;
				g.FillRectangle(brush2, rect2);
			}
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x00058768 File Offset: 0x00056968
		public override void DrawResizeBarBackground(Graphics g, UIPanelBase panel, Rectangle bounds)
		{
			using (Pen pen = new Pen(base.a().a(PanelColors.Border)))
			{
				bounds = JNSBD.a(g, pen, bounds);
			}
			using (Pen pen2 = new Pen(Color.White))
			{
				g.DrawLine(pen2, bounds.X, bounds.Y, bounds.Right - 1, bounds.Y);
			}
			bounds.Y++;
			bounds.Height--;
			base.a(g, bounds, base.a().a(PanelColors.OutlookResizeBar), base.a().a(PanelColors.OutlookResizeBarGradient));
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00058838 File Offset: 0x00056A38
		public override void DrawResizeBarGrabHandle(Graphics g, UIPanelBase panel, Rectangle bounds)
		{
			int num = bounds.Left + (bounds.Width - 19) / 2;
			Brush brush = new SolidBrush(base.a().a(PanelColors.Border));
			Brush brush2 = new SolidBrush(Color.FromArgb(249, 249, 251));
			Brush brush3 = new SolidBrush(Color.FromArgb(130, base.a().a(PanelColors.Border)));
			for (int i = 0; i < 5; i++)
			{
				Rectangle rect = new Rectangle(num, bounds.Top + 3, 2, 2);
				g.FillRectangle(brush, rect);
				rect.Offset(1, 1);
				g.FillRectangle(brush2, rect);
				rect.Size = new Size(1, 1);
				g.FillRectangle(brush3, rect);
				num += 4;
			}
			brush.Dispose();
			brush2.Dispose();
			brush3.Dispose();
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00058918 File Offset: 0x00056B18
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
				base.a(g, buttonBounds, backColor, a_);
				Color color;
				if (flag)
				{
					color = this.a.a(PanelColors.PressedElementBorder);
				}
				else
				{
					color = this.a.a(PanelColors.HotElementBorder);
				}
				Pen pen = new Pen(color);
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
					if (this.a.f())
					{
						a_2 = this.a.a(PanelColors.DarkCaptionText);
					}
					else
					{
						a_2 = this.a.a(PanelColors.CaptionText);
					}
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

		// Token: 0x06000F7C RID: 3964 RVA: 0x00058B3C File Offset: 0x00056D3C
		internal override void DrawSeparator(Graphics g, Color borderColor, Rectangle bounds)
		{
			Pen pen = new Pen(base.a().a(PanelColors.TabSeparator));
			g.DrawLine(pen, new Point(bounds.Right - 1, bounds.Y + 3), new Point(bounds.Right - 1, bounds.Bottom - 4));
			pen.Dispose();
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00058B98 File Offset: 0x00056D98
		internal override void DrawAutoHideTabVerticalBackground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isLeftStrip)
		{
			Color color = base.a().a(PanelColors.Border);
			if (isLeftStrip)
			{
				bounds.X += 4;
				bounds.Width -= 3;
			}
			else
			{
				bounds.X--;
				bounds.Width -= 3;
			}
			formatStyle.BackgroundGradientMode = BackgroundGradientMode.Vertical;
			JNSBD.a(g, formatStyle, bounds, bounds);
			using (Pen pen = new Pen(color))
			{
				JNSBD.a(g, pen, bounds);
			}
			using (Pen pen2 = new Pen(Color.White))
			{
				g.DrawLine(pen2, bounds.X + 1, bounds.Y + 1, bounds.Right - 2, bounds.Y + 1);
				g.DrawLine(pen2, bounds.X + 1, bounds.Y + 1, bounds.X + 1, bounds.Bottom - 2);
			}
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00058CB0 File Offset: 0x00056EB0
		internal override void DrawAutoHideTabVerticalForeground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, Font font, ButtonState state, Rectangle bounds, bool drawText, bool drawImage)
		{
			if (panel.DockStyle == PanelDockStyle.Left)
			{
				bounds.X += 3;
				bounds.Width -= 3;
			}
			else
			{
				bounds.X -= 2;
				bounds.Width -= 3;
			}
			base.DrawAutoHideTabVerticalForeground(g, panel, formatStyle, font, state, bounds, drawText, drawImage);
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00058D18 File Offset: 0x00056F18
		internal override void DrawAutoHideTabHorizontalBackground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isTopStrip)
		{
			Color color = base.a().a(PanelColors.Border);
			if (isTopStrip)
			{
				bounds.Y += 4;
				bounds.Height -= 3;
			}
			else
			{
				bounds.Y--;
				bounds.Height -= 3;
			}
			formatStyle.BackgroundGradientMode = BackgroundGradientMode.Vertical;
			JNSBD.a(g, formatStyle, bounds, bounds);
			using (Pen pen = new Pen(color))
			{
				JNSBD.a(g, pen, bounds);
			}
			using (Pen pen2 = new Pen(Color.White))
			{
				g.DrawLine(pen2, bounds.X + 1, bounds.Y + 1, bounds.Right - 2, bounds.Y + 1);
				g.DrawLine(pen2, bounds.X + 1, bounds.Y + 1, bounds.X + 1, bounds.Bottom - 2);
			}
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x00058E30 File Offset: 0x00057030
		internal override void DrawAutoHideTabHorizontalForeground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, Font font, ButtonState state, Rectangle bounds, bool drawText, bool drawImage)
		{
			if (panel.DockStyle == PanelDockStyle.Top)
			{
				bounds.Y += 3;
				bounds.Height -= 3;
			}
			else
			{
				bounds.Y -= 2;
				bounds.Height -= 3;
			}
			base.DrawAutoHideTabHorizontalForeground(g, panel, formatStyle, font, state, bounds, drawText, drawImage);
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00058E97 File Offset: 0x00057097
		public override void DrawMdiTabBackground(Graphics g, UIMdiTabGroup tabControl, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isSelected)
		{
			base.DrawMdiTabBackground(g, tabControl, formatStyle, state, bounds, isSelected);
		}
	}
}
