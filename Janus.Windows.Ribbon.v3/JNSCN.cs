using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000061 RID: 97
	internal class JNSCN : JNSAH
	{
		// Token: 0x060009DE RID: 2526 RVA: 0x00042808 File Offset: 0x00040A08
		public JNSCN(ButtonCommand command, JNSAG owner) : base(command, owner)
		{
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x00042812 File Offset: 0x00040A12
		public override CommandType CommandType
		{
			get
			{
				return CommandType.LargeButton;
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00042818 File Offset: 0x00040A18
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			if (base.a() != null)
			{
				int num = 18;
				if (this.HasChildren)
				{
					num = 18;
				}
				this.a = JNSDL.a(base.a(), CommandSizeStyle.Large, base.a().GetImageList(base.a()), base.a().GetLargeImageList(base.a()));
				int num2 = base.a().LargeImageSize.Width + 12;
				int num3 = (int)textRenderer.a(g, base.a().Text, base.a().ForegroundStyle, font, 0, 0).Width + 3;
				int num4 = num2;
				int num5 = font.Height + 3;
				if (base.a().Description.Length > 0)
				{
					int num6 = JNSDL.a(g, textRenderer, base.a().Description, base.a().DescriptionForegroundStyle, font, num3, 0);
					num5 += (font.Height + 3) * 2;
					if (num5 > num4)
					{
						num4 = num5;
					}
					if (num6 > num3)
					{
						num3 = num6;
					}
				}
				this.a = num2 + num3 + num;
				this.a = num4;
			}
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0004292C File Offset: 0x00040B2C
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			Size largeImageSize = base.a().LargeImageSize;
			int num = largeImageSize.Width + 12;
			this.c = new Rectangle(left + 4, top + (itemHeight - largeImageSize.Height) / 2, largeImageSize.Width, largeImageSize.Height);
			this.a = new Rectangle(left, top, width, itemHeight);
			int num2 = 18;
			if (this.HasChildren)
			{
				num2 = 18;
			}
			if (base.a().Description.Length > 0)
			{
				this.b = new Rectangle(left + num, top, width - num - num2, itemHeight / 3);
				this.a = new Rectangle(left + num, this.b.Bottom, width - num - num2, itemHeight - this.b.Height);
			}
			else
			{
				this.b = new Rectangle(left + num, top, width - num - num2, itemHeight);
			}
			if (base.a() != null && base.a().DropDownStyle == DropDownButtonStyle.SplitButton)
			{
				this.a = new Rectangle(this.a.Right - num2 - 1, top, num2 + 1, itemHeight);
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00042A48 File Offset: 0x00040C48
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			if (this.Hot || this.Selected)
			{
				if (base.a().IsEnabled)
				{
					this.DrawButtonBackground(g, colorScheme, CommandSizeStyle.Small, true, false, false);
				}
				else
				{
					JNSBL.f(g, this.a, colorScheme, true);
				}
			}
			if (this.HasChildren)
			{
				Pen pen = new Pen(foreColor);
				Rectangle a_ = new Rectangle(this.a.Right - 19, this.a.Y, 18, this.a.Height);
				JNSDL.b(g, 17, a_, 1, pen);
				pen.Dispose();
			}
			textRenderer.a(true);
			textRenderer.b(StringAlignment.Center);
			textRenderer.a(StringAlignment.Near);
			textRenderer.a(g, base.a().Text, this.b, base.a().ForegroundStyle, font, foreColor, colorScheme.ei, base.a().IsEnabled);
			if (base.a().Description.Length > 0)
			{
				textRenderer.b(StringAlignment.Near);
				textRenderer.a(StringTrimming.EllipsisCharacter);
				textRenderer.a(g, base.a().Description, this.a, base.a().DescriptionForegroundStyle, font, foreColor, colorScheme.ei, base.a().IsEnabled);
			}
			if (base.a().Checked)
			{
				Rectangle c = this.c;
				c.Inflate(2, 2);
				base.a(g, c, colorScheme, this.a, foreColor);
			}
			if (this.a)
			{
				JNSDL.a(g, base.a(), base.a().GetLargeImageList(base.a()), base.a().GetImageList(base.a()), this.c, CommandSizeStyle.Large, false);
			}
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00042BEE File Offset: 0x00040DEE
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			return new Point(this.a.X + 22, this.a.Bottom - 22);
		}

		// Token: 0x04000590 RID: 1424
		public new int a;

		// Token: 0x04000591 RID: 1425
		private new Rectangle a;
	}
}
