using System;
using System.IO;
using Aspose.Words.NS040;

namespace Aspose.Words.NS031
{
	// Token: 0x0200031F RID: 799
	internal class c0000e9
	{
		// Token: 0x06001C2A RID: 7210 RVA: 0x000906A8 File Offset: 0x0008E8A8
		internal c0000e9(Stream stream, Document doc)
		{
			this.f000542 = new c0001c8(stream);
			this.f0004d9 = doc;
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x000906C4 File Offset: 0x0008E8C4
		internal void m00001a()
		{
			c0000ea.m00001a(this);
			c0000e8.m00001a(this);
			c0000e6.m00001a(this);
			this.m0002a7();
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x000906E0 File Offset: 0x0008E8E0
		private void m0002a7()
		{
			c0001f2 documentPart = this.f000542.m00068c(null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument");
			c0000e7 c0000e = new c0000e7(this.f000542, documentPart, this.f0004d9);
			c0000e.m00001a();
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x00090718 File Offset: 0x0008E918
		internal c000109 m0002a8(string p0)
		{
			c0001f2 c0001f = this.f000542.m00068b(null, p0);
			if (c0001f == null)
			{
				return null;
			}
			return new c000109(c0001f);
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001C2E RID: 7214 RVA: 0x00090740 File Offset: 0x0008E940
		internal Document p00001f
		{
			get
			{
				return this.f0004d9;
			}
		}

		// Token: 0x0400190A RID: 6410
		private readonly c0001c8 f000542;

		// Token: 0x0400190B RID: 6411
		private readonly Document f0004d9;
	}
}
