using System;

namespace Aspose.Words.NS067
{
	// Token: 0x0200052E RID: 1326
	internal class c0005ae : c000588
	{
		// Token: 0x060032C9 RID: 13001 RVA: 0x0011A0BC File Offset: 0x001182BC
		internal c0005ae(c00057a storyMaster) : base(storyMaster)
		{
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x060032CA RID: 13002 RVA: 0x0011A0C8 File Offset: 0x001182C8
		// (set) Token: 0x060032CB RID: 13003 RVA: 0x0011A0D0 File Offset: 0x001182D0
		internal override c00057e p0003fb
		{
			get
			{
				return this.f000f20;
			}
			set
			{
				this.f000f20 = (value as c0005af);
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x060032CC RID: 13004 RVA: 0x0011A0E0 File Offset: 0x001182E0
		// (set) Token: 0x060032CD RID: 13005 RVA: 0x0011A0E8 File Offset: 0x001182E8
		internal override c00057e p0003fc
		{
			get
			{
				return this.f000f20;
			}
			set
			{
				this.f000f20 = (value as c0005af);
			}
		}

		// Token: 0x060032CE RID: 13006 RVA: 0x0011A0F8 File Offset: 0x001182F8
		internal override c000584 m000f32(c00057e p0)
		{
			if (this.f000f20 == null)
			{
				this.f000f20 = new c0005af();
			}
			return this.f000f20;
		}

		// Token: 0x0400268D RID: 9869
		private c0005af f000f20;
	}
}
