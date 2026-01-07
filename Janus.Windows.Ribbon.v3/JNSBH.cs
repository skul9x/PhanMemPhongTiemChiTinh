using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000063 RID: 99
	internal class JNSBH : JNSAH
	{
		// Token: 0x060009E9 RID: 2537 RVA: 0x000430FC File Offset: 0x000412FC
		public JNSBH(ButtonCommand command, JNSAG owner) : base(command, owner)
		{
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00043108 File Offset: 0x00041308
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			if (base.a() != null)
			{
				int num = 18;
				this.a = JNSDL.a(base.a(), CommandSizeStyle.Small, base.a().GetImageList(base.a()), base.a().GetLargeImageList(base.a()));
				int num2 = 0;
				if (this.a)
				{
					num2 = base.a().SmallImageSize.Width + 8;
				}
				int num3 = (int)textRenderer.a(g, base.a().Text, base.a().ForegroundStyle, base.a().Font, 0, 0).Width + 1 + 4;
				this.a = num2 + num3 + num;
			}
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x000431BC File Offset: 0x000413BC
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			int num = 18;
			if (base.a() != null)
			{
				Size smallImageSize = base.a().SmallImageSize;
				int num2 = 0;
				if (this.a)
				{
					num2 = smallImageSize.Width + 8;
					this.c = new Rectangle(left + 4, top + 4, smallImageSize.Width, smallImageSize.Height);
				}
				else
				{
					this.c = Rectangle.Empty;
				}
				this.b = new Rectangle(left + num2 + 7, top, width - num2 - num - 2, itemHeight);
				this.a = new Rectangle(left, top, width, itemHeight);
			}
		}
	}
}
