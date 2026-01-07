using System;

namespace Aspose.Words.NS062
{
	// Token: 0x020004C4 RID: 1220
	internal class c00053b
	{
		// Token: 0x06002C68 RID: 11368 RVA: 0x000FD600 File Offset: 0x000FB800
		internal c00053b(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f00012d = writer.m000de7("/META-INF/manifest.xml");
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x000FD620 File Offset: 0x000FB820
		internal void m000006()
		{
			this.f00012d.m000df1();
			this.f00012d.m000a37("manifest:file-entry", new object[]
			{
				"manifest:media-type",
				this.f0000c2.p00001f.IsTemplate ? "application/vnd.oasis.opendocument.text-template" : "application/vnd.oasis.opendocument.text",
				"manifest:full-path",
				"/"
			});
			this.m000dec("text/xml", "content.xml");
			this.m000dec("text/xml", "styles.xml");
			this.m000dec("text/xml", "meta.xml");
			this.m000dec("text/xml", "settings.xml");
			if (this.f0000c2.p0003cd.Count > 0)
			{
				this.m000dec("", "Pictures/");
			}
			foreach (object obj in this.f0000c2.p0003cd)
			{
				c00053d c00053d = (c00053d)obj;
				this.m000dec(c00053d.f001964, c00053d.f001965);
			}
			if (this.f0000c2.p0003ce.Count > 0)
			{
				this.m000dec("", "ObjectReplacements/");
			}
			foreach (object obj2 in this.f0000c2.p0003ce)
			{
				c00053d c00053d2 = (c00053d)obj2;
				this.m000dec(c00053d2.f001964, c00053d2.f001965);
			}
			this.f00012d.m000707();
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x000FD7D8 File Offset: 0x000FB9D8
		internal void m000dec(string p0, string p1)
		{
			this.f00012d.m000a37("manifest:file-entry", new object[]
			{
				"manifest:media-type",
				p0,
				"manifest:full-path",
				p1
			});
		}

		// Token: 0x040023F5 RID: 9205
		private readonly c00053c f00012d;

		// Token: 0x040023F6 RID: 9206
		private readonly c000539 f0000c2;
	}
}
