using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000530 RID: 1328
	internal class c0005b0 : c000588
	{
		// Token: 0x060032D2 RID: 13010 RVA: 0x0011A128 File Offset: 0x00118328
		internal c0005b0(c00057a storyMaster) : base(storyMaster)
		{
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x060032D3 RID: 13011 RVA: 0x0011A134 File Offset: 0x00118334
		// (set) Token: 0x060032D4 RID: 13012 RVA: 0x0011A13C File Offset: 0x0011833C
		internal override c00057e p0003fb
		{
			get
			{
				return this.f000f20;
			}
			set
			{
				this.f000f20 = (value as c0005b1);
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x060032D5 RID: 13013 RVA: 0x0011A14C File Offset: 0x0011834C
		// (set) Token: 0x060032D6 RID: 13014 RVA: 0x0011A154 File Offset: 0x00118354
		internal override c00057e p0003fc
		{
			get
			{
				return this.f000f20;
			}
			set
			{
				this.f000f20 = (value as c0005b1);
			}
		}

		// Token: 0x060032D7 RID: 13015 RVA: 0x0011A164 File Offset: 0x00118364
		internal override c000584 m000f32(c00057e p0)
		{
			if (this.f000f20 == null)
			{
				this.f000f20 = new c0005b1();
			}
			return this.f000f20;
		}

		// Token: 0x0400268E RID: 9870
		private c0005b1 f000f20;
	}
}
