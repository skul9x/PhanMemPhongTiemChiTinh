using System;
using Aspose.Words.NS013;
using Aspose.Words.NS016;
using Aspose.Words.NS045;
using Aspose.Words.Properties;

namespace Aspose.Words.NS017
{
	// Token: 0x02000269 RID: 617
	internal class c0002af
	{
		// Token: 0x060014E5 RID: 5349 RVA: 0x00058534 File Offset: 0x00056734
		private c0002af()
		{
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x0005853C File Offset: 0x0005673C
		internal static void m000006(c00006d p0)
		{
			Document p00001f = p0.p00001f;
			if (!c00015c.m00047d(p00001f.CustomDocumentProperties))
			{
				return;
			}
			c00005f c00005f = p0.m000de7("/docProps/custom.xml", "application/vnd.openxmlformats-officedocument.custom-properties+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties");
			c00005f.m000706("Properties");
			c00005f.m000710("xmlns", "http://schemas.openxmlformats.org/officeDocument/2006/custom-properties");
			c00005f.m000710("xmlns:vt", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
			int num = 2;
			foreach (object obj in p00001f.CustomDocumentProperties)
			{
				DocumentProperty documentProperty = (DocumentProperty)obj;
				if (c00015c.m00047e(documentProperty))
				{
					c00005f.m000708("property");
					c00005f.m000710("fmtid", "{D5CDD505-2E9C-101B-9397-08002B2CF9AE}");
					c00005f.m000710("pid", c000239.m00076b(num));
					c00005f.m000710("name", documentProperty.Name);
					c00005f.m000a3a("linkTarget", documentProperty.p00032c);
					c0002af.m0008b1(documentProperty, c00005f);
					c00005f.m000709();
					num++;
				}
			}
			c00005f.m000707();
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x00058660 File Offset: 0x00056860
		private static void m0008b1(DocumentProperty p0, c000367 p1)
		{
			switch (p0.Type)
			{
			case PropertyType.Boolean:
				p1.m000708("vt:bool");
				p1.m00070f(p0.ToBool() ? "true" : "false");
				p1.m000709();
				return;
			case PropertyType.DateTime:
				p1.m000708("vt:filetime");
				p1.m00070f(c000239.m000769(p0.ToDateTime()));
				p1.m000709();
				return;
			case PropertyType.Double:
				p1.m000708("vt:r8");
				p1.m00070f(c000239.m00076d(p0.ToDouble()));
				p1.m000709();
				return;
			case PropertyType.Number:
				p1.m000708("vt:i4");
				p1.m00070f(c000239.m00076b(p0.ToInt()));
				p1.m000709();
				return;
			case PropertyType.String:
				p1.m000708("vt:lpwstr");
				p1.m00070f(p0.ToString());
				p1.m000709();
				return;
			default:
				throw new Exception(string.Intern("Unexpected property type."));
			}
		}
	}
}
