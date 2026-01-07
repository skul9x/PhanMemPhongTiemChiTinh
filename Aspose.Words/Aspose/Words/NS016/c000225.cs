using System;
using System.IO;
using System.Text;

namespace Aspose.Words.NS016
{
	// Token: 0x02000259 RID: 601
	internal class c000225 : c00021b
	{
		// Token: 0x06001429 RID: 5161 RVA: 0x00052D24 File Offset: 0x00050F24
		internal c000225(Encoding textEncoding, string contentType, string uri, string text) : base(textEncoding, contentType, uri)
		{
			this.f0004ff = text;
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x00052D38 File Offset: 0x00050F38
		internal override MemoryStream m000705()
		{
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream, base.p000183);
			streamWriter.Write(this.f0004ff);
			streamWriter.Flush();
			memoryStream.Position = 0L;
			return memoryStream;
		}

		// Token: 0x040014E7 RID: 5351
		private readonly string f0004ff;
	}
}
