using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200005B RID: 91
	internal class JNSDB : JNSD
	{
		// Token: 0x06000942 RID: 2370 RVA: 0x0003F6E4 File Offset: 0x0003D8E4
		public JNSDB(CommandBase command, JNSAG owner) : base(command, owner, null)
		{
			if (command is GalleryItem)
			{
				this.a = ((GalleryItem)command).Text;
				this.a = ((GalleryItem)command).ForegroundStyle;
				return;
			}
			if (command is SeparatorCommand)
			{
				this.a = ((SeparatorCommand)command).Title;
				this.a = ((SeparatorCommand)command).ForegroundStyle;
				return;
			}
			this.a = global::a.a("");
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0003F760 File Offset: 0x0003D960
		public new string a()
		{
			return this.a;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0003F768 File Offset: 0x0003D968
		public new int a(Font A_1)
		{
			if (this.a.Length > 0)
			{
				return A_1.Height + 6;
			}
			return 2;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0003F784 File Offset: 0x0003D984
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			if (this.a.Length > 0)
			{
				this.a = (int)textRenderer.a(g, this.a, this.a, font, 0, 0).Width + 1;
				this.a += 17;
				return;
			}
			this.a = 4;
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0003F7DD File Offset: 0x0003D9DD
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.a = new Rectangle(left, top, width, itemHeight);
			this.b = new Rectangle(left + 10, top, width - 7, itemHeight);
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0003F808 File Offset: 0x0003DA08
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			Pen pen = new Pen(colorScheme.o);
			if (this.a.Length > 0)
			{
				Rectangle rect = this.a;
				if (!this.a)
				{
					using (Brush brush = new SolidBrush(colorScheme.p))
					{
						g.FillRectangle(brush, rect);
					}
				}
				StringAlignment a_ = textRenderer.a();
				textRenderer.b(StringAlignment.Center);
				textRenderer.a(StringAlignment.Near);
				textRenderer.a(g, this.a, this.b, this.a, font, foreColor, colorScheme.ei, true);
				textRenderer.a(a_);
				g.DrawLine(pen, this.a.Left, this.a.Bottom - 1, this.a.Right - 1, this.a.Bottom - 1);
			}
			else
			{
				int num = this.a.Left;
				if (!this.a)
				{
					num += base.a().SmallImageSize.Width + 16;
				}
				g.DrawLine(pen, num, this.a.Top, this.a.Right - 1, this.a.Top);
				if (this.a)
				{
					g.DrawLine(Pens.White, num, this.a.Top + 1, this.a.Right - 1, this.a.Top + 1);
				}
			}
			pen.Dispose();
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0003F990 File Offset: 0x0003DB90
		public override CommandType CommandType
		{
			get
			{
				return CommandType.Separator;
			}
		}

		// Token: 0x0400055F RID: 1375
		private new string a;

		// Token: 0x04000560 RID: 1376
		private new RibbonForegroundStyle a;

		// Token: 0x04000561 RID: 1377
		internal new bool a;
	}
}
