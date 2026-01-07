using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using Janus.Data;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000097 RID: 151
	internal class JNSAD : JNSAC
	{
		// Token: 0x06001251 RID: 4689 RVA: 0x00075E4C File Offset: 0x0007404C
		internal JNSAD(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x00075E58 File Offset: 0x00074058
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (item.a() is IList && item.a != null)
			{
				JNSCC textRenderer = this.GetTextRenderer(item, style);
				Brush foreBrush = this.GetForeBrush(style, selected, focused);
				Font font = this.GetFont(style);
				ILookUpTable a_ = null;
				if (item.a.ValueList != null && item.a.ValueList.ReplaceValues)
				{
					a_ = item.a.ValueList;
				}
				else if (item.a.DropDown != null && item.a.DropDown.ReplaceValues)
				{
					a_ = item.a.DropDown;
				}
				JNSAD.a(g, rect, item.a(), a_, this.a.GetImageList(), font, foreBrush, textRenderer, item.a(this.a.RightToLeft));
				if (foreBrush != null)
				{
					foreBrush.Dispose();
					return;
				}
			}
			else
			{
				base.PaintForeground(g, item, style, rect, selected, focused);
			}
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x00075F40 File Offset: 0x00074140
		internal new static void a(Graphics A_0, Rectangle A_1, object A_2, ILookUpTable A_3, ImageList A_4, Font A_5, Brush A_6, JNSCC A_7, bool A_8)
		{
			if (A_2 is IList)
			{
				A_7.a(StringAlignment.Near);
				A_7.b(false);
				if (A_8)
				{
					A_7.a(RightToLeft.Yes);
				}
				IList list = (IList)A_2;
				int num;
				int num2;
				if (A_8)
				{
					num = A_1.Right;
					num2 = A_1.Left;
				}
				else
				{
					num = A_1.X;
					num2 = A_1.Right;
				}
				for (int i = 0; i < list.Count; i++)
				{
					object obj = list[i];
					IJanusValueItem janusValueItem = null;
					if (A_3 != null)
					{
						janusValueItem = A_3.GetItemFromValue(obj);
					}
					string text = global::a.a("");
					string text2 = global::a.a("");
					int num3 = -1;
					Image image;
					if (janusValueItem == null)
					{
						image = null;
						text = string.Concat(obj);
					}
					else
					{
						image = janusValueItem.Image;
						text = janusValueItem.Text;
						num3 = janusValueItem.ImageIndex;
					}
					if (image != null)
					{
						if (A_8)
						{
							num -= 2 + image.Width;
							if (num < num2)
							{
								return;
							}
						}
						else
						{
							num += 2;
							if (num > num2)
							{
								return;
							}
						}
						int y = A_1.Y + (A_1.Height - image.Height) / 2;
						A_0.DrawImage(image, num, y);
						if (!A_8)
						{
							num += image.Width + 2;
						}
						else
						{
							num -= 2;
						}
					}
					else if (A_4 != null)
					{
						if (text2.Length > 0)
						{
							num3 = A_4.Images.IndexOfKey(text2);
						}
						if (num3 >= 0 && num3 < A_4.Images.Count)
						{
							if (A_8)
							{
								num -= A_4.ImageSize.Width + 2;
								if (num < num2)
								{
									return;
								}
							}
							else
							{
								num += 2;
								if (num > num2)
								{
									return;
								}
							}
							int y2 = A_1.Y + (A_1.Height - A_4.ImageSize.Height) / 2;
							A_4.Draw(A_0, new Point(num, y2), num3);
							if (A_8)
							{
								num -= 2;
							}
							else
							{
								num += A_4.ImageSize.Width + 2;
							}
						}
					}
					if (i < list.Count - 1)
					{
						text += global::a.a("ᒕᒉ");
					}
					if (text.Length > 0)
					{
						Rectangle a_;
						if (A_8)
						{
							if (num <= num2)
							{
								return;
							}
							a_ = Rectangle.FromLTRB(num2, A_1.Y, num, A_1.Bottom);
						}
						else
						{
							if (num >= A_1.Right)
							{
								return;
							}
							a_ = Rectangle.FromLTRB(num, A_1.Y, num2, A_1.Bottom);
						}
						A_7.a(A_0, text, a_, A_5, A_6);
						RectangleF layoutRect = new RectangleF((float)a_.X, (float)a_.Y, (float)a_.Width, (float)a_.Height);
						if (A_7.a)
						{
							float width = A_7.a(A_0, text, A_5, 0).Width;
							if (A_8)
							{
								num -= (int)width;
							}
							else
							{
								num += (int)width;
							}
						}
						else
						{
							StringFormat stringFormat = new StringFormat(A_7.a());
							stringFormat.SetMeasurableCharacterRanges(new CharacterRange[]
							{
								new CharacterRange(0, text.Length)
							});
							Region[] array = A_0.MeasureCharacterRanges(text, A_5, layoutRect, stringFormat);
							if (array != null && array.Length > 0)
							{
								if (array[0].IsEmpty(A_0))
								{
									break;
								}
								if (A_8)
								{
									num = (int)array[0].GetBounds(A_0).Left - 4;
								}
								else
								{
									num = (int)array[0].GetBounds(A_0).Right + 4;
								}
							}
							else
							{
								float width = A_7.a(A_0, text, A_5, 0).Width;
								if (A_8)
								{
									num -= (int)width;
								}
								else
								{
									num += (int)width;
								}
							}
							stringFormat.Dispose();
						}
					}
				}
			}
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x000762E8 File Offset: 0x000744E8
		internal new static int a(Graphics A_0, object A_1, ILookUpTable A_2, ImageList A_3, Font A_4, JNSCC A_5)
		{
			if (A_1 is IList)
			{
				A_5.a(StringAlignment.Near);
				A_5.b(false);
				IList list = (IList)A_1;
				int num = 0;
				for (int i = 0; i < list.Count; i++)
				{
					object obj = list[i];
					IJanusValueItem janusValueItem = null;
					if (A_2 != null)
					{
						janusValueItem = A_2.GetItemFromValue(obj);
					}
					string text = global::a.a("");
					string text2 = global::a.a("");
					int num2 = -1;
					Image image;
					if (janusValueItem == null)
					{
						image = null;
						text = string.Concat(obj);
					}
					else
					{
						image = janusValueItem.Image;
						text = janusValueItem.Text;
						num2 = janusValueItem.ImageIndex;
					}
					if (image != null)
					{
						num += 4 + image.Width;
					}
					else if (A_3 != null)
					{
						if (text2.Length > 0)
						{
							num2 = A_3.Images.IndexOfKey(text2);
						}
						if (num2 >= 0 && num2 < A_3.Images.Count)
						{
							num += A_3.ImageSize.Width + 4;
						}
					}
					if (i < list.Count - 1)
					{
						text += global::a.a("ᒕᒉ");
					}
					if (text.Length > 0)
					{
						if (A_5.a)
						{
							num += (int)A_5.a(A_0, text, A_4, 0).Width;
						}
						else
						{
							RectangleF layoutRect = new RectangleF(0f, 0f, 32000f, (float)(A_4.Height * 2));
							StringFormat stringFormat = new StringFormat(A_5.a());
							stringFormat.SetMeasurableCharacterRanges(new CharacterRange[]
							{
								new CharacterRange(0, text.Length)
							});
							Region[] array = A_0.MeasureCharacterRanges(text, A_4, layoutRect, stringFormat);
							if (array != null && array.Length > 0)
							{
								if (array[0].IsEmpty(A_0))
								{
									break;
								}
								num += (int)Math.Abs(array[0].GetBounds(A_0).Width) + 4;
							}
							else
							{
								num += (int)A_5.a(A_0, text, A_4, 0).Width;
							}
							stringFormat.Dispose();
						}
					}
				}
				return num;
			}
			return -1;
		}
	}
}
