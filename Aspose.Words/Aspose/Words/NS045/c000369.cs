using System;
using Aspose.Words.NS019;

namespace Aspose.Words.NS045
{
	// Token: 0x020003C2 RID: 962
	internal class c000369
	{
		// Token: 0x0600224D RID: 8781 RVA: 0x000B5920 File Offset: 0x000B3B20
		private c000369()
		{
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x000B5928 File Offset: 0x000B3B28
		internal static void m000006(c000082 p0, c000367 p1)
		{
			p1.m000708("w:tblGrid");
			foreach (int num in p0.p000043)
			{
				p1.m000a37("w:gridCol", new object[]
				{
					"w:w",
					num
				});
			}
			p1.m000709();
		}
	}
}
