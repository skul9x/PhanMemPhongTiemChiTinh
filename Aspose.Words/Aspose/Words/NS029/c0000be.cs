using System;
using System.Collections;
using Aspose.Words.NS019;
using Aspose.Words.NS054;
using Aspose.Words.Tables;

namespace Aspose.Words.NS029
{
	// Token: 0x020002F3 RID: 755
	internal class c0000be
	{
		// Token: 0x06001AE6 RID: 6886 RVA: 0x00080DC4 File Offset: 0x0007EFC4
		private c0000be()
		{
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x00080DCC File Offset: 0x0007EFCC
		internal static void m00001a(c0004c1 p0, c000066 p1, ArrayList p2)
		{
			c000066 c = (c000066)p1.Clone();
			Row row = new Row(p0.p00001f, c);
			p0.m000abb(row);
			int num = 0;
			c0000be.m0001ea(p0, c, ref num);
			c.p0006b0 = num + c000066.m0013f8(c, row.FirstCell.p000180);
			p0.m000abd(NodeType.Row);
			c0004c3.m000c8d(row, p2);
		}

		// Token: 0x06001AE8 RID: 6888 RVA: 0x00080E2C File Offset: 0x0007F02C
		private static void m0001ea(c0004c1 p0, c000066 p1, ref int p2)
		{
			c0004c6 p0000a = p0.p0000a5;
			p0000a.m000880();
			string p0001e = p0000a.p0001e3;
			while (p0000a.m000238(p0001e))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null)
				{
					if (p0001e2 == "tblPrEx")
					{
						c0000bf.m0001ed(p1, p0);
						continue;
					}
					if (p0001e2 == "trPr")
					{
						c0000c2.m00001a(p1, p0, ref p2);
						continue;
					}
					if (p0001e2 == "tc")
					{
						c0000c6.m00001a(p0);
						continue;
					}
					if (p0001e2 == "annotation")
					{
						c0000d2.m00001a(p0);
						continue;
					}
				}
				c0000be.m0001ea(p0, p1, ref p2);
			}
		}
	}
}
