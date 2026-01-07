using System;
using System.IO;

namespace Aspose.Words.NS016
{
	// Token: 0x02000252 RID: 594
	internal class c00014a : c00021b
	{
		// Token: 0x060013FF RID: 5119 RVA: 0x00051710 File Offset: 0x0004F910
		internal c00014a(string contentType, string uri, byte[] data) : base(null, contentType, uri)
		{
			this.f0001eb = data;
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x00051724 File Offset: 0x0004F924
		internal override MemoryStream m000705()
		{
			return new MemoryStream(this.f0001eb);
		}

		// Token: 0x040014C4 RID: 5316
		private readonly byte[] f0001eb;
	}
}
