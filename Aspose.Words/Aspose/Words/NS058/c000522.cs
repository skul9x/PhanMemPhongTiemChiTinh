using System;

namespace Aspose.Words.NS058
{
	// Token: 0x020004AB RID: 1195
	internal class c000522
	{
		// Token: 0x06002B15 RID: 11029 RVA: 0x000F284C File Offset: 0x000F0A4C
		public static Guid m000d9c(byte[] p0)
		{
			return c000522.m000d9c(p0, 0, p0.Length);
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x000F2858 File Offset: 0x000F0A58
		public static Guid m000d9c(byte[] p0, int p1, int p2)
		{
			c000526 c = c000526.Create();
			return new Guid(c.ComputeHash(p0, p1, p2));
		}
	}
}
