using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000DA RID: 218
	internal class JNSCH : JNSD
	{
		// Token: 0x06000F2C RID: 3884 RVA: 0x0006699C File Offset: 0x00064B9C
		public JNSCH(GalleryItem item, JNSAG owner, JNSD layoutItemOwner, bool displayDescription) : base(item, owner, layoutItemOwner)
		{
			this.a = item;
			if (item != null)
			{
				this.a = (item.j() as Gallery);
			}
			this.b = (displayDescription && item.b() != CommandStyle.Image);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x000669DC File Offset: 0x00064BDC
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.a = new Rectangle(left, top, width, itemHeight);
			if (this.a.b() != CommandStyle.Text)
			{
				this.a = JNSDL.a(this.a.Icon, this.a.Image, this.a.ImageList, this.a.ImageIndex, this.a.ImageKey);
			}
			else
			{
				this.a = false;
			}
			this.b = (this.a.b() != CommandStyle.Image && this.a.Text.Length > 0);
			if (this.a != null)
			{
				this.a = (this.b && this.a.Description.Length > 0);
				if (this.a)
				{
					this.a = (!this.a || (this.a.ItemsTextImageRelation != TextImageRelation.TextAboveImage && this.a.ItemsTextImageRelation != TextImageRelation.ImageAboveText));
				}
				Size empty = Size.Empty;
				if (this.a)
				{
					if (!this.a.ImageSize.IsEmpty)
					{
						this.a = this.a.ImageSize;
					}
					else if (this.a.Icon != null)
					{
						this.a = this.a.Icon.Size;
					}
					else if (this.a.Image != null)
					{
						this.a = this.a.Image.Size;
					}
					else if (this.a.ImageList != null)
					{
						this.a = this.a.ImageList.ImageSize;
					}
					empty = new Size(this.a.Width + 4, this.a.Height + 4);
				}
				if (this.b)
				{
					Font font = base.a().Font;
					int num = (int)textRenderer.a(g, this.a.Text, this.a.ForegroundStyle, font, width, 0).Width + 1;
					if (this.a)
					{
						int num2 = JNSDL.a(g, textRenderer, this.a.Description, this.a.DescriptionForegroundStyle, font, width - 4 - empty.Width, 0);
						if (num2 > num)
						{
							num = num2;
						}
					}
					Rectangle rectangle = this.a;
					rectangle.Inflate(-3, -3);
					this.b = rectangle;
					if (this.a)
					{
						int x = this.a(g, empty, ref this.b, num);
						int num3 = this.a(g, empty, ref this.b, font);
						this.c = new Rectangle(x, num3 + 2, this.a.Width, this.a.Height);
					}
					else
					{
						this.c = Rectangle.Empty;
					}
					if (this.a)
					{
						this.a = this.b;
						this.a.Inflate(-2, 0);
						this.b.Height = font.Height + 1;
						this.a.Y = this.a.Y + (font.Height + 3);
						this.a.Height = this.a.Height - (font.Height + 3);
						return;
					}
				}
				else
				{
					this.b = Rectangle.Empty;
					if (this.a)
					{
						this.c = new Rectangle(this.a.X + (this.a.Width - this.a.Width) / 2, this.a.Y + (this.a.Height - this.a.Height) / 2, this.a.Width, this.a.Height);
						return;
					}
					this.c = Rectangle.Empty;
				}
			}
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00066DA0 File Offset: 0x00064FA0
		public new int a(Graphics A_1, Size A_2, ref Rectangle A_3, int A_4)
		{
			bool flag = base.a().RightToLeft == RightToLeft.Yes;
			TextImageRelation textImageRelation = this.a.ItemsTextImageRelation;
			ContentAlignment itemsTextAlignment = this.a.ItemsTextAlignment;
			if (itemsTextAlignment <= ContentAlignment.MiddleLeft)
			{
				if (itemsTextAlignment != ContentAlignment.TopLeft)
				{
					if (itemsTextAlignment == ContentAlignment.TopRight)
					{
						goto IL_65;
					}
					if (itemsTextAlignment != ContentAlignment.MiddleLeft)
					{
						goto IL_70;
					}
				}
			}
			else
			{
				if (itemsTextAlignment == ContentAlignment.MiddleRight)
				{
					goto IL_65;
				}
				if (itemsTextAlignment != ContentAlignment.BottomLeft)
				{
					if (itemsTextAlignment != ContentAlignment.BottomRight)
					{
						goto IL_70;
					}
					goto IL_65;
				}
			}
			StringAlignment stringAlignment;
			if (flag)
			{
				stringAlignment = StringAlignment.Far;
				goto IL_72;
			}
			stringAlignment = StringAlignment.Near;
			goto IL_72;
			IL_65:
			if (flag)
			{
				stringAlignment = StringAlignment.Near;
				goto IL_72;
			}
			stringAlignment = StringAlignment.Far;
			goto IL_72;
			IL_70:
			stringAlignment = StringAlignment.Center;
			IL_72:
			if (flag)
			{
				TextImageRelation textImageRelation2 = textImageRelation;
				if (textImageRelation2 != TextImageRelation.ImageBeforeText)
				{
					if (textImageRelation2 == TextImageRelation.TextBeforeImage)
					{
						textImageRelation = TextImageRelation.ImageBeforeText;
					}
				}
				else
				{
					textImageRelation = TextImageRelation.TextBeforeImage;
				}
			}
			if (textImageRelation == TextImageRelation.TextBeforeImage)
			{
				if (stringAlignment == StringAlignment.Center)
				{
					A_3.X += (A_3.Width - A_4 - A_2.Width) / 2;
					A_3.Width = A_4;
					return A_3.Right;
				}
				if (stringAlignment == StringAlignment.Far)
				{
					A_3.X = A_3.Right - A_4 - A_2.Width;
					A_3.Width = A_4;
					return A_3.Right;
				}
				A_3.Width = A_4;
				return A_3.Right - 2;
			}
			else if (textImageRelation == TextImageRelation.ImageBeforeText)
			{
				if (stringAlignment == StringAlignment.Center)
				{
					A_3.X += (A_3.Width - A_2.Width - A_4) / 2 + A_2.Width + 2;
					A_3.Width = A_4;
					return A_3.X - A_2.Width - 2;
				}
				if (stringAlignment == StringAlignment.Far)
				{
					A_3.X = A_3.Right - A_4;
					A_3.Width = A_4;
					return A_3.X - A_2.Width - 2;
				}
				int x = A_3.X;
				A_3.X += A_2.Width + 2;
				A_3.Width = A_4;
				return x + 2;
			}
			else
			{
				ContentAlignment itemsImageAlignment = this.a.ItemsImageAlignment;
				if (itemsImageAlignment <= ContentAlignment.MiddleLeft)
				{
					if (itemsImageAlignment != ContentAlignment.TopLeft)
					{
						if (itemsImageAlignment == ContentAlignment.TopRight)
						{
							goto IL_1E9;
						}
						if (itemsImageAlignment != ContentAlignment.MiddleLeft)
						{
							goto IL_1F6;
						}
					}
				}
				else
				{
					if (itemsImageAlignment == ContentAlignment.MiddleRight)
					{
						goto IL_1E9;
					}
					if (itemsImageAlignment != ContentAlignment.BottomLeft)
					{
						if (itemsImageAlignment != ContentAlignment.BottomRight)
						{
							goto IL_1F6;
						}
						goto IL_1E9;
					}
				}
				StringAlignment stringAlignment2;
				if (flag)
				{
					stringAlignment2 = StringAlignment.Far;
					goto IL_1F9;
				}
				stringAlignment2 = StringAlignment.Near;
				goto IL_1F9;
				IL_1E9:
				if (flag)
				{
					stringAlignment2 = StringAlignment.Near;
					goto IL_1F9;
				}
				stringAlignment2 = StringAlignment.Far;
				goto IL_1F9;
				IL_1F6:
				stringAlignment2 = StringAlignment.Center;
				IL_1F9:
				switch (stringAlignment2)
				{
				case StringAlignment.Near:
					return A_3.Left + 2;
				case StringAlignment.Center:
					return A_3.Left + (A_3.Width - A_2.Width) / 2;
				case StringAlignment.Far:
					return A_3.Right - A_2.Width - 2;
				default:
					return 0;
				}
			}
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x00066FFC File Offset: 0x000651FC
		public new int a(Graphics A_1, Size A_2, ref Rectangle A_3, Font A_4)
		{
			int num = A_3.Top;
			switch (this.a.ItemsTextImageRelation)
			{
			case TextImageRelation.ImageAboveText:
			{
				int num2 = A_4.Height + 1;
				num += (A_3.Height - num2 - A_2.Height) / 2;
				if (num < A_3.Top)
				{
					num = A_3.Top;
				}
				A_3.Y = num + A_2.Height + 1;
				A_3.Height = num2;
				return num;
			}
			case TextImageRelation.TextAboveImage:
			{
				int num2 = A_4.Height + 1;
				int num3 = (A_3.Height - num2 - A_2.Height - 2) / 2;
				if (num3 > 0)
				{
					A_3.Y += num3;
				}
				A_3.Height = num2;
				return A_3.Y + num2 + 2;
			}
			default:
			{
				ContentAlignment itemsImageAlignment = this.a.ItemsImageAlignment;
				if (itemsImageAlignment <= ContentAlignment.BottomLeft)
				{
					switch (itemsImageAlignment)
					{
					case ContentAlignment.TopLeft:
					case ContentAlignment.TopCenter:
					case ContentAlignment.TopRight:
						return A_3.Top;
					case (ContentAlignment)3:
						goto IL_118;
					default:
						if (itemsImageAlignment != ContentAlignment.BottomLeft)
						{
							goto IL_118;
						}
						break;
					}
				}
				else if (itemsImageAlignment != ContentAlignment.BottomCenter && itemsImageAlignment != ContentAlignment.BottomRight)
				{
					goto IL_118;
				}
				return A_3.Bottom - A_2.Height;
				IL_118:
				return A_3.Top + (A_3.Height - A_2.Height) / 2;
			}
			}
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00067138 File Offset: 0x00065338
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			bool flag = this.Hot || this.Active;
			bool flag2 = this.Selected || this.a.Checked;
			if (this.a.IsEnabled && (flag || flag2))
			{
				this.DrawButtonBackground(g, colorScheme, CommandSizeStyle.Small, flag, flag2, this.Pushed);
			}
			Color color = this.a.BackColor;
			if (color.IsEmpty)
			{
				color = this.a.ItemsBackColor;
			}
			if (!color.IsEmpty)
			{
				using (Brush brush = new SolidBrush(color))
				{
					Rectangle rect = Rectangle.Inflate(this.a, -4, -4);
					g.FillRectangle(brush, rect);
				}
			}
			textRenderer.a(false);
			textRenderer.a(g, this.a.Text, this.b, this.a.ForegroundStyle, font, foreColor, colorScheme.ei, this.a.IsEnabled);
			if (this.a)
			{
				textRenderer.a(true);
				textRenderer.b(StringAlignment.Near);
				textRenderer.a(g, this.a.Description, this.a, this.a.DescriptionForegroundStyle, font, foreColor, colorScheme.ei, this.a.IsEnabled);
				textRenderer.a(false);
			}
			if (this.a)
			{
				JNSDL.a(g, this.a.Icon, this.a.Image, this.a.ImageIndex, this.a.ImageKey, this.a.ImageList, this.c, this.a.IsEnabled, false);
			}
		}

		// Token: 0x0400080D RID: 2061
		private new GalleryItem a;

		// Token: 0x0400080E RID: 2062
		private new Gallery a;

		// Token: 0x0400080F RID: 2063
		private new Rectangle a;

		// Token: 0x04000810 RID: 2064
		private new bool a;

		// Token: 0x04000811 RID: 2065
		public new int a;

		// Token: 0x04000812 RID: 2066
		public new int b;

		// Token: 0x04000813 RID: 2067
		public new bool b;

		// Token: 0x04000814 RID: 2068
		public new Size a;
	}
}
