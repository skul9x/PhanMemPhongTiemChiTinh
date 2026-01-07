using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000DD RID: 221
	internal class JNSCA : JNSE
	{
		// Token: 0x06000F35 RID: 3893 RVA: 0x000673BE File Offset: 0x000655BE
		public JNSCA(ButtonCommand command, JNSAG owner, JNSCV qaBarOwner) : base(command, owner, null)
		{
			this.a = qaBarOwner;
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x000673D0 File Offset: 0x000655D0
		public override bool UseBitmap
		{
			get
			{
				if (this.a.g() && this.a.a != null)
				{
					return base.a().a.j();
				}
				return base.a().Ribbon != null && base.a().Ribbon.j();
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x00067427 File Offset: 0x00065627
		// (set) Token: 0x06000F38 RID: 3896 RVA: 0x0006742A File Offset: 0x0006562A
		public override CommandSizeStyle SizeStyle
		{
			get
			{
				return CommandSizeStyle.Small;
			}
			set
			{
				base.SizeStyle = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x00067433 File Offset: 0x00065633
		// (set) Token: 0x06000F3A RID: 3898 RVA: 0x00067436 File Offset: 0x00065636
		public override bool ShowText
		{
			get
			{
				return false;
			}
			set
			{
				base.ShowText = value;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x0006743F File Offset: 0x0006563F
		public override Size SmallItemSize
		{
			get
			{
				return new Size(16, 16);
			}
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0006744A File Offset: 0x0006564A
		public override void Invalidate()
		{
			if (this.a != null)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x00067460 File Offset: 0x00065660
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			int num = (int)textRenderer.a(g, keyTip, font, 0, 0).Width;
			int x = this.a.X + (this.a.Width - num) / 2;
			int y = this.a.Bottom - 10;
			if (this.a)
			{
				return this.a.PointToScreen(this, new Point(x, y));
			}
			return new Point(x, y);
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000674D1 File Offset: 0x000656D1
		internal new Ribbon a()
		{
			if (base.a() != null)
			{
				return base.a().Ribbon;
			}
			return null;
		}

		// Token: 0x04000815 RID: 2069
		private new JNSCV a;
	}
}
