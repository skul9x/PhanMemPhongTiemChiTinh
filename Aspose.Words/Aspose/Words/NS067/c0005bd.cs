using System;

namespace Aspose.Words.NS067
{
	// Token: 0x0200053C RID: 1340
	internal class c0005bd : c000587
	{
		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06003326 RID: 13094 RVA: 0x0011B06C File Offset: 0x0011926C
		// (set) Token: 0x06003327 RID: 13095 RVA: 0x0011B07C File Offset: 0x0011927C
		internal new c0005ad p000212
		{
			get
			{
				return (c0005ad)base.p000212;
			}
			set
			{
				base.p000212 = value;
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06003328 RID: 13096 RVA: 0x0011B088 File Offset: 0x00119288
		// (set) Token: 0x06003329 RID: 13097 RVA: 0x0011B098 File Offset: 0x00119298
		internal new c0005be p0003fb
		{
			get
			{
				return (c0005be)base.p0003fb;
			}
			set
			{
				base.p0003fb = value;
			}
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x0600332A RID: 13098 RVA: 0x0011B0A4 File Offset: 0x001192A4
		// (set) Token: 0x0600332B RID: 13099 RVA: 0x0011B0B4 File Offset: 0x001192B4
		internal new c0005be p0003fc
		{
			get
			{
				return (c0005be)base.p0003fb;
			}
			set
			{
				base.p0003fb = value;
			}
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x0011B0C0 File Offset: 0x001192C0
		internal override c000584 m000f32(c00057e p0)
		{
			if (p0.p0003e7 == enum000580.f001a39)
			{
				return null;
			}
			if (this.p0003fb == null)
			{
				this.p0003fb = new c0005be();
				this.p0003fb.p000212 = this;
			}
			return this.p0003fb;
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x0011B0F4 File Offset: 0x001192F4
		internal override bool m000f46()
		{
			if (base.m000f46())
			{
				this.p0003fb.m000f52(int.MaxValue);
				base.p0003fd = false;
			}
			return false;
		}
	}
}
