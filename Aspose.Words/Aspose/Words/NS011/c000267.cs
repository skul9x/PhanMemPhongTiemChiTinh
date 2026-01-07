using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS011
{
	// Token: 0x02000122 RID: 290
	internal class c000267 : c000269
	{
		// Token: 0x06000BA0 RID: 2976 RVA: 0x00030440 File Offset: 0x0002E640
		internal c000267(int id, int dataLength) : base(id, dataLength)
		{
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0003044C File Offset: 0x0002E64C
		internal c000267(int id, string value) : base(id, c00002c.m000059(value))
		{
			this.f000a82 = value;
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00030464 File Offset: 0x0002E664
		internal override void m0006c4(BinaryReader p0)
		{
			this.f000a82 = c00002c.m000053(p0, base.p0001ca);
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00030478 File Offset: 0x0002E678
		internal override void m00075d(BinaryWriter p0)
		{
			c00002c.m000056(this.f000a82, p0);
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x00030488 File Offset: 0x0002E688
		internal string p000158
		{
			get
			{
				return this.f000a82;
			}
		}

		// Token: 0x04000917 RID: 2327
		private string f000a82;
	}
}
