using System;
using Aspose.Words.NS013;
using Aspose.Words.NS037;
using Aspose.Words.Properties;

namespace Aspose.Words.NS031
{
	// Token: 0x0200031E RID: 798
	internal class c0000e8
	{
		// Token: 0x06001C24 RID: 7204 RVA: 0x00090214 File Offset: 0x0008E414
		private c0000e8()
		{
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x0009021C File Offset: 0x0008E41C
		internal static void m00001a(c0000e9 p0)
		{
			c000109 c = p0.m0002a8("http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties");
			if (c == null)
			{
				return;
			}
			BuiltInDocumentProperties builtInDocumentProperties = p0.p00001f.BuiltInDocumentProperties;
			while (c.m000238("Properties"))
			{
				string p0001e;
				switch (p0001e = c.p0001e3)
				{
				case "Template":
					builtInDocumentProperties.Template = c.m000545();
					continue;
				case "TotalTime":
					builtInDocumentProperties.TotalEditingTime = (double)c000239.m00076c(c.m000545());
					continue;
				case "Pages":
					builtInDocumentProperties.Pages = c000239.m00076c(c.m000545());
					continue;
				case "Words":
					builtInDocumentProperties.Words = c000239.m00076c(c.m000545());
					continue;
				case "Characters":
					builtInDocumentProperties.Characters = c000239.m00076c(c.m000545());
					continue;
				case "Application":
					builtInDocumentProperties.NameOfApplication = c.m000545();
					continue;
				case "DocSecurity":
					builtInDocumentProperties.Security = (DocumentSecurity)c000239.m00076c(c.m000545());
					continue;
				case "Lines":
					builtInDocumentProperties.Lines = c000239.m00076c(c.m000545());
					continue;
				case "Paragraphs":
					builtInDocumentProperties.Paragraphs = c000239.m00076c(c.m000545());
					continue;
				case "ScaleCrop":
				case "LinksUpToDate":
				case "SharedDoc":
				case "HLinks":
				case "HyperlinksChanged":
					continue;
				case "HeadingPairs":
					builtInDocumentProperties.HeadingPairs = c0000e8.m0002a3(c);
					continue;
				case "TitlesOfParts":
					builtInDocumentProperties.TitlesOfParts = c0000e8.m0002a4(c);
					continue;
				case "Manager":
					builtInDocumentProperties.Manager = c.m000545();
					continue;
				case "Company":
					builtInDocumentProperties.Company = c.m000545();
					continue;
				case "CharactersWithSpaces":
					builtInDocumentProperties.CharactersWithSpaces = c000239.m00076c(c.m000545());
					continue;
				case "AppVersion":
					builtInDocumentProperties.Version = c0001b6.m0005fe(c.m000545());
					continue;
				}
				c.m00087d();
			}
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x0009050C File Offset: 0x0008E70C
		private static object[] m0002a3(c000109 p0)
		{
			while (p0.m000238("HeadingPairs"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null && p0001e == "vector")
				{
					return c0000e8.m0002a5(p0);
				}
			}
			return new object[0];
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x0009054C File Offset: 0x0008E74C
		private static string[] m0002a4(c000109 p0)
		{
			while (p0.m000238("TitlesOfParts"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null && p0001e == "vector")
				{
					object[] array = c0000e8.m0002a5(p0);
					string[] array2 = new string[array.Length];
					array.CopyTo(array2, 0);
					return array2;
				}
			}
			return new string[0];
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x000905A0 File Offset: 0x0008E7A0
		private static object[] m0002a5(c000109 p0)
		{
			int num = 0;
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "size"))
					{
						if (!(p0001e == "baseType"))
						{
						}
					}
					else
					{
						num = c000239.m00076c(p0.p000158);
					}
				}
			}
			object[] array = new object[num];
			int num2 = 0;
			while (p0.m00087c("vector", true))
			{
				string p0001e2;
				if ((p0001e2 = p0.p0001e3) != null)
				{
					if (!(p0001e2 == "variant"))
					{
						if (p0001e2 == "lpstr")
						{
							array[num2] = p0.m000545();
							num2++;
						}
					}
					else
					{
						array[num2] = c0000e8.m0002a6(p0);
						num2++;
					}
				}
			}
			return array;
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x0009064C File Offset: 0x0008E84C
		private static object m0002a6(c000109 p0)
		{
			while (p0.m000238("variant"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (p0001e == "lpstr")
					{
						return p0.m000545();
					}
					if (p0001e == "i4")
					{
						return c000239.m00076c(p0.m000545());
					}
				}
			}
			return null;
		}
	}
}
