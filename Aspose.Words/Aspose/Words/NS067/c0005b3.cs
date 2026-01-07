using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000533 RID: 1331
	internal class c0005b3 : c000587
	{
		// Token: 0x060032E9 RID: 13033 RVA: 0x0011A2CC File Offset: 0x001184CC
		internal override c000584 m000f32(c00057e p0)
		{
			if (this.p0003fb == null)
			{
				this.p0003fb = new c0005b4();
				this.p0003fb.f000a35 = this;
				this.p0003fb.p0003f8 = this.p000212;
			}
			return (c000584)this.p0003fb;
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x060032EA RID: 13034 RVA: 0x0011A30C File Offset: 0x0011850C
		internal new c0005b2 p000212
		{
			get
			{
				return (c0005b2)base.p000212;
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x060032EB RID: 13035 RVA: 0x0011A31C File Offset: 0x0011851C
		internal override c00057e p0003fc
		{
			get
			{
				return this.p0003fb;
			}
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x0011A324 File Offset: 0x00118524
		internal override bool m000f46()
		{
			if (base.m000f46())
			{
				((c0005b4)this.p0003fb).m000f52(int.MaxValue);
				base.p0003fd = false;
			}
			return false;
		}
	}
}
