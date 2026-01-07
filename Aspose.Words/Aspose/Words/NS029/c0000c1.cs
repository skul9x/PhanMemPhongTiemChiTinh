using System;
using System.Collections;
using Aspose.Words.NS019;
using Aspose.Words.NS054;
using Aspose.Words.Tables;

namespace Aspose.Words.NS029
{
	// Token: 0x020002F6 RID: 758
	internal class c0000c1
	{
		// Token: 0x06001AF3 RID: 6899 RVA: 0x00081884 File Offset: 0x0007FA84
		private c0000c1()
		{
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x0008188C File Offset: 0x0007FA8C
		internal static void m00001a(c0004c1 p0)
		{
			p0.m000abb(new Table(p0.p00001f));
			c000066 p = new c000066();
			c0000c1.m0001ea(p0, p, new ArrayList());
			p0.m000abd(NodeType.Table);
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x000818C4 File Offset: 0x0007FAC4
		internal static void m0001ea(c0004c1 p0, c000066 p1, ArrayList p2)
		{
			c0004c6 p0000a = p0.p0000a5;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null)
				{
					if (p0001e2 == "tblPr")
					{
						c0000bf.m0001eb(p1, p0);
						continue;
					}
					if (p0001e2 == "tblGrid")
					{
						p2 = c0000c1.m0001f2(p0000a);
						continue;
					}
					if (p0001e2 == "tr")
					{
						c0000be.m00001a(p0, p1, p2);
						continue;
					}
					if (p0001e2 == "annotation")
					{
						c0000d2.m00001a(p0);
						continue;
					}
				}
				c0000c1.m0001ea(p0, p1, p2);
			}
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x00081964 File Offset: 0x0007FB64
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
