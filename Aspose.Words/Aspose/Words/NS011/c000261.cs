using System;
using System.IO;
using Aspose.Words.NS014;

namespace Aspose.Words.NS011
{
	// Token: 0x0200011D RID: 285
	internal class c000261 : c000037, i000262
	{
		// Token: 0x06000B85 RID: 2949 RVA: 0x0002FDB8 File Offset: 0x0002DFB8
		internal c000261() : base(enum00003a.f000068)
		{
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0002FDC8 File Offset: 0x0002DFC8
		protected override void DoWrite(BinaryWriter writer)
		{
			base.DoWrite(writer);
			base.p000017.p00001a = base.p00055e.Count;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0002FDE8 File Offset: 0x0002DFE8
		c000034 i000262.m0007d7(int p0)
		{
			for (int i = 0; i < base.p000006; i++)
			{
				c000039 c = base.p00055e.get_p000013(i);
				if (c is c000263)
				{
					c000263 c2 = (c000263)c;
					if (c2.f000bc5 == p0)
					{
						return c2.m000743();
					}
				}
			}
			return null;
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0002FE34 File Offset: 0x0002E034
		void i000262.m0007d8(int p0, c000034 p1)
		{
			int ruleId = base.p000006 + 1;
			c000263 value = new c000263(ruleId, p0, p1);
			base.p00055e.Add(value);
		}
	}
}
