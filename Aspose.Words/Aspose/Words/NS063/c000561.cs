using System;
using System.Collections;
using Aspose.Words.NS016;

namespace Aspose.Words.NS063
{
	// Token: 0x020004EA RID: 1258
	internal class c000561 : c00055f
	{
		// Token: 0x06002D82 RID: 11650 RVA: 0x00107E44 File Offset: 0x00106044
		internal c000561(string documentBaseName, Document srcDoc, ArrayList subsidaryParts) : base(c00055f.m000e94(documentBaseName), documentBaseName, srcDoc)
		{
			this.f0019e1 = subsidaryParts;
		}

		// Token: 0x06002D83 RID: 11651 RVA: 0x00107E5C File Offset: 0x0010605C
		internal void m000e97()
		{
			base.p000185.WriteStartDocument();
			base.m000708("package");
			base.m000710("xmlns", "http://www.idpf.org/2007/opf");
			base.m000710("version", "2.0");
			base.m000710("unique-identifier", "uid");
			base.m000708("metadata");
			base.m000710("xmlns:opf", "http://www.idpf.org/2007/opf");
			base.m000710("xmlns:dc", "http://purl.org/dc/elements/1.1/");
			base.m00070e("dc:title", c00055f.m000e92(base.p0001d6.BuiltInDocumentProperties.Title));
			base.m000e90("dc:creator", "opf:role", "aut", base.p0001d6.BuiltInDocumentProperties.Author);
			base.m00070e("dc:publisher", base.p0001d6.BuiltInDocumentProperties.Company);
			base.m000e90("dc:date", "opf:event", "creation", c000561.m000e98(base.p0001d6.BuiltInDocumentProperties.CreatedTime));
			base.m000e90("dc:date", "opf:event", "modification", c000561.m000e98(base.p0001d6.BuiltInDocumentProperties.LastSavedTime));
			if (base.p0001d6.SaveOptions.p000334)
			{
				base.m000e90("dc:date", "opf:event", "publication", c000561.m000e98(DateTime.Now.ToUniversalTime()));
			}
			base.m00070e("dc:subject", base.p0001d6.BuiltInDocumentProperties.Subject);
			base.m00070e("dc:description", base.p0001d6.BuiltInDocumentProperties.Comments);
			base.m000e90("dc:identifier", "id", "uid", "Aspose");
			base.m00070e("dc:language", base.m000e93());
			if (base.p0001d6.SaveOptions.p000333)
			{
				base.m000e91("generator", "Aspose.Words for .NET 6.5.0.0");
			}
			base.m00070a();
			base.m000708("manifest");
			this.m000e99("book", c00055f.m000e95(this.f0019e5, true), "application/xhtml+xml");
			this.m000e99("ncx", c00055f.m000e96(this.f0019e5, true), "application/x-dtbncx+xml");
			if (this.f0019e1 != null)
			{
				foreach (object obj in this.f0019e1)
				{
					c00021b c00021b = (c00021b)obj;
					this.m000e99(c00021b.p000184, c00021b.p000184, c00021b.p00016a);
				}
			}
			base.m00070a();
			base.m000708("spine");
			base.m000710("toc", "ncx");
			base.m000708("itemref");
			base.m000710("idref", "book");
			base.m000709();
			base.m00070a();
			base.m000707();
		}

		// Token: 0x06002D84 RID: 11652 RVA: 0x00108148 File Offset: 0x00106348
		private static string m000e98(DateTime p0)
		{
			return p0.ToString("yyyy-MM-dd");
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x00108158 File Offset: 0x00106358
		private void m000e99(string p0, string p1, string p2)
		{
			base.m000708("item");
			base.m000710("id", p0);
			base.m000710("href", p1);
			base.m000710("media-type", p2);
			base.m000709();
		}

		// Token: 0x040024DD RID: 9437
		private readonly ArrayList f0019e1;
	}
}
