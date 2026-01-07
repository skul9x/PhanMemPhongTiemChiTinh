using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200001F RID: 31
	internal class JNSE : JNSD
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x000218FC File Offset: 0x0001FAFC
		public JNSE(ButtonCommand command, JNSAG owner, JNSD layoutItemOwner) : base(command, owner, layoutItemOwner)
		{
			this.a = command.GetSizeStyle();
			this.a = (command.a() != CommandStyle.Image);
			this.b = (command.Text.IndexOf(global::a.a("ᒉ")) <= 0);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00021951 File Offset: 0x0001FB51
		public new ButtonCommand a()
		{
			return this.a as ButtonCommand;
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0002195E File Offset: 0x0001FB5E
		public virtual bool UseBitmap
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00021961 File Offset: 0x0001FB61
		public virtual Size SmallItemSize
		{
			get
			{
				return base.a().SmallImageSize;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0002196E File Offset: 0x0001FB6E
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x00021976 File Offset: 0x0001FB76
		public virtual bool ShowText
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0002197F File Offset: 0x0001FB7F
		public new bool a()
		{
			return this.c;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00021987 File Offset: 0x0001FB87
		public new void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0002199F File Offset: 0x0001FB9F
		public override CommandType CommandType
		{
			get
			{
				if (this.SizeStyle == CommandSizeStyle.Large)
				{
					return CommandType.LargeButton;
				}
				return CommandType.SmallButton;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x000219AD File Offset: 0x0001FBAD
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x000219B5 File Offset: 0x0001FBB5
		public virtual CommandSizeStyle SizeStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x000219BE File Offset: 0x0001FBBE
		public virtual string Text
		{
			get
			{
				return this.a().Text;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x000219CB File Offset: 0x0001FBCB
		public virtual int ArrowWidth
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000219D0 File Offset: 0x0001FBD0
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			int x;
			int y;
			if (this.SizeStyle == CommandSizeStyle.Large)
			{
				int num = (int)textRenderer.a(g, keyTip, font, 0, 0).Width;
				x = this.a.X + (this.a.Width - num) / 2;
				y = this.a.Bottom - 6;
			}
			else
			{
				int num2 = this.d;
				if (this.d > 3)
				{
					num2 = this.d % 3;
				}
				x = this.a.X + 11;
				switch (num2)
				{
				case 0:
					y = this.a.Y - 8;
					break;
				case 1:
					y = this.a.Y + (this.a.Height - (font.Height + 1)) / 2;
					break;
				default:
					y = this.a.Bottom - 6;
					break;
				}
			}
			return new Point(x, y);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00021AB4 File Offset: 0x0001FCB4
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			if (base.a() != null)
			{
				this.a = JNSDL.a(this.a(), this.SizeStyle, base.a().GetImageList(base.a()), base.a().GetLargeImageList(base.a()));
				if (this.SizeStyle == CommandSizeStyle.Large)
				{
					int num = 0;
					if (this.ShowText && this.a().a() != CommandStyle.Image && this.Text.Length > 0)
					{
						if (!this.b)
						{
							num = JNSDL.a(g, textRenderer, this.Text, this.a().ForegroundStyle, font, 0, this.ArrowWidth) + 4;
							if (this.ArrowWidth > 0)
							{
								Font a_ = this.a().ForegroundStyle.a(font);
								if (JNSDL.a(g, this.a().Text, new Rectangle(0, 0, num, font.Height * 2), a_).Right > (float)(num - 4))
								{
									num += this.ArrowWidth;
								}
								this.a().ForegroundStyle.b();
							}
						}
						else
						{
							num = (int)textRenderer.a(g, this.a().Text, this.a().ForegroundStyle, font, 0, 0).Width;
							num++;
						}
						this.b = true;
					}
					else
					{
						this.b = false;
					}
					int width = base.a().LargeImageSize.Width;
					int num2 = base.a().LargeImageSize.Width + 10;
					if (num > num2)
					{
						num2 = num;
					}
					this.a = num2;
				}
				else
				{
					textRenderer.a(false);
					int num3 = 0;
					if (this.ShowText && this.Text.Length > 0)
					{
						num3 = (int)textRenderer.a(g, this.Text, this.a().ForegroundStyle, font, 0, 0).Width;
						this.b = true;
						if (!this.a && this.ArrowWidth == 0)
						{
							num3 += 4;
						}
						else if (this.ArrowWidth > 0)
						{
							num3 -= 2;
						}
					}
					else
					{
						this.b = false;
					}
					int num4 = 0;
					if (this.a)
					{
						num4 = this.SmallItemSize.Width + 6;
					}
					this.a = num4 + num3 + this.ArrowWidth;
					if (this.a < this.SmallItemSize.Width + 6)
					{
						this.a = this.SmallItemSize.Width + 6;
					}
				}
				this.b = this.a;
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00021D40 File Offset: 0x0001FF40
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			if (base.a() != null)
			{
				if (this.SizeStyle == CommandSizeStyle.Large)
				{
					if (this.a)
					{
						int x = left + (width - base.a().LargeImageSize.Width) / 2;
						this.c = new Rectangle(x, top + 4, base.a().LargeImageSize.Width, base.a().LargeImageSize.Height);
					}
					else
					{
						this.c = Rectangle.Empty;
					}
					if (this.b)
					{
						int y = top + base.a().LargeImageSize.Height + 4;
						this.b = new Rectangle(left, y, width, base.a().Font.Height * 2);
						if (this.b.Bottom > top + itemHeight)
						{
							this.b = new Rectangle(left, top + base.a().LargeImageSize.Height, width, itemHeight - base.a().LargeImageSize.Height);
						}
					}
					else
					{
						this.b = Rectangle.Empty;
					}
				}
				else if (this.a)
				{
					int width2 = this.SmallItemSize.Width;
					int height = this.SmallItemSize.Height;
					if (!this.b)
					{
						this.c = new Rectangle(left + 3, top + (itemHeight - height) / 2, width2, height);
					}
					else
					{
						this.c = new Rectangle(left + 2, top + (itemHeight - height) / 2, width2, height);
					}
					this.b = new Rectangle(left + width2 + 4, top, width - width2 - 4 - this.ArrowWidth, itemHeight);
				}
				else
				{
					this.b = new Rectangle(left + 2, top, width - 4, itemHeight);
				}
				this.a = new Rectangle(left, top, width, itemHeight);
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00021F28 File Offset: 0x00020128
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			bool flag = this.Hot || this.Active;
			bool flag2 = this.Pushed;
			bool flag3 = this.a().Checked;
			if (this.a())
			{
				flag2 = false;
				flag3 = true;
				flag = false;
			}
			if ((base.a().IsEnabled || this.Active) && (flag || flag3 || flag2))
			{
				this.DrawButtonBackground(g, colorScheme, this.SizeStyle, flag, flag3, flag2);
			}
			if (this.b)
			{
				Rectangle a_ = this.b;
				if (this.SizeStyle == CommandSizeStyle.Large)
				{
					textRenderer.a(true);
					textRenderer.b(StringAlignment.Near);
					textRenderer.a(StringAlignment.Center);
					a_.Y += 2;
				}
				else
				{
					textRenderer.b(StringAlignment.Center);
					textRenderer.a(StringAlignment.Near);
				}
				textRenderer.a(g, this.Text, a_, this.a().ForegroundStyle, font, foreColor, colorScheme.ei, base.a().IsEnabled);
				textRenderer.a(false);
			}
			if (this.a)
			{
				JNSDL.a(g, this.a(), base.a().GetLargeImageList(base.a()), base.a().GetImageList(base.a()), this.c, this.SizeStyle, this.UseBitmap);
			}
		}

		// Token: 0x040002AC RID: 684
		private new CommandSizeStyle a;

		// Token: 0x040002AD RID: 685
		private new bool a;

		// Token: 0x040002AE RID: 686
		internal new bool b;

		// Token: 0x040002AF RID: 687
		private new bool c;
	}
}
