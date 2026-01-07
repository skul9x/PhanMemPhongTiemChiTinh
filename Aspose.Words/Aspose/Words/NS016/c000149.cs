using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Aspose.Words.NS016
{
	// Token: 0x02000251 RID: 593
	internal class c000149 : c00021b
	{
		// Token: 0x060013FD RID: 5117 RVA: 0x000516A0 File Offset: 0x0004F8A0
		internal c000149(string contentType, string uri, ImageFormat outFormat, c00014e transform) : base(null, contentType, uri)
		{
			this.f001e56 = outFormat;
			this.f001b75 = transform;
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x000516BC File Offset: 0x0004F8BC
		internal override MemoryStream m000705()
		{
			MemoryStream memoryStream = new MemoryStream();
			using (Image image = this.f001b75.m0003eb())
			{
				c000153.m0003ef(image, memoryStream, this.f001e56);
			}
			memoryStream.Position = 0L;
			return memoryStream;
		}

		// Token: 0x040014C2 RID: 5314
		private readonly ImageFormat f001e56;

		// Token: 0x040014C3 RID: 5315
		private readonly c00014e f001b75;
	}
}
