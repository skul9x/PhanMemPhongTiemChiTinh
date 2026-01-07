using System;
using Aspose.Words.Properties;

namespace Aspose.Words.NS017
{
	// Token: 0x0200026E RID: 622
	internal class c0002b5
	{
		// Token: 0x060014FA RID: 5370 RVA: 0x0005A668 File Offset: 0x00058868
		private c0002b5()
		{
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x0005A670 File Offset: 0x00058870
		internal static void m000006(c00006d p0)
		{
			c00005f c00005f = p0.m000de7("/docProps/app.xml", "application/vnd.openxmlformats-officedocument.extended-properties+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties");
			c00005f.m000706("Properties");
			c00005f.m000710("xmlns", "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties");
			c00005f.m000710("xmlns:vt", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
			Document p00001f = p0.p00001f;
			BuiltInDocumentProperties builtInDocumentProperties = p00001f.BuiltInDocumentProperties;
			c00005f.m00070e("Template", builtInDocumentProperties.Template);
			if ((int)builtInDocumentProperties.TotalEditingTime > 0)
			{
				c00005f.m00070d("TotalTime", (int)builtInDocumentProperties.TotalEditingTime);
			}
			else
			{
				c00005f.m00070d("TotalTime", 0);
			}
			c00005f.m00070d("Pages", builtInDocumentProperties.Pages);
			c00005f.m00070d("Words", builtInDocumentProperties.Words);
			c00005f.m00070d("Characters", builtInDocumentProperties.Characters);
			c00005f.m00070d("Application", "Microsoft Office Word");
			c00005f.m00070d("DocSecurity", (int)builtInDocumentProperties.Security);
			c00005f.m00070d("Lines", builtInDocumentProperties.Lines);
			c00005f.m00070d("Paragraphs", builtInDocumentProperties.Paragraphs);
			c00005f.m00070d("ScaleCrop", "false");
			c0002b5.m0008b8(c00005f, builtInDocumentProperties.HeadingPairs);
			c0002b5.m0008b9(c00005f, builtInDocumentProperties.TitlesOfParts);
			c00005f.m00070e("Manager", builtInDocumentProperties.Manager);
			c00005f.m00070d("Company", builtInDocumentProperties.Company);
			c00005f.m00070d("LinksUpToDate", "false");
			c00005f.m00070d("CharactersWithSpaces", builtInDocumentProperties.CharactersWithSpaces);
			c00005f.m00070d("SharedDoc", "false");
			c00005f.m00070d("HyperlinksChanged", "false");
			c00005f.m00070d("AppVersion", "12.0000");
			c00005f.m000707();
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x0005A820 File Offset: 0x00058A20
		private static void m0008b8(c00005f p0, object[] p1)
		{
			if (p1.Length == 0)
			{
				return;
			}
			p0.m000708("HeadingPairs");
			p0.m000708("vt:vector");
			p0.m000a3a("size", p1.Length);
			p0.m000a3a("baseType", "variant");
			foreach (object obj in p1)
			{
				p0.m000708("vt:variant");
				if (obj is string)
				{
					p0.m00070d("vt:lpstr", (string)obj);
				}
				else
				{
					if (!(obj is int))
					{
						throw new Exception(string.Intern("Unexpected value type in heading pairs."));
					}
					p0.m00070d("vt:i4", (int)obj);
				}
				p0.m000709();
			}
			p0.m000709();
			p0.m000709();
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x0005A8E0 File Offset: 0x00058AE0
		private static void m0008b9(c00005f p0, string[] p1)
		{
			if (p1.Length == 0)
			{
				return;
			}
			p0.m000708("TitlesOfParts");
			p0.m000708("vt:vector");
			p0.m000a3a("size", p1.Length);
			p0.m000a3a("baseType", "lpstr");
			foreach (string p2 in p1)
			{
				p0.m00070d("vt:lpstr", p2);
			}
			p0.m000709();
			p0.m000709();
		}
	}
}
