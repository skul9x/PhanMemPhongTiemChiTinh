using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS040
{
	// Token: 0x0200039F RID: 927
	internal class c0002b6
	{
		// Token: 0x06002101 RID: 8449 RVA: 0x000AEBC0 File Offset: 0x000ACDC0
		private c0002b6()
		{
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x000AEBC8 File Offset: 0x000ACDC8
		public static void m000006(c00021c p0, string p1, string p2, string p3, string p4, string p5, string p6, string p7, DateTime p8, DateTime p9, DateTime p10, string p11)
		{
			p0.m000706("cp:coreProperties");
			p0.m000710("xmlns:cp", "http://schemas.openxmlformats.org/package/2006/metadata/core-properties");
			p0.m000710("xmlns:dc", "http://purl.org/dc/elements/1.1/");
			p0.m000710("xmlns:dcterms", "http://purl.org/dc/terms/");
			p0.m000710("xmlns:dcmitype", "http://purl.org/dc/dcmitype/");
			p0.m000710("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
			p0.m00070e("dc:title", p1);
			p0.m00070e("dc:subject", p2);
			p0.m00070e("dc:creator", p3);
			p0.m00070e("cp:keywords", p4);
			p0.m00070e("dc:description", p5);
			p0.m00070e("cp:lastModifiedBy", p6);
			p0.m00070d("cp:revision", p7);
			p0.m00070e("cp:lastPrinted", p8);
			c0002b6.m0008ba(p0, "created", p9);
			c0002b6.m0008ba(p0, "modified", p10);
			p0.m00070e("cp:category", p11);
			p0.m000707();
		}

		// Token: 0x06002103 RID: 8451 RVA: 0x000AECC4 File Offset: 0x000ACEC4
		private static void m0008ba(c00021c p0, string p1, DateTime p2)
		{
			if (p2.Year > 1)
			{
				p0.m000708("dcterms:" + p1);
				p0.m000710("xsi:type", "dcterms:W3CDTF");
				p0.m00070f(c000239.m000769(p2));
				p0.m000709();
			}
		}
	}
}
