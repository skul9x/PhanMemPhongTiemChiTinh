using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200008A RID: 138
	internal class JNSAU : JNSAC
	{
		// Token: 0x06001220 RID: 4640 RVA: 0x000733B7 File Offset: 0x000715B7
		internal JNSAU(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x000733C1 File Offset: 0x000715C1
		internal override void OnDispose()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x000733DD File Offset: 0x000715DD
		internal new Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.a.a().a(GridColors.HeaderBorder));
			}
			return this.a;
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x00073409 File Offset: 0x00071609
		internal override void PaintGridlines(Graphics g, JNSN item, Rectangle rect)
		{
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x0007340C File Offset: 0x0007160C
		internal override Brush GetBackBrush(Rectangle rect, JNSN item, GridEXFormatStyle style, bool selected, bool focused)
		{
			Color color = Color.Empty;
			Color color2 = Color.Empty;
			if (this.a.a() != null)
			{
				ColorBlend colorBlend;
				if (item.d)
				{
					colorBlend = new ColorBlend();
					colorBlend.Colors = new Color[]
					{
						this.a.a().a(Office2007Colors.HeaderPressed1),
						this.a.a().a(Office2007Colors.HeaderPressed2),
						this.a.a().a(Office2007Colors.HeaderPressed3),
						this.a.a().a(Office2007Colors.HeaderPressed4)
					};
					colorBlend.Positions = new float[]
					{
						0f,
						0.45f,
						0.45f,
						1f
					};
				}
				else if (item.c)
				{
					colorBlend = new ColorBlend();
					colorBlend.Colors = new Color[]
					{
						this.a.a().a(Office2007Colors.HeaderHot1),
						this.a.a().a(Office2007Colors.HeaderHot2),
						this.a.a().a(Office2007Colors.HeaderHot3),
						this.a.a().a(Office2007Colors.HeaderHot4)
					};
					colorBlend.Positions = new float[]
					{
						0f,
						0.45f,
						0.45f,
						1f
					};
				}
				else
				{
					colorBlend = new ColorBlend();
					colorBlend.Colors = new Color[]
					{
						this.a.a().a(Office2007Colors.Header1),
						this.a.a().a(Office2007Colors.Header2),
						this.a.a().a(Office2007Colors.Header3),
						this.a.a().a(Office2007Colors.Header4)
					};
					colorBlend.Positions = new float[]
					{
						0f,
						0.45f,
						0.45f,
						1f
					};
				}
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect, 0, 1), color, color2, 90f);
				if (colorBlend != null)
				{
					linearGradientBrush.InterpolationColors = colorBlend;
				}
				return linearGradientBrush;
			}
			if (this.a.a())
			{
				Blend blend = null;
				bool flag = this.a.a().a() == global::a.a("ᒼᒲᒵᒿᒮᒻ");
				if (item.d)
				{
					color = this.a.a().a(GridColors.PressedElement);
					color2 = this.a.a().a(GridColors.PressedElementGradient);
					flag = false;
				}
				else if (item.c)
				{
					color = this.a.a().a(GridColors.HotElement);
					color2 = this.a.a().a(GridColors.HotElementGradient);
					flag = false;
				}
				if (this.a.b)
				{
					if (!item.d && !item.c)
					{
						color = this.a.a().a(GridColors.Header);
						color2 = this.a.a().a(GridColors.HeaderGradient);
					}
					if (flag)
					{
						blend = new Blend(4);
						blend.Positions = new float[]
						{
							0f,
							0.35f,
							0.5f,
							1f
						};
						blend.Factors = new float[]
						{
							0f,
							0.17f,
							0.19f,
							1f
						};
					}
				}
				else if (!item.d && !item.c)
				{
					color = style.BackColor;
					color2 = style.BackColorGradient;
					if (color2.IsEmpty)
					{
						color2 = JNSDI.a(color, Color.Black, 0.5f);
					}
				}
				rect.Y--;
				rect.Height++;
				LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect, color, color2, LinearGradientMode.Vertical);
				if (blend != null)
				{
					linearGradientBrush2.Blend = blend;
				}
				return linearGradientBrush2;
			}
			if (this.a.b)
			{
				if (item.d)
				{
					color = this.a.a().a(GridColors.PressedElement);
					color2 = this.a.a().a(GridColors.PressedElementGradient);
				}
				else
				{
					color = this.a.a().a(GridColors.Header);
					color2 = this.a.a().a(GridColors.HeaderGradient);
				}
				return new LinearGradientBrush(Rectangle.Inflate(rect, 0, 1), color, color2, 90f);
			}
			return base.GetBackBrush(rect, item, style, selected, focused);
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x00073882 File Offset: 0x00071A82
		internal override void PaintBackgroundImage(Graphics g, Rectangle rect, GridEXFormatStyle style)
		{
			if (!this.a.b)
			{
				if (this.a.a())
				{
					return;
				}
				base.PaintBackgroundImage(g, rect, style);
			}
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x000738A8 File Offset: 0x00071AA8
		internal override Rectangle GetForegroundRect(Rectangle rect, JNSN item, GridEXFormatStyle style)
		{
			Rectangle rectangle;
			if (this.a.a())
			{
				rectangle = Rectangle.Inflate(rect, -1, -1);
			}
			else
			{
				if (!this.a.b)
				{
					return base.GetForegroundRect(rect, item, style);
				}
				rectangle = new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 3, rect.Height - 3);
			}
			rectangle = item.c(rectangle, item.a(this.a.RightToLeft));
			return rectangle;
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x0007392C File Offset: 0x00071B2C
		internal override void PaintAddornments(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect)
		{
			if (this.a.a())
			{
				if (item.d || item.c)
				{
					Pen pen = new Pen(this.a.a().a(GridColors.HotElementBorder));
					if (item.f())
					{
						rect.Y--;
						rect.Height++;
					}
					JNSDI.a(g, pen, rect);
					pen.Dispose();
					return;
				}
				if (this.a.a() == null)
				{
					if ((item.b & BorderFlags.ConnectorLeft) == BorderFlags.ConnectorLeft)
					{
						g.DrawLine(Pens.White, rect.X, rect.Y + 4, rect.X, rect.Bottom - 4);
					}
					if ((item.b & BorderFlags.ConnectorTop) == BorderFlags.ConnectorTop)
					{
						g.DrawLine(Pens.White, rect.X, rect.Y, rect.Right - 1, rect.Y);
					}
				}
				Pen pen2 = new Pen(this.a.a().a(GridColors.HeaderBorder));
				if ((item.b & BorderFlags.ConnectorRight) == BorderFlags.ConnectorRight)
				{
					g.DrawLine(pen2, rect.Right - 1, rect.Y + 3, rect.Right - 1, rect.Bottom - 5);
				}
				if ((item.b & BorderFlags.ConnectorBottom) == BorderFlags.ConnectorBottom)
				{
					g.DrawLine(pen2, rect.X, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
				}
				if ((item.b & BorderFlags.Left) == BorderFlags.Left)
				{
					g.DrawLine(pen2, rect.X, rect.Y, rect.X, rect.Bottom - 1);
				}
				if ((item.b & BorderFlags.Top) == BorderFlags.Top)
				{
					g.DrawLine(pen2, rect.X, rect.Y, rect.Right - 1, rect.Y);
				}
				if ((item.b & BorderFlags.Right) == BorderFlags.Right)
				{
					g.DrawLine(pen2, rect.Right - 1, rect.Y, rect.Right - 1, rect.Bottom - 1);
				}
				if ((item.b & BorderFlags.Bottom) == BorderFlags.Bottom)
				{
					g.DrawLine(pen2, rect.X, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
				}
				if (item.f())
				{
					g.DrawLine(pen2, rect.X, rect.Y - 1, rect.Right - 1, rect.Y - 1);
				}
				pen2.Dispose();
				return;
			}
			else
			{
				if (!this.a.b)
				{
					if (this.a && style.Appearance == Appearance.Flat)
					{
						bool flag = false;
						Pen pen3;
						if (this.a is ControlStyle)
						{
							pen3 = ((ControlStyle)this.a).a();
						}
						else
						{
							pen3 = new Pen(JNSDI.a(style.i(), Color.Black, 0.5f));
							flag = true;
						}
						if (item.f())
						{
							g.DrawLine(pen3, rect.X, rect.Y - 1, rect.Right - 1, rect.Y - 1);
						}
						g.DrawLine(pen3, rect.X, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
						g.DrawLine(pen3, rect.Right - 1, rect.Y, rect.Right - 1, rect.Bottom - 1);
						if (flag)
						{
							pen3.Dispose();
							return;
						}
					}
					else
					{
						base.PaintAddornments(g, item, style, rect);
					}
					return;
				}
				if (item.d)
				{
					g.DrawLine(this.a(), rect.Left, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
					g.DrawLine(this.a(), rect.Right - 1, rect.Top, rect.Right - 1, rect.Bottom - 1);
					rect.Inflate(-2, -2);
					return;
				}
				if (item.c)
				{
					g.DrawLine(this.a(), rect.Left, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
					g.DrawLine(this.a(), rect.Right - 1, rect.Top, rect.Right - 1, rect.Bottom - 1);
					rect.Width--;
					rect.Height--;
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect, 1, 1), this.a.a().a(GridColors.HotElement), this.a.a().a(GridColors.HotElementGradient), 90f);
					Pen pen4 = new Pen(linearGradientBrush);
					JNSDI.a(g, pen4, rect);
					pen4.Dispose();
					linearGradientBrush.Dispose();
					rect.Inflate(-1, -1);
					linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect, 1, 1), JNSDI.a(this.a.a().a(GridColors.HotElement), this.a.a().a(GridColors.HotElementGradient), 0.5f), JNSDI.a(Color.White, this.a.a().a(GridColors.HotElementGradient), 0f), 90f);
					pen4 = new Pen(linearGradientBrush);
					JNSDI.a(g, pen4, rect);
					pen4.Dispose();
					linearGradientBrush.Dispose();
					return;
				}
				g.DrawLine(SystemPens.ControlLightLight, rect.Left, rect.Bottom - 1, rect.Left, rect.Top);
				g.DrawLine(SystemPens.ControlLightLight, rect.Left, rect.Top, rect.Right - 1, rect.Top);
				Pen pen5 = new Pen(this.a.a().a(GridColors.HeaderBorder));
				g.DrawLine(pen5, rect.Left, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
				g.DrawLine(pen5, rect.Right - 1, rect.Top, rect.Right - 1, rect.Bottom - 1);
				pen5.Dispose();
				rect.Inflate(-1, -1);
				pen5 = new Pen(JNSDI.a(SystemColors.ControlDark, this.a.a().a(GridColors.HeaderGradient), 0.35f));
				g.DrawLine(pen5, rect.Left, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
				g.DrawLine(pen5, rect.Right - 1, rect.Top, rect.Right - 1, rect.Bottom - 1);
				if (item.f())
				{
					g.DrawLine(pen5, rect.Left - 1, rect.Y - 1, rect.Right - 1, rect.Y - 1);
				}
				pen5.Dispose();
				rect.Width--;
				rect.Height--;
				pen5 = new Pen(JNSDI.a(SystemColors.ControlDark, this.a.a().a(GridColors.HeaderGradient), 0.1f));
				g.DrawLine(pen5, rect.Left, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
				g.DrawLine(pen5, rect.Right - 1, rect.Top, rect.Right - 1, rect.Bottom - 1);
				pen5.Dispose();
				rect.Width--;
				rect.Height--;
				return;
			}
		}

		// Token: 0x04000652 RID: 1618
		internal new bool a;

		// Token: 0x04000653 RID: 1619
		private new Pen a;
	}
}
