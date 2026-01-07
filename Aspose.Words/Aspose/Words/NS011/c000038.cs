using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x020000FC RID: 252
	internal class c000038 : c000037
	{
		// Token: 0x06000A64 RID: 2660 RVA: 0x00029058 File Offset: 0x00027258
		internal c000038() : base(enum00003a.f000063)
		{
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x00029068 File Offset: 0x00027268
		internal static c000038 m001259()
		{
			return new c000038
			{
				p00055e = 
				{
					new c000031(),
					new c000241()
				}
			};
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x000290A0 File Offset: 0x000272A0
		internal void m00125a(BinaryReader p0)
		{
			if (this.p00055f != null)
			{
				this.p00055f.m00125a(p0);
			}
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x000290B8 File Offset: 0x000272B8
		internal void m00125b(BinaryWriter p0)
		{
			if (this.p00055f != null)
			{
				this.p00055f.m00125b(p0);
			}
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x000290D0 File Offset: 0x000272D0
		internal void m00125c()
		{
			if (this.p00055f != null && this.p00055f.p000006 == 0)
			{
				base.p00055e.Remove(this.p00055f);
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x000290F8 File Offset: 0x000272F8
		internal c000241 p00055f
		{
			get
			{
				return base.m001258(typeof(c000241)) as c000241;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00029110 File Offset: 0x00027310
		internal c000031 p000560
		{
			get
			{
				return base.m001258(typeof(c000031)) as c000031;
			}
		}
	}
}
