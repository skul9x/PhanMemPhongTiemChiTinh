using System;
using System.IO;

namespace Aspose.Words.NS072
{
	// Token: 0x020005B7 RID: 1463
	internal class c000632 : c000631
	{
		// Token: 0x060038D2 RID: 14546 RVA: 0x00131D4C File Offset: 0x0012FF4C
		internal override void m00116f(MemoryStream p0, Stream p1)
		{
			c000633 stream = new c000634(p1);
			p0.WriteTo(stream);
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x00131D68 File Offset: 0x0012FF68
		internal override void m001162(c000621 p0)
		{
			p0.m00113a("/Filter", "/FlateDecode");
		}
	}
}
