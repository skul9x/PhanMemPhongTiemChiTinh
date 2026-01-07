using System;
using Aspose.Words.NS067;

namespace Aspose.Words.NS027
{
	// Token: 0x020002DC RID: 732
	internal class c0002da : c0002d4
	{
		// Token: 0x060019C8 RID: 6600 RVA: 0x00077368 File Offset: 0x00075568
		internal c0002da(c00057e part) : base(part)
		{
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x00077374 File Offset: 0x00075574
		internal enum0002db p000246
		{
			get
			{
				int num = base.p000238;
				if (num <= 21586)
				{
					if (num <= 21537)
					{
						if (num == 21514)
						{
							return enum0002db.f000f32;
						}
						switch (num)
						{
						case 21536:
						case 21537:
							return enum0002db.f000a31;
						default:
							return enum0002db.f000a31;
						}
					}
					else if (num != 21577 && num != 21586)
					{
						return enum0002db.f000a31;
					}
				}
				else if (num <= 21639)
				{
					if (num != 21595)
					{
						if (num != 21639)
						{
							return enum0002db.f000a31;
						}
						return enum0002db.f000f2a;
					}
				}
				else
				{
					if (num == 21779)
					{
						return enum0002db.f000f31;
					}
					if (num == 21788)
					{
						return enum0002db.f000f30;
					}
					switch (num)
					{
					case 21857:
						return enum0002db.f000f6c;
					case 21858:
						return enum0002db.f000f6d;
					case 21859:
						return enum0002db.f000f6f;
					case 21860:
						return enum0002db.f000f6e;
					default:
						return enum0002db.f000a31;
					}
				}
				return enum0002db.f000f2e;
			}
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x00077434 File Offset: 0x00075634
		internal override void m0005dd(c0002d0 p0)
		{
			c00057a c00057a = (c00057a)this.f000f20;
			if (21577 == c00057a.p000238 && c00057a.p00020b != null && 21595 == c00057a.p00020b.p000238)
			{
				return;
			}
			p0.m00092c(this);
		}
	}
}
