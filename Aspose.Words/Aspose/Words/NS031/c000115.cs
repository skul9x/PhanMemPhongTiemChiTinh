using System;
using System.Collections;
using Aspose.Words.NS019;
using Aspose.Words.NS054;
using Aspose.Words.Tables;

namespace Aspose.Words.NS031
{
	// Token: 0x02000337 RID: 823
	internal class c000115
	{
		// Token: 0x06001CBA RID: 7354 RVA: 0x000969E8 File Offset: 0x00094BE8
		private c000115()
		{
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x000969F0 File Offset: 0x00094BF0
		internal static void m00001a(c0004c1 p0)
		{
			p0.m000abb(new Table(p0.p00001f));
			c000066 p = new c000066();
			c000115.m0001ea(p0, p, new ArrayList());
			p0.m000abd(NodeType.Table);
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x00096A28 File Offset: 0x00094C28
		internal static void m0001ea(c0004c1 p0, c000066 p1, ArrayList p2)
		{
			c0004c6 p0000a = p0.p0000a5;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "tblPr":
					c000116.m0001eb(p0, p1);
					continue;
				case "tblGrid":
					p2 = c000115.m0001f2(p0000a);
					continue;
				case "tr":
					c000106.m00001a(p0, p1, p2);
					continue;
				case "bookmarkStart":
					c0000f9.m000329(p0);
					continue;
				case "bookmarkEnd":
					c0000f9.m00032a(p0);
					continue;
				case "sdt":
					c000118.m000387(p0, p1, p2);
					continue;
				}
				c000115.m0001ea(p0, p1, p2);
			}
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x00096B38 File Offset: 0x00094D38
		private static ArrayList m0001f2(c0004c6 p0)
		{
			ArrayList arrayList = new ArrayList();
			while (p0.m000238("tblGrid"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null && p0001e == "gridCol")
				{
					int p0004a = p0.m000c99().p0004a5;
					arrayList.Add(p0004a);
				}
				else
				{
					p0.m00087d();
				}
			}
			return arrayList;
		}
	}
}
