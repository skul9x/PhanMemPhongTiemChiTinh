using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x020005FD RID: 1533
	internal abstract class c000674
	{
		// Token: 0x06003ACC RID: 15052
		internal abstract void m000006(c0002f8 p0);

		// Token: 0x06003ACD RID: 15053 RVA: 0x0013A2BC File Offset: 0x001384BC
		internal MemoryStream m0006ad()
		{
			MemoryStream memoryStream = new MemoryStream();
			c0002f8 c0002f = new c0002f8(memoryStream);
			this.m000006(c0002f);
			c0002f.m00019d();
			return memoryStream;
		}
	}
}
