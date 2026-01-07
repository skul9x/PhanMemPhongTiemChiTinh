using System;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x020002FD RID: 765
	internal class c0000cf
	{
		// Token: 0x06001B11 RID: 6929 RVA: 0x00083150 File Offset: 0x00081350
		private c0000cf()
		{
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x00083158 File Offset: 0x00081358
		internal static bool m00001a(c0004c1 p0)
		{
			bool result = false;
			Paragraph paragraph = new Paragraph(p0.p00001f);
			p0.m000abb(paragraph);
			p0.m000eb1();
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("p"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "pPr")
					{
						result = c0004bf.m00001a(p0, paragraph.p00017d, paragraph.p000642, false);
						continue;
					}
					if (p0001e == "listPr")
					{
						c0004bf.m000c8b(p0000a, paragraph.p00017d);
						continue;
					}
				}
				c0000d0.m000238(p0);
			}
			p0.m000abd(NodeType.Paragraph);
			return result;
		}
	}
}
