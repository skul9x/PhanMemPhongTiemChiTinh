using System;
using Aspose.Words.NS054;
using Aspose.Words.Tables;

namespace Aspose.Words.NS031
{
	// Token: 0x0200032B RID: 811
	internal class c000105
	{
		// Token: 0x06001C7C RID: 7292 RVA: 0x00093694 File Offset: 0x00091894
		private c000105()
		{
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x0009369C File Offset: 0x0009189C
		internal static void m00001a(c0004c1 p0)
		{
			Cell cell = new Cell(p0.p00001f);
			p0.m000abb(cell);
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("tc"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "tcPr")
				{
					c000103.m00001a(p0, cell.p000180);
				}
				else
				{
					c000119.m000238(p0);
				}
			}
			p0.m000abd(NodeType.Cell);
		}
	}
}
