using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000029 RID: 41
	internal class JNSAO : JNSAC
	{
		// Token: 0x0600094B RID: 2379 RVA: 0x0004C6F5 File Offset: 0x0004A8F5
		internal JNSAO(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
			this.a = false;
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0004C708 File Offset: 0x0004A908
		internal override void PaintAddornments(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect)
		{
			if (this.a.a())
			{
				if (this.a.a() != null)
				{
					if (item.a != LayoutItemType.CellUpButton && item.a != LayoutItemType.CellDownButton)
					{
						this.a.a().DrawBorder(g, rect, item.c, item.d, item.g, item.h);
						return;
					}
					if (item.c || item.d)
					{
						this.a.a().DrawBorder(g, rect, item.c, item.d, item.g, item.h);
						return;
					}
				}
				else
				{
					if (item.c || item.d)
					{
						Pen pen = new Pen(this.a.a().a(GridColors.HotElementBorder));
						JNSDI.a(g, pen, rect);
						pen.Dispose();
						return;
					}
					Pen pen2 = new Pen(this.a.a().a(GridColors.ControlBorder));
					JNSDI.a(g, pen2, rect);
					pen2.Dispose();
					return;
				}
			}
			else if (!this.a.b && this.a != null)
			{
				if (this.a && this.a.ButtonAppearance == ButtonAppearance.FlatBorderless && !item.c && !item.d)
				{
					JNSDI.a(g, this.a, rect, BorderStyle.Flat);
					return;
				}
				this.a.c(g, rect, item.c, item.d);
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0004C87C File Offset: 0x0004AA7C
		internal override void PaintBackground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (rect.Width > 0 && rect.Height > 0)
			{
				if (this.a.a() != null)
				{
					rect.Inflate(-1, -1);
					this.a.a().DrawEditButtonBackground(g, rect, item.c, item.d, item.g);
					return;
				}
				if (this.a.a())
				{
					Color color;
					Color color2;
					if (item.g)
					{
						color = this.a.a().a(GridColors.DisabledColor);
						color2 = color;
					}
					else if (item.d)
					{
						color = this.a.a().a(GridColors.PressedElement);
						color2 = this.a.a().a(GridColors.PressedElementGradient);
					}
					else if (item.c)
					{
						color = this.a.a().a(GridColors.HotElement);
						color2 = this.a.a().a(GridColors.HotElementGradient);
					}
					else
					{
						color = this.a.a().a(GridColors.Button);
						color2 = this.a.a().a(GridColors.ButtonGradient);
					}
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect, 1, 1), color, color2, 90f);
					if (this.a.b)
					{
						Blend blend = new Blend(4);
						blend.Positions = new float[]
						{
							0f,
							0.53f,
							0.53f,
							1f
						};
						if (!this.a.a().a())
						{
							blend.Factors = new float[]
							{
								0f,
								0.17f,
								0.19f,
								1f
							};
						}
						else
						{
							blend.Factors = new float[]
							{
								0f,
								0.6f,
								0.6f,
								1f
							};
						}
						linearGradientBrush.Blend = blend;
					}
					else
					{
						linearGradientBrush.Blend = new Blend(4)
						{
							Positions = new float[]
							{
								0f,
								0.53f,
								0.53f,
								1f
							},
							Factors = new float[]
							{
								0f,
								0.3f,
								0.35f,
								1f
							}
						};
					}
					g.FillRectangle(linearGradientBrush, rect);
					linearGradientBrush.Dispose();
					return;
				}
				if (this.a.b)
				{
					LayoutItemType layoutItemType = item.a;
					if (layoutItemType != LayoutItemType.Cell && layoutItemType != LayoutItemType.CardCell)
					{
						switch (layoutItemType)
						{
						case LayoutItemType.CellColumnButton:
							break;
						case LayoutItemType.CellDropDownButton:
							JNSEF.b(g, rect, item.c, item.d, !item.g);
							return;
						case LayoutItemType.CellUpButton:
							JNSEF.l(g, rect, item.c, item.d, true);
							return;
						case LayoutItemType.CellDownButton:
							JNSEF.l(g, rect, item.c, item.d, true);
							return;
						case LayoutItemType.CellUpDownBackground:
							return;
						case LayoutItemType.FilterClearButton:
						case LayoutItemType.FilterRowDropDown:
							JNSEF.a(g, rect, item.c, item.d, item.g);
							return;
						default:
							return;
						}
					}
					if (item.a() == ButtonStyle.DownArrow)
					{
						JNSEF.b(g, rect, item.c, item.d, !item.g);
						return;
					}
					JNSEF.a(g, rect, item.c, item.d, item.g);
					return;
				}
				else if (this.a != null)
				{
					this.a.b(g, rect, item.c, item.d);
				}
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0004CB8C File Offset: 0x0004AD8C
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (this.a != null)
			{
				ImageList imageList = this.a.GetImageList();
				int num = 1;
				Image image = null;
				int num2 = -1;
				if (item.a != null)
				{
					if (item.a() == ButtonStyle.ButtonCell)
					{
						image = item.b(this.a.GetImageList());
						num2 = item.a();
						string text = item.a();
						if (text.Length > 0 && this.a.GetImageList() != null)
						{
							num2 = this.a.GetImageList().Images.IndexOfKey(text);
						}
					}
					if (image == null)
					{
						image = item.a.ButtonImage;
					}
				}
				else if (item.a is JNSEH)
				{
					JNSEH jnseh = (JNSEH)item.a;
					image = jnseh.a;
					num2 = jnseh.a();
					imageList = jnseh.a;
				}
				else
				{
					image = item.a;
				}
				int a_ = 0;
				ButtonStyle buttonStyle;
				switch (item.a)
				{
				case LayoutItemType.CellDropDownButton:
					a_ = rect.Width - 2;
					buttonStyle = ButtonStyle.DownArrow;
					break;
				case LayoutItemType.CellUpButton:
					buttonStyle = ButtonStyle.DownArrow;
					num = -1;
					a_ = rect.Width - 2;
					break;
				case LayoutItemType.CellDownButton:
					a_ = rect.Width - 2;
					buttonStyle = ButtonStyle.DownArrow;
					break;
				case LayoutItemType.CellUpDownBackground:
					return;
				case LayoutItemType.FilterClearButton:
					buttonStyle = ButtonStyle.Image;
					image = JNSDI.a(JNSCD.C(), Color.Magenta);
					break;
				case LayoutItemType.FilterRowDropDown:
					if (item.a.FilterRowComparison == ConditionOperator.IsEmpty || item.a.FilterRowComparison == ConditionOperator.NotIsEmpty)
					{
						buttonStyle = ButtonStyle.TextButton;
					}
					else
					{
						buttonStyle = ButtonStyle.Image;
						image = JNSN.a(item.a.FilterRowComparison);
					}
					break;
				default:
					a_ = rect.Width - 2;
					buttonStyle = item.a();
					break;
				}
				switch (buttonStyle)
				{
				case ButtonStyle.Ellipsis:
					if (this.a.a())
					{
						Brush brush;
						if (this.a.a() != null)
						{
							if (item.g)
							{
								brush = new SolidBrush(this.a.a().DisabledGlyphColor);
							}
							else
							{
								brush = new SolidBrush(this.a.a().GlyphColor);
							}
						}
						else if (item.g)
						{
							brush = new SolidBrush(SystemColors.GrayText);
						}
						else
						{
							brush = new SolidBrush(this.a.a().a(GridColors.ButtonText));
						}
						rect.Offset(1, 0);
						ControlStyle.a(g, rect, brush);
						brush.Dispose();
						return;
					}
					if (this.a.b)
					{
						rect.Inflate(-1, -1);
					}
					this.a.e(g, rect, item.d, !item.g);
					return;
				case ButtonStyle.DownArrow:
					if (this.a.a() != null)
					{
						this.a.a().DrawButtonArrow(g, rect, num, item.c, item.d, item.g);
						return;
					}
					if (this.a.a())
					{
						Pen pen;
						if (!item.g)
						{
							pen = new Pen(this.a.a().a(GridColors.ButtonText));
						}
						else
						{
							pen = new Pen(this.a.a().a(GridColors.ControlDark));
						}
						ControlStyle.a(g, a_, rect, num, pen);
						pen.Dispose();
						return;
					}
					if (!this.a.b)
					{
						Pen a_2;
						if (item.g)
						{
							a_2 = this.a.e();
						}
						else
						{
							a_2 = this.a.b();
						}
						if (item.a == LayoutItemType.CellDownButton || item.a == LayoutItemType.CellUpButton)
						{
							a_ = rect.Height + 2;
						}
						ControlStyle.a(g, a_, rect, num, a_2);
					}
					break;
				case ButtonStyle.Image:
					if (image != null)
					{
						Rectangle.Inflate(rect, -1, -1);
						g.DrawImageUnscaled(image, rect.X + (rect.Width - image.Width) / 2, rect.Y + (rect.Height - image.Height) / 2);
						return;
					}
					if (num2 >= 0 && imageList != null)
					{
						Rectangle rectangle = Rectangle.Inflate(rect, -1, -1);
						imageList.Draw(g, rectangle.X, rectangle.Y, num2);
						return;
					}
					break;
				case ButtonStyle.TextButton:
					if (item.b().Length > 0)
					{
						JNSCC jnscc = new JNSCC(this.a.b());
						jnscc.a(StringAlignment.Center);
						jnscc.b(StringAlignment.Center);
						jnscc.a(true);
						if (item.a(this.a.RightToLeft))
						{
							jnscc.a(RightToLeft.Yes);
						}
						Color a_3 = this.a.ControlTextColor;
						if (item.g)
						{
							if (this.a.a() != null)
							{
								a_3 = this.a.a().DisabledGlyphColor;
							}
							else
							{
								a_3 = SystemColors.GrayText;
							}
						}
						else if (this.a.a() != null)
						{
							a_3 = this.a.a().GlyphColor;
						}
						jnscc.a(g, item.b(), rect, this.a.DefaultFont, a_3);
						return;
					}
					break;
				case ButtonStyle.ButtonCell:
				{
					Font font = this.GetFont(style);
					JNSCC jnscc = this.GetTextRenderer(item.a, style);
					JNSDI.a(g, this.a.b(), item.b(), image, rect, style.ImageHorizontalAlignment, style.ImageVerticalAlignment, jnscc, font, item.a(this.a.RightToLeft), num2, imageList, this.a.IsPrinting());
					return;
				}
				default:
					return;
				}
			}
		}

		// Token: 0x04000362 RID: 866
		internal new bool a;

		// Token: 0x04000363 RID: 867
		internal new ControlStyle a;
	}
}
