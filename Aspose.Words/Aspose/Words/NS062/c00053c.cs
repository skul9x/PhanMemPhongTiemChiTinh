using System;
using System.Text;
using Aspose.Words.NS032;
using Aspose.Words.NS034;
using Aspose.Words.NS045;

namespace Aspose.Words.NS062
{
	// Token: 0x020004C5 RID: 1221
	internal class c00053c : c000367
	{
		// Token: 0x06002C6B RID: 11371 RVA: 0x000FD818 File Offset: 0x000FBA18
		internal c00053c(c0000de part, bool isPrettyFormat) : base(part.p0000a4, new UTF8Encoding(false), isPrettyFormat)
		{
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x000FD830 File Offset: 0x000FBA30
		internal void m000ded()
		{
			base.m000706("office:document-content");
			this.m000df2();
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x000FD844 File Offset: 0x000FBA44
		internal void m000dee()
		{
			base.m000706("office:document-styles");
			this.m000df2();
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x000FD858 File Offset: 0x000FBA58
		internal void m000def()
		{
			base.m000706("office:document-meta");
			this.m000df3();
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x000FD86C File Offset: 0x000FBA6C
		internal void m000df0()
		{
			base.m000706("office:document-settings");
			this.m000df4();
			base.m000710("xmlns:config", "urn:oasis:names:tc:opendocument:xmlns:config:1.0");
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x000FD890 File Offset: 0x000FBA90
		internal void m000df1()
		{
			base.m000706("manifest:manifest");
			base.m000710("xmlns:manifest", "urn:oasis:names:tc:opendocument:xmlns:manifest:1.0");
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x000FD8B0 File Offset: 0x000FBAB0
		private void m000df2()
		{
			this.m000df3();
			base.m000710("xmlns:style", "urn:oasis:names:tc:opendocument:xmlns:style:1.0");
			base.m000710("xmlns:text", "urn:oasis:names:tc:opendocument:xmlns:text:1.0");
			base.m000710("xmlns:table", "urn:oasis:names:tc:opendocument:xmlns:table:1.0");
			base.m000710("xmlns:draw", "urn:oasis:names:tc:opendocument:xmlns:drawing:1.0");
			base.m000710("xmlns:fo", "urn:oasis:names:tc:opendocument:xmlns:xsl-fo-compatible:1.0");
			base.m000710("xmlns:number", "urn:oasis:names:tc:opendocument:xmlns:datastyle:1.0");
			base.m000710("xmlns:svg", "urn:oasis:names:tc:opendocument:xmlns:svg-compatible:1.0");
			base.m000710("xmlns:chart", "urn:oasis:names:tc:opendocument:xmlns:chart:1.0");
			base.m000710("xmlns:dr3d", "urn:oasis:names:tc:opendocument:xmlns:dr3d:1.0");
			base.m000710("xmlns:math", "http://www.w3.org/1998/Math/MathML");
			base.m000710("xmlns:form", "urn:oasis:names:tc:opendocument:xmlns:form:1.0");
			base.m000710("xmlns:script", "urn:oasis:names:tc:opendocument:xmlns:script:1.0");
			base.m000710("xmlns:ooow", "http://openoffice.org/2004/writer");
			base.m000710("xmlns:oooc", "http://openoffice.org/2004/calc");
			base.m000710("xmlns:dom", "http://www.w3.org/2001/xml-events");
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x000FD9B4 File Offset: 0x000FBBB4
		private void m000df3()
		{
			this.m000df4();
			base.m000710("xmlns:dc", "http://purl.org/dc/elements/1.1/");
			base.m000710("xmlns:meta", "urn:oasis:names:tc:opendocument:xmlns:meta:1.0");
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x000FD9DC File Offset: 0x000FBBDC
		private void m000df4()
		{
			base.m000710("office:version", "1.1");
			base.m000710("xmlns:office", "urn:oasis:names:tc:opendocument:xmlns:office:1.0");
			base.m000710("xmlns:xlink", "http://www.w3.org/1999/xlink");
			base.m000710("xmlns:ooo", "http://openoffice.org/2004/office");
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x000FDA2C File Offset: 0x000FBC2C
		internal void m000df5(string p0)
		{
			base.m00070b(string.Format("<{0} ", p0));
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x000FDA40 File Offset: 0x000FBC40
		internal void m000df6(string p0)
		{
			base.m00070b(string.Format("</{0}>", p0));
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x000FDA54 File Offset: 0x000FBC54
		internal void m000df7(string p0, string p1)
		{
			if (p1 != null)
			{
				base.m00070f(string.Format("{0}=\"{1}\" ", p0, p1.Replace("\"", "")));
			}
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x000FDA7C File Offset: 0x000FBC7C
		internal void m000df8(string p0, string p1)
		{
			this.m000df7(p0, p1);
			base.m00070b(">");
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x000FDA94 File Offset: 0x000FBC94
		internal void m000df9(string p0)
		{
			string text = c000158.m00042a(p0);
			string text2 = c000158.m00042b(p0);
			base.m000a3a("style:name", text);
			if (text2 != text)
			{
				base.m000a3a("style:display-name", text2);
			}
		}
	}
}
