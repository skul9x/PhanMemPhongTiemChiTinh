using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200002F RID: 47
	internal class JNSL : JNSK
	{
		// Token: 0x0600065A RID: 1626 RVA: 0x00026268 File Offset: 0x00024468
		public JNSL(DropDownCommand command, JNSAG owner, JNSCV qaBarOwner) : base(command, owner, null)
		{
			this.a = qaBarOwner;
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0002627C File Offset: 0x0002447C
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

		// Token: 0x0600065C RID: 1628 RVA: 0x000262D3 File Offset: 0x000244D3
		public override void Invalidate()
		{
			if (this.a != null)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x000262E8 File Offset: 0x000244E8
		public override int ArrowWidth
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x000262EC File Offset: 0x000244EC
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x000262EF File Offset: 0x000244EF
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

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x000262F8 File Offset: 0x000244F8
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x000262FB File Offset: 0x000244FB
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

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00026304 File Offset: 0x00024504
		public override Size SmallItemSize
		{
			get
			{
				return new Size(16, 16);
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00026310 File Offset: 0x00024510
		public override void DropDown(bool selectFirstItem)
		{
			if (!this.c)
			{
				return;
			}
			DropDownCommand dropDownCommand = base.a() as DropDownCommand;
			if (dropDownCommand.c())
			{
				JNSAG jnsag = base.a().ParentControl as JNSAG;
				if (jnsag == null && base.a() is Ribbon)
				{
					jnsag = (Ribbon)base.a();
				}
				JNSAM jnsam = new JNSAM(jnsag, dropDownCommand.Commands, this, dropDownCommand);
				jnsam.c = selectFirstItem;
				base.a(true);
				this.c = false;
				jnsam.a(this.a.PointToScreen(this, new Point(this.a.X, this.a.Y)));
				this.c = true;
				base.a(false);
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x000263CC File Offset: 0x000245CC
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			int num = (int)textRenderer.a(g, keyTip, font, 0, 0).Width;
			int x = this.a.X + (this.a.Width - num) / 2;
			int y = this.a.Bottom - 10;
			return this.a.PointToScreen(this, new Point(x, y));
		}

		// Token: 0x04000428 RID: 1064
		private new JNSCV a;
	}
}
