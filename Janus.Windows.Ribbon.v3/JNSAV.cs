using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200009C RID: 156
	internal class JNSAV : JNSD
	{
		// Token: 0x06000D96 RID: 3478 RVA: 0x000598FC File Offset: 0x00057AFC
		public JNSAV(ContainerControlCommand command, JNSAG owner, JNSD layoutItemOwner) : base(command, owner, layoutItemOwner)
		{
			this.a = (command.a() != CommandStyle.Image);
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x00059919 File Offset: 0x00057B19
		public new ContainerControlCommand a()
		{
			return this.a as ContainerControlCommand;
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x00059926 File Offset: 0x00057B26
		public new Control a()
		{
			if (this.a is ContainerControlCommand)
			{
				return ((ContainerControlCommand)this.a).Control;
			}
			return null;
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x00059947 File Offset: 0x00057B47
		public override CommandType CommandType
		{
			get
			{
				return CommandType.ContainerControl;
			}
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x0005994A File Offset: 0x00057B4A
		public new bool a()
		{
			return this.a;
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x00059952 File Offset: 0x00057B52
		public new void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0005995C File Offset: 0x00057B5C
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			if (base.a() != null)
			{
				this.a = JNSDL.a(this.a as ButtonCommand, CommandSizeStyle.Small, base.a().GetImageList(base.a()), base.a().GetLargeImageList(base.a()));
				textRenderer.a(false);
				this.a = 0;
				if (this.a() && this.a().Text.Length > 0)
				{
					this.a = (int)textRenderer.a(g, this.a().Text, this.a().ForegroundStyle, font, 0, 0).Width + 1;
					this.b = true;
				}
				else
				{
					this.b = false;
				}
				int num = 0;
				if (this.a)
				{
					num = base.a().SmallImageSize.Width + 4;
				}
				int num2 = 0;
				if (this.a() != null || base.a().IsInDesignMode)
				{
					num2 = this.a().ControlWidth;
					if (this.a && this.b)
					{
						num2 += 2;
					}
					else if (this.b)
					{
						num2 += 4;
					}
				}
				this.a = num + this.a + num2;
			}
			this.b = this.a;
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x00059A98 File Offset: 0x00057C98
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			if (base.a() != null)
			{
				if (this.a)
				{
					int width2 = base.a().SmallImageSize.Width;
					this.c = new Rectangle(left + 2, top + 2, width2, base.a().SmallImageSize.Height);
					this.b = new Rectangle(left + width2 + 4, top, this.a, itemHeight);
					int x = left + (width2 + 4 + this.a);
				}
				else if (this.b)
				{
					this.b = new Rectangle(left + 2, top, this.a, itemHeight);
					int x = left + (this.a + 4);
				}
				if (this.a() != null)
				{
					int x = left + width - this.a().ControlWidth;
					Rectangle bounds = new Rectangle(x, top + (itemHeight - this.a().Height) / 2, this.a().ControlWidth, this.a().Height);
					if ((itemHeight - this.a().Height) % 2 != 0)
					{
						bounds.Y++;
					}
					this.a().Bounds = bounds;
					this.a(this.a());
					this.a().Visible = true;
				}
				this.a = new Rectangle(left, top, width, itemHeight);
			}
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x00059BF0 File Offset: 0x00057DF0
		private new void a(Control A_1)
		{
			if (base.a() != null && base.a().ParentControl != null && !base.a().ParentControl.Controls.Contains(A_1))
			{
				if (base.a().ParentControl is Ribbon && ((Ribbon)base.a().ParentControl).Minimized)
				{
					return;
				}
				base.a().ParentControl.Controls.Add(A_1);
			}
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00059C6C File Offset: 0x00057E6C
		public override void MoveY(int y)
		{
			int num = this.a.Y - y;
			this.a.Y = y;
			if (!this.b.IsEmpty)
			{
				this.b.Y = this.b.Y - num;
			}
			if (!this.c.IsEmpty)
			{
				this.c.Y = this.c.Y - num;
			}
			if (this.a() != null)
			{
				Rectangle bounds = this.a().Bounds;
				bounds.Y -= num;
				this.a().Bounds = bounds;
			}
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x00059D04 File Offset: 0x00057F04
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			this.a().a();
			if (this.b)
			{
				textRenderer.b(StringAlignment.Center);
				textRenderer.a(StringAlignment.Near);
				textRenderer.a(g, this.a().Text, this.b, this.a().ForegroundStyle, font, foreColor, colorScheme.ei, base.a().IsEnabled);
			}
			if (this.a)
			{
				JNSDL.a(g, this.a(), base.a().GetLargeImageList(base.a()), base.a().GetImageList(base.a()), this.c, this.a().SizeStyle, false);
			}
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00059DB4 File Offset: 0x00057FB4
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			Rectangle rectangle = this.c;
			if (rectangle.IsEmpty)
			{
				if (this.a() != null)
				{
					rectangle = this.a().Bounds;
				}
				else
				{
					rectangle = this.a;
				}
			}
			int num = this.d;
			if (this.d > 3)
			{
				num = this.d % 3;
			}
			int num2 = (int)textRenderer.a(g, keyTip, font, 0, 0).Width;
			int x = rectangle.X + (rectangle.Width - num2) / 2;
			int y;
			switch (num)
			{
			case 0:
				y = rectangle.Y - 8;
				break;
			case 1:
				y = rectangle.Y + (rectangle.Height - (font.Height + 1)) / 2;
				break;
			default:
				y = rectangle.Bottom - 6;
				break;
			}
			return new Point(x, y);
		}

		// Token: 0x040006EB RID: 1771
		private new bool a;

		// Token: 0x040006EC RID: 1772
		private new int a;
	}
}
