using System;
using System.Collections;
using Aspose.Words.NS019;
using Aspose.Words.NS037;
using Aspose.Words.NS054;
using Aspose.Words.Tables;

namespace Aspose.Words.NS031
{
	// Token: 0x0200032C RID: 812
	internal class c000106
	{
		// Token: 0x06001C7E RID: 7294 RVA: 0x00093708 File Offset: 0x00091908
		private c000106()
		{
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x00093710 File Offset: 0x00091910
		internal static void m00001a(c0004c1 p0, c000066 p1, ArrayList p2)
		{
			c000066 c = (c000066)p1.Clone();
			Row row = new Row(p0.p00001f, c);
			p0.m000abb(row);
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "rsidTr")
				{
					c.SetAttr(4400, c0001b6.m0005f6(p0000a.p000158));
				}
			}
			int num = 0;
			c000106.m0001ea(p0, c, ref num);
			c.p0006b0 = num + c000066.m0013f8(c, row.FirstCell.p000180);
			p0.m000abd(NodeType.Row);
			c0004c3.m000c8d(row, p2);
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x000937B4 File Offset: 0x000919B4
		internal static void m0001ea(c0004c1 p0, c000066 p1, ref int p2)
		{
			c0004c6 p0000a = p0.p0000a5;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "tblPrEx":
					c000116.m0001ed(p0, p1);
					continue;
				case "trPr":
					c000107.m00001a(p0, p1, ref p2);
					continue;
				case "tc":
					c000105.m00001a(p0);
					continue;
				case "bookmarkStart":
					c0000f9.m000329(p0);
					continue;
				case "bookmarkEnd":
					c0000f9.m00032a(p0);
					continue;
				case "sdt":
					c000118.m000388(p0, p1, ref p2);
					continue;
				}
				c000106.m0001ea(p0, p1, ref p2);
			}
		}
	}
}
