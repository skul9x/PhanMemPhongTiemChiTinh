using System;
using System.IO;

namespace Aspose.Words.NS072
{
	// Token: 0x020005E0 RID: 1504
	internal class c000662 : c000631
	{
		// Token: 0x06003A14 RID: 14868 RVA: 0x00136FE4 File Offset: 0x001351E4
		internal override void m00116f(MemoryStream p0, Stream p1)
		{
			p0.WriteTo(p1);
		}

		// Token: 0x06003A15 RID: 14869 RVA: 0x00136FF0 File Offset: 0x001351F0
		internal override void m001162(c000621 p0)
		{
			p0.m00113a("/Filter", "/DCTDecode");
		}
	}
}
