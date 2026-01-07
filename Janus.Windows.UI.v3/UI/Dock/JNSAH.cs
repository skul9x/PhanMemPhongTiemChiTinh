using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000043 RID: 67
	internal class JNSAH
	{
		// Token: 0x06000D83 RID: 3459 RVA: 0x0004D99A File Offset: 0x0004BB9A
		internal JNSAH(UIPanelManager manager) : this(manager, true)
		{
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0004D9A4 File Offset: 0x0004BBA4
		protected JNSAH(UIPanelManager manager, bool createScheme)
		{
			this.a = manager;
			this.a = this.a.UseCompatibleTextRendering;
			this.a = this.a.v();
			if (createScheme)
			{
				this.a = new JNSDH(PanelVisualStyle.Standard, false, this.a, manager.Office2007ColorScheme, manager.Office2007CustomColor);
			}
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x0004DA02 File Offset: 0x0004BC02
		internal JNSDH a()
		{
			return this.a;
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x0004DA0C File Offset: 0x0004BC0C
		internal virtual void DrawInnerAreaBackground(Graphics g, Rectangle rect, PanelInnerAreaStyle style)
		{
			Brush brush = null;
			switch (style)
			{
			case PanelInnerAreaStyle.ContainerPanel:
				brush = new SolidBrush(this.a.GetDefaultColor(PanelColors.InnerContainer));
				break;
			case PanelInnerAreaStyle.Window:
				brush = new SolidBrush(this.a.GetDefaultColor(PanelColors.InnerWindow));
				break;
			case PanelInnerAreaStyle.AppWorkspace:
				brush = new SolidBrush(this.a.GetDefaultColor(PanelColors.InnerWorkspace));
				break;
			}
			if (brush != null)
			{
				g.FillRectangle(brush, rect);
				brush.Dispose();
			}
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x0004DA84 File Offset: 0x0004BC84
		public virtual void DrawFloatingBorder(Graphics g, UIPanelBase panel, Rectangle borderRect)
		{
			Rectangle a_ = borderRect;
			a_.Offset(1, 1);
			a_.Width--;
			a_.Height--;
			JNSBD.a(g, this.a.a(PanelColors.FloatingWindowBorder), a_, BorderStyle.Raised);
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0004DAD0 File Offset: 0x0004BCD0
		public virtual int GetCaptionSize(UIPanelBase panel, Font font, UIFormatStyle captionStyle)
		{
			int num = -1;
			try
			{
				num = font.Height;
				num += 6;
				JNSH a_ = panel.@as();
				int num2 = this.a.a(a_).Height;
				num2 += 7;
				if (num2 > num)
				{
					num = num2;
				}
			}
			catch
			{
			}
			return num;
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0004DB28 File Offset: 0x0004BD28
		public virtual void DrawPanelButton(Graphics g, PanelCaptionStyle titleStyle, UIPanelBase panel, PanelButtonType buttonType, Rectangle buttonBounds, ButtonState state, Font font, UIFormatStyle captionFormatStyle, Image buttonImage)
		{
			bool flag = (state & ButtonState.Pressed) == ButtonState.Pressed;
			bool flag2 = (state & ButtonState.Hot) == ButtonState.Hot;
			if (flag || (flag2 && buttonBounds.Width > 0 && buttonBounds.Height > 0))
			{
				if (!captionFormatStyle.BackColorGradient.IsEmpty)
				{
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(buttonBounds, 1, 1), captionFormatStyle.BackColor, captionFormatStyle.BackColorGradient, LinearGradientMode.Vertical);
					g.FillRectangle(linearGradientBrush, buttonBounds);
					linearGradientBrush.Dispose();
				}
				else
				{
					Brush brush = new SolidBrush(captionFormatStyle.BackColor);
					g.FillRectangle(brush, buttonBounds);
					brush.Dispose();
				}
			}
			if (buttonType == PanelButtonType.ScrollLeft)
			{
				Pen pen = new Pen(captionFormatStyle.ForeColor);
				buttonBounds.Y++;
				JNSBD.b(g, buttonBounds.Height, buttonBounds, -1, pen, state != ButtonState.Disabled);
				buttonBounds.Y--;
				pen.Dispose();
			}
			else if (buttonType == PanelButtonType.ScrollRight)
			{
				Pen pen2 = new Pen(captionFormatStyle.ForeColor);
				buttonBounds.Y++;
				JNSBD.b(g, buttonBounds.Height, buttonBounds, 1, pen2, state != ButtonState.Disabled);
				buttonBounds.Y--;
				pen2.Dispose();
			}
			else if (buttonImage != null)
			{
				Rectangle a_ = buttonBounds;
				a_.X = a_.Right - a_.Height;
				a_.Width = a_.Height;
				JNSBD.a(g, buttonImage, a_, captionFormatStyle.ForeColor);
			}
			if (buttonType == PanelButtonType.CaptionButton)
			{
				UIFormatStyle infoTextStyle = null;
				if (panel != null && panel.InfoText.Length > 0)
				{
					infoTextStyle = panel.b(panel.H());
				}
				this.DrawPanelCaptionForeground(g, titleStyle, panel, buttonBounds, font, captionFormatStyle, infoTextStyle);
			}
			if (state != ButtonState.Normal && state != ButtonState.Disabled)
			{
				Pen pen3 = new Pen(this.a.GetDefaultColor(PanelColors.HotElementBorder));
				JNSBD.a(g, pen3, buttonBounds);
				pen3.Dispose();
			}
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0004DD10 File Offset: 0x0004BF10
		public virtual void DrawTabStrip(Graphics g, Control sender, Rectangle bounds, UIFormatStyle formatStyle, Color borderColor, PanelDockStyle dockStyle)
		{
			JNSBD.a(g, formatStyle, bounds, bounds);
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

		// Token: 0x06000D8B RID: 3467 RVA: 0x0004DD92 File Offset: 0x0004BF92
		public virtual void DrawTabHorizontal(Graphics g, UIPanelBase panel, TabAlignment alignment, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds)
		{
			if (alignment == TabAlignment.Top)
			{
				bounds.Offset(0, 1);
			}
			this.DrawTabHorizontalBackground(g, panel, alignment, formatStyle, state, bounds);
			this.DrawTabHorizontalForeground(g, panel, formatStyle, state, bounds);
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0004DDC0 File Offset: 0x0004BFC0
		public virtual void DrawMdiTabBackground(Graphics g, UIMdiTabGroup tabControl, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isSelectedTab)
		{
			Color borderColor = this.a.TabbedMdiSettings.BorderColor;
			if (state == ButtonState.Selected || state == ButtonState.Pressed)
			{
				bounds.Inflate(1, 0);
				bounds.Height++;
				JNSBD.a(g, formatStyle, bounds, bounds);
				g.DrawLine(SystemPens.ControlLightLight, new Point(bounds.X, bounds.Top), new Point(bounds.X, bounds.Bottom - 1));
				g.DrawLine(SystemPens.ControlLightLight, new Point(bounds.X, bounds.Top), new Point(bounds.Right, bounds.Top));
				Pen pen = new Pen(borderColor);
				g.DrawLine(pen, new Point(bounds.Right, bounds.Top), new Point(bounds.Right, bounds.Bottom - 1));
				pen.Dispose();
				return;
			}
			JNSBD.a(g, formatStyle, bounds, bounds);
			Pen pen2 = new Pen(borderColor);
			g.DrawLine(pen2, new Point(bounds.Right - 1, bounds.Y + 3), new Point(bounds.Right - 1, bounds.Bottom - 3));
			pen2.Dispose();
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0004DEFC File Offset: 0x0004C0FC
		public virtual void DrawMdiTabForeground(Graphics g, UIMdiTabGroup tabControl, UIMdiChildTab tab, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, Rectangle clipRect)
		{
			string text = tab.Text;
			Font a_ = formatStyle.a(tabControl.Font);
			int num = bounds.X;
			JNSH jnsh = tab.a();
			Size size = tab.a();
			if (!jnsh.a())
			{
				if (jnsh.a != null)
				{
					num += 2;
					Rectangle a_2 = new Rectangle(num, bounds.Y + (bounds.Height - size.Height) / 2 + 2, size.Width, size.Height);
					if (a_2.Right <= clipRect.Right)
					{
						JNSBD.a(g, jnsh.a, a_2, true, JNSBD.a(ColorName.Control, this.a));
					}
					num += size.Width + 2;
				}
				else
				{
					num += 2;
					jnsh.a(g, new Rectangle(num, bounds.Y + (bounds.Height - size.Height) / 2 + 2, size.Width, size.Height), true);
					num += size.Width + 2;
				}
			}
			if (text != null && text.Length > 0 && formatStyle.a() != null)
			{
				Rectangle a_3 = Rectangle.FromLTRB(num, bounds.Y + 1, bounds.Right, bounds.Bottom);
				if (a_3.Width > 0)
				{
					JNSBW jnsbw = new JNSBW(!this.a);
					jnsbw.a(StringAlignment.Near);
					jnsbw.b(StringAlignment.Center);
					jnsbw.a(tabControl.PanelManager.TabbedMdiSettings.TabCaptionTrimming);
					jnsbw.a(false);
					jnsbw.a(g, text, a_3, a_, formatStyle.a());
					jnsbw.c();
				}
			}
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0004E09D File Offset: 0x0004C29D
		public virtual void DrawMdiBackground(Graphics g, Rectangle bounds, UIFormatStyle style)
		{
			JNSBD.a(g, style, bounds, bounds);
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0004E0A8 File Offset: 0x0004C2A8
		public virtual void DrawTabHorizontalBackground(Graphics g, UIPanelBase panel, TabAlignment alignment, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds)
		{
			Color color = panel.al();
			if (state == ButtonState.Selected || state == ButtonState.Pressed)
			{
				bounds.Inflate(1, 0);
				JNSBD.a(g, formatStyle, bounds, bounds);
				Pen pen = new Pen(color);
				g.DrawLine(pen, new Point(bounds.X, bounds.Bottom), new Point(bounds.Right, bounds.Bottom));
				g.DrawLine(pen, new Point(bounds.Right, bounds.Bottom), new Point(bounds.Right, bounds.Y));
				if (alignment == TabAlignment.Bottom)
				{
					g.DrawLine(SystemPens.ControlLightLight, bounds.Location, new Point(bounds.X, bounds.Bottom));
				}
				else
				{
					g.DrawLine(SystemPens.ControlLightLight, bounds.Location, new Point(bounds.Right, bounds.Top));
				}
				pen.Dispose();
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
			this.DrawSeparator(g, color, bounds);
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x0004E1D0 File Offset: 0x0004C3D0
		internal virtual void DrawSeparator(Graphics g, Color borderColor, Rectangle bounds)
		{
			Pen pen = new Pen(borderColor);
			g.DrawLine(pen, new Point(bounds.Right - 1, bounds.Y + 3), new Point(bounds.Right - 1, bounds.Bottom - 3));
			pen.Dispose();
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0004E220 File Offset: 0x0004C420
		public virtual void DrawTabHorizontalForeground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds)
		{
			Font a_ = panel.a(formatStyle);
			int num = bounds.X;
			JNSH jnsh = panel.@as();
			if (!jnsh.a())
			{
				Size a_2 = this.a.a(jnsh);
				num += 4;
				JNSAH.a(g, jnsh, num, bounds.Y + (bounds.Height - a_2.Height) / 2, a_2, panel.Enabled);
				num += a_2.Width;
			}
			num += 4;
			if (panel.Text != null && panel.Text.Length > 0 && formatStyle.a() != null)
			{
				Rectangle a_3 = Rectangle.FromLTRB(num, bounds.Y, bounds.Right, bounds.Bottom);
				if (a_3.Width > 0)
				{
					JNSBW jnsbw = new JNSBW(!this.a);
					jnsbw.b(StringAlignment.Center);
					jnsbw.a(StringTrimming.EllipsisCharacter);
					jnsbw.a(false);
					jnsbw.a(g, panel.Text, a_3, a_, formatStyle.a());
					jnsbw.c();
				}
			}
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0004E324 File Offset: 0x0004C524
		public virtual void DrawBackground(Graphics g, Control sender, Rectangle rect)
		{
			Brush brush = new SolidBrush(this.a.BackColorSplitter);
			g.FillRectangle(brush, rect);
			brush.Dispose();
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0004E350 File Offset: 0x0004C550
		public virtual void DrawPanelCaptionBackground(Graphics g, PanelCaptionStyle captionStyle, UIPanelBase panel, Rectangle captionBounds, UIFormatStyle captionFormatStyle)
		{
			JNSAH.a(g, captionBounds, captionFormatStyle);
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0004E35C File Offset: 0x0004C55C
		internal static void a(Graphics A_0, Rectangle A_1, UIFormatStyle A_2)
		{
			JNSBD.a(A_0, A_2, A_1, A_1);
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0004E368 File Offset: 0x0004C568
		public virtual void DrawPanelCaptionForeground(Graphics g, PanelCaptionStyle titleStyle, UIPanelBase panel, Rectangle textBounds, Font font, UIFormatStyle captionFormatStyle, UIFormatStyle infoTextStyle)
		{
			JNSBW jnsbw = new JNSBW(!this.a);
			if (panel != null)
			{
				switch (panel.ay())
				{
				case PanelTextAlignment.Near:
					jnsbw.a(StringAlignment.Near);
					break;
				case PanelTextAlignment.Center:
					jnsbw.a(StringAlignment.Center);
					break;
				case PanelTextAlignment.Far:
					jnsbw.a(StringAlignment.Far);
					break;
				}
			}
			else
			{
				jnsbw.a(StringAlignment.Near);
			}
			jnsbw.a(StringTrimming.EllipsisCharacter);
			jnsbw.b(StringAlignment.Center);
			jnsbw.a(false);
			string text = panel.Text;
			PanelCaptionDisplayMode panelCaptionDisplayMode = panel.aq();
			if (panelCaptionDisplayMode == PanelCaptionDisplayMode.Image || panelCaptionDisplayMode == PanelCaptionDisplayMode.ImageAndText)
			{
				JNSH jnsh = panel.@as();
				if (!jnsh.a())
				{
					Size a_ = this.a.a(jnsh);
					if (panel.az() == PanelImageAlignment.Near)
					{
						JNSAH.a(g, jnsh, textBounds.X, textBounds.Top + (textBounds.Height - a_.Height) / 2, a_, panel.Enabled);
						textBounds.X += a_.Width + 4;
						textBounds.Width -= a_.Width + 4;
					}
					else
					{
						JNSAH.a(g, jnsh, textBounds.Right - a_.Width - 4, textBounds.Top + (textBounds.Height - a_.Height) / 2, a_, panel.Enabled);
						textBounds.Width -= a_.Width + 4;
					}
				}
			}
			if (panelCaptionDisplayMode == PanelCaptionDisplayMode.ImageAndText || panelCaptionDisplayMode == PanelCaptionDisplayMode.Text)
			{
				if (font != null && text.Length > 0 && captionFormatStyle.a() != null)
				{
					jnsbw.a(g, text, textBounds, font, captionFormatStyle.a());
				}
				if (panel.InfoText.Length > 0)
				{
					if (panel.ay() == PanelTextAlignment.Near)
					{
						SizeF sizeF = jnsbw.a(g, text, font, 0);
						sizeF.Width += 4f;
						if (sizeF.Width < (float)textBounds.Width)
						{
							textBounds.X += (int)sizeF.Width;
							textBounds.Width -= (int)sizeF.Width + 4;
						}
						else
						{
							textBounds = Rectangle.Empty;
						}
					}
					else if (panel.ay() == PanelTextAlignment.Far)
					{
						SizeF sizeF2 = jnsbw.a(g, text, font, 0);
						sizeF2.Width += 4f;
						if (sizeF2.Width < (float)textBounds.Width)
						{
							textBounds.Width -= (int)sizeF2.Width;
						}
						else
						{
							textBounds = Rectangle.Empty;
						}
					}
				}
				if (panel.InfoText.Length > 0 && textBounds.Width > 0)
				{
					switch (panel.aA())
					{
					case PanelTextAlignment.Near:
						jnsbw.a(StringAlignment.Near);
						break;
					case PanelTextAlignment.Center:
						jnsbw.a(StringAlignment.Center);
						break;
					case PanelTextAlignment.Far:
						jnsbw.a(StringAlignment.Far);
						break;
					}
					if (infoTextStyle != null)
					{
						Font font2 = infoTextStyle.a(font);
						if (font2 != null && infoTextStyle != null && infoTextStyle.a() != null)
						{
							jnsbw.a(g, panel.InfoText, textBounds, font2, infoTextStyle.a());
						}
					}
				}
			}
			jnsbw.c();
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x0004E670 File Offset: 0x0004C870
		internal static void a(Graphics A_0, JNSH A_1, int A_2, int A_3, Size A_4, bool A_5)
		{
			if (A_1.a != null)
			{
				JNSBD.a(A_0, A_1.a, new Rectangle(A_2, A_3, A_4.Width, A_4.Height), A_5, SystemColors.Control);
				return;
			}
			A_1.a(A_0, new Rectangle(A_2, A_3, A_4.Width, A_4.Height), A_5);
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x0004E6CC File Offset: 0x0004C8CC
		internal static void a(Graphics A_0, Rectangle A_1, Color A_2)
		{
			if (!A_2.IsEmpty && A_2.A > 0)
			{
				Pen pen = new Pen(A_2);
				JNSBD.a(A_0, pen, A_1);
				pen.Dispose();
			}
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x0004E704 File Offset: 0x0004C904
		public virtual void DrawCaptionBorder(Graphics g, UIPanelBase panel, Rectangle captionBounds)
		{
			Color a_ = panel.q();
			JNSAH.a(g, captionBounds, a_);
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x0004E720 File Offset: 0x0004C920
		public virtual void DrawPanelBorder(Graphics g, UIPanelBase panel, Rectangle borderRect)
		{
			if (panel == null)
			{
				JNSAH.b(g, borderRect, this.a.DefaultPanelSettings.BorderPanelColor);
				return;
			}
			JNSAH.b(g, borderRect, panel.al());
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x0004E74A File Offset: 0x0004C94A
		public virtual void ResetDefaultColors()
		{
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x0004E74C File Offset: 0x0004C94C
		internal static void b(Graphics A_0, Rectangle A_1, Color A_2)
		{
			Pen pen = new Pen(A_2);
			JNSBD.a(A_0, pen, A_1);
			pen.Dispose();
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0004E76F File Offset: 0x0004C96F
		public UIPanelManager a()
		{
			return this.a;
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0004E778 File Offset: 0x0004C978
		public virtual void DrawResizeBarBackground(Graphics g, UIPanelBase panel, Rectangle bounds)
		{
			Brush brush = new SolidBrush(this.a().BackColorResizeBar);
			g.FillRectangle(brush, bounds);
			brush.Dispose();
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x0004E7A4 File Offset: 0x0004C9A4
		public virtual void DrawResizeBarGrabHandle(Graphics g, UIPanelBase panel, Rectangle bounds)
		{
			int num = bounds.Left + (bounds.Width - 35) / 2;
			Brush brush = new SolidBrush(Color.FromArgb(40, 50, 71));
			Brush brush2 = new SolidBrush(Color.FromArgb(249, 249, 251));
			Brush brush3 = new SolidBrush(Color.FromArgb(97, 116, 142));
			for (int i = 0; i < 9; i++)
			{
				Rectangle rect = new Rectangle(num, bounds.Top + 2, 2, 2);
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

		// Token: 0x06000D9F RID: 3487 RVA: 0x0004E877 File Offset: 0x0004CA77
		public virtual void DrawResizeBar(Graphics g, UIPanelBase panel, Rectangle bounds)
		{
			this.DrawResizeBarBackground(g, panel, bounds);
			this.DrawResizeBarGrabHandle(g, panel, bounds);
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0004E88B File Offset: 0x0004CA8B
		public virtual void DrawBarGroupSmallButton(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state, JNSH image, UIFormatStyle formatStyle)
		{
			this.DrawBarGroupSmallButtonBackground(g, panel, bounds, state, formatStyle);
			this.DrawBarGroupSmallButtonForeground(g, panel, bounds, image, state, formatStyle);
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x0004E8A9 File Offset: 0x0004CAA9
		public virtual void DrawBarGroupSmallButtonBackground(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state, UIFormatStyle formatStyle)
		{
			if (state != ButtonState.Normal)
			{
				this.DrawBarGroupButtonBackground(g, panel, bounds, state, formatStyle);
			}
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x0004E8BC File Offset: 0x0004CABC
		public virtual void DrawBarGroupSmallButtonForeground(Graphics g, UIPanelBase panel, Rectangle bounds, JNSH imageHolder, ButtonState state, UIFormatStyle formatStyle)
		{
			Rectangle rectangle = bounds;
			if (imageHolder != null)
			{
				Size a_ = new Size(16, 16);
				rectangle.Y += (rectangle.Height - a_.Height) / 2;
				rectangle.X += (rectangle.Width - a_.Width) / 2;
				JNSAH.a(g, imageHolder, rectangle.X, rectangle.Y, a_, panel.Enabled);
			}
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x0004E938 File Offset: 0x0004CB38
		public virtual void DrawGrabItem(Graphics g, Rectangle bounds)
		{
			Color color = JNSBD.a(JNSBD.a(ColorName.ControlDark, this.a), JNSBD.a(ColorName.Window, this.a), 0.75f);
			Brush brush = new SolidBrush(color);
			Brush brush2 = new SolidBrush(JNSBD.a(ColorName.Window, this.a));
			Rectangle rectangle = bounds;
			rectangle.X += (rectangle.Width - 4) / 2;
			rectangle.Inflate(0, -5);
			while (rectangle.Height > 4)
			{
				Rectangle rect = new Rectangle(rectangle.Left + 2, rectangle.Y + 1, 2, 2);
				g.FillRectangle(brush2, rect);
				rect.Offset(-1, -1);
				g.FillRectangle(brush, rect);
				rectangle.Y += 4;
				rectangle.Height -= 4;
			}
			brush.Dispose();
			brush2.Dispose();
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x0004EA1C File Offset: 0x0004CC1C
		public virtual void DrawBarGroupButton(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state, JNSH image, string text, UIFormatStyle formatStyle, Font font)
		{
			if (!panel.Enabled)
			{
				state = ButtonState.Disabled;
			}
			this.DrawBarGroupButtonBackground(g, panel, bounds, state, formatStyle);
			this.DrawBarGroupButtonForeground(g, panel, bounds, text, image, state, formatStyle, font);
			this.DrawBarGroupButtonBorder(g, panel, bounds, state);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x0004EA60 File Offset: 0x0004CC60
		public virtual void DrawBarGroupButtonBackground(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state, UIFormatStyle formatStyle)
		{
			Brush brush = formatStyle.a(bounds);
			if (brush != null)
			{
				g.FillRectangle(brush, bounds);
			}
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x0004EA84 File Offset: 0x0004CC84
		public virtual void DrawBarGroupButtonForeground(Graphics g, UIPanelBase panel, Rectangle bounds, string text, JNSH image, ButtonState state, UIFormatStyle formatStyle, Font font)
		{
			Brush brush = formatStyle.a();
			JNSBW jnsbw = new JNSBW(!this.a);
			jnsbw.a(false);
			jnsbw.a(StringTrimming.EllipsisCharacter);
			jnsbw.a(StringAlignment.Near);
			jnsbw.b(StringAlignment.Center);
			Rectangle rectangle = bounds;
			int num = 8;
			if (panel.T())
			{
				num = 12;
			}
			rectangle.X += num;
			rectangle.Width -= num;
			Rectangle rectangle2 = rectangle;
			if (image != null)
			{
				Size a_ = this.a.a(image);
				JNSAH.a(g, image, rectangle2.X, rectangle2.Y + (rectangle2.Height - a_.Height) / 2, a_, panel.Enabled);
				rectangle = Rectangle.FromLTRB(rectangle2.X + a_.Width + 8, bounds.Top, bounds.Right, bounds.Bottom);
			}
			if (brush != null && rectangle.Width > 0)
			{
				jnsbw.a(g, panel.Text, rectangle, font, brush);
			}
			jnsbw.c();
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0004EB88 File Offset: 0x0004CD88
		public virtual void DrawBarGroupButtonBorder(Graphics g, UIPanelBase panel, Rectangle bounds, ButtonState state)
		{
			Color color;
			if (panel.ParentGroup != null)
			{
				color = panel.ParentGroup.al();
			}
			else
			{
				color = panel.al();
			}
			Pen pen = new Pen(color);
			JNSBD.a(g, pen, bounds);
			pen.Dispose();
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0004EBC8 File Offset: 0x0004CDC8
		internal virtual void DrawBarGroupChevron(Graphics g, Rectangle bounds, ButtonState state, UIFormatStyle formatStyle)
		{
			Image image = JNSBD.a(JNSAC.g());
			Rectangle rect = new Rectangle(bounds.X + (bounds.Width - image.Width) / 2, bounds.Top + (bounds.Height - image.Height) / 2, image.Width, image.Height);
			g.DrawImage(image, rect);
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0004EC2C File Offset: 0x0004CE2C
		internal virtual void DrawAutoHideStripBackground(Graphics g, Control sender, Rectangle bounds, AutoHideStripDock stripDock)
		{
			Brush brush = new SolidBrush(this.a.BackColorAutoHideStrip);
			if (brush != null)
			{
				g.FillRectangle(brush, bounds);
				brush.Dispose();
			}
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0004EC5C File Offset: 0x0004CE5C
		internal virtual void DrawAutoHideStripCorner(Graphics g, Control sender, Rectangle bounds, ContentAlignment cornerAlignment)
		{
			Brush brush = new SolidBrush(this.a.BackColorAutoHideStrip);
			if (brush != null)
			{
				g.FillRectangle(brush, bounds);
				brush.Dispose();
			}
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x0004EC8C File Offset: 0x0004CE8C
		internal virtual void DrawAutoHideTabHorizontal(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, Font font, ButtonState state, Rectangle bounds, bool drawText, bool drawImage, bool isTopStrip)
		{
			this.DrawAutoHideTabHorizontalBackground(g, panel, formatStyle, state, bounds, isTopStrip);
			this.DrawAutoHideTabHorizontalForeground(g, panel, formatStyle, font, state, bounds, drawText, drawImage);
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0004ECBC File Offset: 0x0004CEBC
		internal virtual void DrawAutoHideTabHorizontalBackground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isTopStrip)
		{
			Color borderPanelColor = this.a.DefaultPanelSettings.BorderPanelColor;
			Brush brush = formatStyle.a(bounds);
			if (brush != null)
			{
				g.FillRectangle(brush, bounds);
				brush.Dispose();
			}
			Pen pen = new Pen(borderPanelColor);
			JNSBD.a(g, pen, bounds);
			g.DrawLine(pen, new Point(bounds.Right - 1, bounds.Y + 3), new Point(bounds.Right - 1, bounds.Bottom - 3));
			pen.Dispose();
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x0004ED44 File Offset: 0x0004CF44
		internal virtual void DrawAutoHideTabHorizontalForeground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, Font font, ButtonState state, Rectangle bounds, bool drawText, bool drawImage)
		{
			int num = bounds.X;
			if (drawImage)
			{
				JNSH jnsh = panel.@as();
				Size a_ = this.a.a(jnsh);
				if (!jnsh.a())
				{
					num += 4;
					JNSAH.a(g, jnsh, num, bounds.Y + (bounds.Height - a_.Height) / 2, a_, panel.Enabled);
					num += a_.Width;
				}
			}
			num += 4;
			if (drawText && panel.Text != null && panel.Text.Length > 0 && formatStyle.a() != null)
			{
				Rectangle a_2 = Rectangle.FromLTRB(num, bounds.Y, bounds.Right, bounds.Bottom);
				if (a_2.Width > 0)
				{
					JNSBW jnsbw = new JNSBW(!this.a);
					jnsbw.b(StringAlignment.Center);
					jnsbw.a(StringAlignment.Near);
					jnsbw.a(StringTrimming.EllipsisCharacter);
					jnsbw.a(false);
					jnsbw.a(g, panel.Text, a_2, font, formatStyle.a());
					jnsbw.c();
				}
			}
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x0004EE50 File Offset: 0x0004D050
		internal virtual void DrawAutoHideTabVertical(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, Font font, ButtonState state, Rectangle bounds, bool drawText, bool drawImage, bool isLeftStrip)
		{
			this.DrawAutoHideTabVerticalBackground(g, panel, formatStyle, state, bounds, isLeftStrip);
			this.DrawAutoHideTabVerticalForeground(g, panel, formatStyle, font, state, bounds, drawText, drawImage);
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x0004EE80 File Offset: 0x0004D080
		internal virtual void DrawAutoHideTabVerticalBackground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, ButtonState state, Rectangle bounds, bool isLeftStrip)
		{
			Color borderPanelColor = this.a.DefaultPanelSettings.BorderPanelColor;
			JNSBD.a(g, formatStyle, bounds, bounds);
			Pen pen = new Pen(borderPanelColor);
			JNSBD.a(g, pen, bounds);
			g.DrawLine(pen, new Point(bounds.Right - 1, bounds.Y + 3), new Point(bounds.Right - 1, bounds.Bottom - 3));
			pen.Dispose();
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x0004EEF8 File Offset: 0x0004D0F8
		internal virtual void DrawAutoHideTabVerticalForeground(Graphics g, UIPanelBase panel, UIFormatStyle formatStyle, Font font, ButtonState state, Rectangle bounds, bool drawText, bool drawImage)
		{
			int num = bounds.Y;
			if (drawImage)
			{
				JNSH jnsh = panel.@as();
				if (!jnsh.a())
				{
					Size a_ = this.a.a(jnsh);
					num += 4;
					JNSAH.a(g, jnsh, bounds.X + (bounds.Width - a_.Width) / 2, num, a_, panel.Enabled);
					num += a_.Height;
				}
			}
			num += 4;
			if (drawText && panel.Text != null && panel.Text.Length > 0 && formatStyle.a() != null)
			{
				Rectangle a_2 = Rectangle.FromLTRB(bounds.X, num, bounds.Right, bounds.Bottom);
				if (a_2.Height > 0)
				{
					JNSBW jnsbw = new JNSBW(!this.a);
					jnsbw.b(StringAlignment.Center);
					jnsbw.a(StringTrimming.EllipsisCharacter);
					jnsbw.a(StringAlignment.Near);
					jnsbw.d(true);
					jnsbw.a(false);
					jnsbw.a(g, panel.Text, a_2, font, formatStyle.a());
					jnsbw.c();
				}
			}
		}

		// Token: 0x040004D3 RID: 1235
		protected JNSDH a;

		// Token: 0x040004D4 RID: 1236
		private UIPanelManager a;

		// Token: 0x040004D5 RID: 1237
		protected JanusColorScheme a;

		// Token: 0x040004D6 RID: 1238
		private bool a;
	}
}
