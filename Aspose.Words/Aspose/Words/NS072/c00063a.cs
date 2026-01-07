using System;
using System.IO;

namespace Aspose.Words.NS072
{
	// Token: 0x020005BE RID: 1470
	internal class c00063a : c000631
	{
		// Token: 0x06003909 RID: 14601 RVA: 0x0013290C File Offset: 0x00130B0C
		internal override void m00116f(MemoryStream p0, Stream p1)
		{
			c000633 stream = new c00063b(p1);
			p0.WriteTo(stream);
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x00132928 File Offset: 0x00130B28
		internal override void m001162(c000621 p0)
		{
			p0.m00113a("/Filter", "/RunLengthDecode");
		}
	}
}
