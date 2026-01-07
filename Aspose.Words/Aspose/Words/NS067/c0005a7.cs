using System;
using Aspose.Words.NS068;

namespace Aspose.Words.NS067
{
	// Token: 0x02000527 RID: 1319
	internal class c0005a7 : c000584
	{
		// Token: 0x06003254 RID: 12884 RVA: 0x00118A24 File Offset: 0x00116C24
		internal c0005a7(c00057e value)
		{
			this.f001a9c = value;
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06003255 RID: 12885 RVA: 0x00118A34 File Offset: 0x00116C34
		internal bool p000201
		{
			get
			{
				return null == this.f001a9c;
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06003256 RID: 12886 RVA: 0x00118A40 File Offset: 0x00116C40
		internal override int p0000b3
		{
			get
			{
				return this.f001a9c.p0000b3;
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06003257 RID: 12887 RVA: 0x00118A50 File Offset: 0x00116C50
		internal override int p0000e9
		{
			get
			{
				return this.f001a9c.p0000e9;
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06003258 RID: 12888 RVA: 0x00118A60 File Offset: 0x00116C60
		internal override enum000580 p0003e7
		{
			get
			{
				return enum000580.f001a38;
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06003259 RID: 12889 RVA: 0x00118A64 File Offset: 0x00116C64
		internal override int p000193
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x0600325A RID: 12890 RVA: 0x00118A6C File Offset: 0x00116C6C
		internal override c0005eb p0003f6
		{
			get
			{
				if (base.p0003f6 == null && !this.p000201)
				{
					c0005f9 c0005f = new c0005f9();
					c0005a8.m000600(c0005f, this.p0003ed, this.p0003ee);
					c0005f.m000063(this.f001a9c.p0003f6);
					return c0005f;
				}
				return base.p0003f6;
			}
		}

		// Token: 0x0400265E RID: 9822
		internal readonly c00057e f001a9c;
	}
}
