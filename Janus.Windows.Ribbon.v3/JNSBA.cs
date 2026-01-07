using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000B6 RID: 182
	internal class JNSBA : JNSD
	{
		// Token: 0x06000E9F RID: 3743 RVA: 0x00062796 File Offset: 0x00060996
		public JNSBA(JNSAG owner, JNSD layoutItemOwner) : base(null, owner, layoutItemOwner)
		{
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x000627A1 File Offset: 0x000609A1
		public override void Invalidate()
		{
			if (base.a() != null && base.a().ParentControl != null)
			{
				base.a().ParentControl.Invalidate(this.a);
			}
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x000627D0 File Offset: 0x000609D0
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			if (this.Hot || this.Active)
			{
				if (this.Pushed)
				{
					JNSBL.a(g, this.a, colorScheme, true);
				}
				else
				{
					JNSBL.e(g, this.a, colorScheme, true);
				}
			}
			Image image = JNSDL.a(JNSDD.b());
			if (image != null)
			{
				Rectangle a_ = new Rectangle(this.a.X + (this.a.Width - image.Size.Width) / 2 + 1, this.a.Y + (this.a.Height - image.Size.Height) / 2, image.Size.Width, image.Size.Height);
				JNSDL.a(g, image, a_, colorScheme.eh);
			}
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x000628AC File Offset: 0x00060AAC
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			int num = (int)textRenderer.a(g, keyTip, font, 0, 0).Width;
			int x = this.a.X + (this.a.Width - num) / 2;
			int y = this.a.Bottom + 2;
			return new Point(x, y);
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x00062900 File Offset: 0x00060B00
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x00062908 File Offset: 0x00060B08
		public override bool Hot
		{
			get
			{
				return base.Hot;
			}
			set
			{
				if (value != base.Hot)
				{
					base.Hot = value;
					JNSCE jnsce = this.a as JNSCE;
					if (jnsce != null && jnsce.a().Ribbon != null)
					{
						if (value)
						{
							jnsce.a().Ribbon.d(this);
							return;
						}
						jnsce.a().Ribbon.d(null);
					}
				}
			}
		}
	}
}
