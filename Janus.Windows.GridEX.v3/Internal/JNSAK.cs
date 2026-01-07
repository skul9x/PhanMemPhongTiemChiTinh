using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000087 RID: 135
	internal class JNSAK : JNSAJ
	{
		// Token: 0x06001218 RID: 4632 RVA: 0x0007289C File Offset: 0x00070A9C
		internal JNSAK(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x000728A8 File Offset: 0x00070AA8
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (base.a(rect))
			{
				return;
			}
			int num = -1;
			int num2 = 0;
			foreach (object obj in item.a.Items)
			{
				JNSN jnsn = (JNSN)obj;
				if (jnsn.f && jnsn.a == LayoutItemType.GroupHeaderCell && jnsn.a == item.a)
				{
					if (jnsn.e)
					{
						if (num2 == 0)
						{
							num2 = jnsn.a.X;
						}
						else
						{
							num2 = Math.Min(jnsn.a.X, num2);
						}
					}
					if (jnsn.b().Length > 0 && (jnsn.a.X < num || num == -1))
					{
						num = jnsn.a.X;
					}
				}
			}
			if (num != -1)
			{
				int num3 = num - item.a.X;
				if (item.a != null && item.a.GridEXRow != null)
				{
					GridEX gridEX = item.a.GridEXRow.GridEX;
					if (gridEX != null && gridEX.FrozenColumns != 0)
					{
						if (num2 - item.a.X > gridEX.HorizontalScrollPosition)
						{
							num3 -= gridEX.HorizontalScrollPosition;
						}
						else
						{
							num3 = num2 - item.a.X;
						}
					}
				}
				if (this.a.RightToLeft)
				{
					rect.X = rect.Right - num3;
				}
				rect.Width = num3;
			}
			GridEXRow gridEXRow = item.a.GridEXRow;
			if (gridEXRow.GridEX != null && gridEXRow.GridEX.GroupRowVisualStyle == GroupRowVisualStyle.Outlook2003)
			{
				int num4 = (int)((float)(rect.Height - 1) * 0.33f);
				rect.Y += num4;
				rect.Height -= num4;
			}
			if (!item.a(this.a.RightToLeft))
			{
				rect.X += item.b;
			}
			rect.Width -= item.b;
			GridEXColumn column = gridEXRow.Group.Column;
			JNSCC jnscc = item.a(style, this.a.b());
			if (item.a(this.a.RightToLeft))
			{
				jnscc.a(RightToLeft.Yes);
			}
			jnscc.b(false);
			jnscc.a(StringTrimming.EllipsisCharacter);
			Font font = this.GetFont(style);
			Brush foreBrush = this.GetForeBrush(style, selected, focused);
			if (gridEXRow.Group.GroupPrefix.Length > 0)
			{
				int num5 = JNSDI.a(jnscc.a(g, gridEXRow.Group.GroupPrefix, font, 0).Width);
				if (foreBrush != null)
				{
					jnscc.a(g, gridEXRow.Group.GroupPrefix, rect, font, foreBrush);
				}
				if (!item.a(this.a.RightToLeft))
				{
					rect.X += num5;
				}
				rect.Width -= num5;
			}
			if (rect.Width < 0)
			{
				return;
			}
			Image image;
			if (gridEXRow.GroupImage != null)
			{
				image = gridEXRow.GroupImage;
			}
			else if (gridEXRow.GroupImageKey.Length > 0)
			{
				image = base.a(gridEXRow.GroupImageKey);
			}
			else
			{
				image = base.a(gridEXRow.GroupImageIndex);
			}
			if (image != null)
			{
				if (!item.a(this.a.RightToLeft))
				{
					g.DrawImage(image, rect.X, rect.Y + (rect.Height - image.Height) / 2, image.Width, image.Height);
					rect.X += image.Width + 2;
				}
				else
				{
					g.DrawImage(image, rect.Right - image.Width, rect.Y + (rect.Height - image.Height) / 2, image.Width, image.Height);
				}
				rect.Width -= image.Width + 2;
				if (rect.Width < 0)
				{
					return;
				}
			}
			string text = gridEXRow.GroupCaption;
			if (!JNSDI.b(text))
			{
				text = JNSDI.a(text);
			}
			if (gridEXRow.Table.UseGroupCondition && gridEXRow.Table.ShowGroupConditionCount && gridEXRow.a > 0)
			{
				if (gridEXRow.Table.GroupConditionCountTitle.Length == 0)
				{
					object obj2 = text;
					text = string.Concat(new object[]
					{
						obj2,
						global::a.a("ᒉᒑ"),
						gridEXRow.a,
						global::a.a("ᒒ")
					});
				}
				else
				{
					object obj3 = text;
					text = string.Concat(new object[]
					{
						obj3,
						global::a.a("ᒉᒑ"),
						gridEXRow.a,
						global::a.a("ᒉ"),
						gridEXRow.Table.GroupConditionCountTitle,
						global::a.a("ᒒ")
					});
				}
			}
			if (text.Length > 0 && foreBrush != null)
			{
				jnscc.a(g, text, rect, this.GetFont(style), foreBrush);
			}
			if (foreBrush != null)
			{
				foreBrush.Dispose();
			}
			jnscc.c();
		}
	}
}
