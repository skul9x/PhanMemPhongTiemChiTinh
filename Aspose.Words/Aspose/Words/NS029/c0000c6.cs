using System;
using Aspose.Words.NS054;
using Aspose.Words.Tables;

namespace Aspose.Words.NS029
{
	// Token: 0x020002FA RID: 762
	internal class c0000c6
	{
		// Token: 0x06001B09 RID: 6921 RVA: 0x00082A88 File Offset: 0x00080C88
		private c0000c6()
		{
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x00082A90 File Offset: 0x00080C90
		internal static void m00001a(c0004c1 p0)
		{
			Cell cell = new Cell(p0.p00001f);
			p0.m000abb(cell);
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("tc"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "tcPr")
					{
						c0000c7.m00001a(p0, cell.p000180);
						continue;
					}
					if (p0001e == "tcW")
					{
						cell.p000180.SetAttr(3020, p0000a.m000c99());
						continue;
					}
				}
				c0000d1.m000238(p0);
			}
			p0.m000abd(NodeType.Cell);
		}
	}
}
