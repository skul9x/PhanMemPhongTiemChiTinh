using System;
using Aspose.Words.Fonts;
using Aspose.Words.NS013;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004C9 RID: 1225
	internal class c000540
	{
		// Token: 0x06002C9C RID: 11420 RVA: 0x000FEFBC File Offset: 0x000FD1BC
		internal c000540(c000539 writer)
		{
			this.f0000c2 = writer;
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x000FEFCC File Offset: 0x000FD1CC
		internal void m000006()
		{
			c00053c p = this.f0000c2.p000277;
			p.m000708("office:font-face-decls");
			foreach (object obj in this.f0000c2.p00001f.FontInfos)
			{
				FontInfo p2 = (FontInfo)obj;
				this.m000e13(p2);
			}
			p.m000709();
		}

		// Token: 0x06002C9E RID: 11422 RVA: 0x000FF04C File Offset: 0x000FD24C
		private void m000e13(FontInfo p0)
		{
			c00053c p = this.f0000c2.p000277;
			string arg = (p0.EmbeddedData != null && c0001c3.m00064e(p0.AltName)) ? string.Format(", {0}", p0.AltName) : "";
			p.m000a38("style:font-face", new object[]
			{
				"style:name",
				p0.Name,
				"svg:font-family",
				string.Format("{0}{1}", p0.Name, arg),
				"style:font-pitch",
				c000159.m00043a(p0.Pitch)
			});
			p.m000a3a("style:font-family-generic", c000159.m000438(p0.Family));
			if (p0.Charset == 2)
			{
				p.m000a3a("style:font-charset", "x-symbol");
			}
			p.m000709();
		}

		// Token: 0x04002401 RID: 9217
		private readonly c000539 f0000c2;
	}
}
