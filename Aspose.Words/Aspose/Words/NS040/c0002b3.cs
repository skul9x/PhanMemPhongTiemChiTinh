using System;
using System.Collections;
using Aspose.Words.NS013;

namespace Aspose.Words.NS040
{
	// Token: 0x0200039E RID: 926
	internal class c0002b3
	{
		// Token: 0x060020FD RID: 8445 RVA: 0x000AE8A8 File Offset: 0x000ACAA8
		private c0002b3()
		{
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x000AE8B0 File Offset: 0x000ACAB0
		public static void m000006(c0001c8 p0, bool p1)
		{
			c00028d c00028d = new c00028d();
			c00028d c00028d2 = new c00028d();
			foreach (object obj in ((IEnumerable)p0.p000089))
			{
				c0001f2 c0001f = (c0001f2)obj;
				string p00016a;
				switch (p00016a = c0001f.p00016a)
				{
				case "application/vnd.openxmlformats-package.relationships+xml":
					continue;
				case "image/bmp":
				case "image/x-emf":
				case "image/gif":
				case "image/jpeg":
				case "image/x-pcz":
				case "image/png":
				case "image/x-wmf":
					if (!c00028d.Contains(c0001f.p0000a3))
					{
						c00028d.Add(c0001f.p0000a3, c0001f.p00016a);
						continue;
					}
					continue;
				}
				c00028d2.Add(c0001f.p0000a1, c0001f.p00016a);
			}
			c0001f2 c0001f2 = new c0001f2("/[Content_Types].xml", "");
			p0.p000089.m000063(c0001f2);
			c00021c c00021c = new c00021c(c0001f2.p0000a4, p1);
			c00021c.m000706("Types");
			c00021c.m000710("xmlns", "http://schemas.openxmlformats.org/package/2006/content-types");
			foreach (object obj2 in c00028d)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				c0002b3.m0008b6((string)dictionaryEntry.Key, (string)dictionaryEntry.Value, c00021c);
			}
			c0002b3.m0008b6("rels", "application/vnd.openxmlformats-package.relationships+xml", c00021c);
			c0002b3.m0008b6("xml", "application/xml", c00021c);
			foreach (object obj3 in c00028d2)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj3;
				c0002b3.m0008b7((string)dictionaryEntry2.Key, (string)dictionaryEntry2.Value, c00021c);
			}
			c00021c.m000707();
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x000AEB68 File Offset: 0x000ACD68
		private static void m0008b6(string p0, string p1, c00021c p2)
		{
			p2.m000708("Default");
			p2.m000710("Extension", p0);
			p2.m000710("ContentType", p1);
			p2.m000709();
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x000AEB94 File Offset: 0x000ACD94
		private static void m0008b7(string p0, string p1, c00021c p2)
		{
			p2.m000708("Override");
			p2.m000710("PartName", p0);
			p2.m000710("ContentType", p1);
			p2.m000709();
		}
	}
}
