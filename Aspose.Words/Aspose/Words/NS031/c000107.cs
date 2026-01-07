using System;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS030;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x0200032D RID: 813
	internal class c000107
	{
		// Token: 0x06001C81 RID: 7297 RVA: 0x000938C0 File Offset: 0x00091AC0
		private c000107()
		{
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x000938C8 File Offset: 0x00091AC8
		internal static void m00001a(c0004c1 p0, c000066 p1, ref int p2)
		{
			c0004c6 p0000a = p0.p0000a5;
			p1.SetAttr(4999, 0);
			while (p0000a.m000238("trPr"))
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "cnfStyle":
					p0000a.m00087d();
					continue;
				case "divId":
					p0000a.m00087d();
					continue;
				case "wBefore":
					p2 = p0000a.m000c98();
					continue;
				case "gridBefore":
				case "gridAfter":
				case "wAfter":
					p0000a.m00087d();
					continue;
				case "cantSplit":
					p1.SetAttr(4360, !p0000a.m000c94());
					continue;
				case "trHeight":
					c000107.m0001f3(p1, p0000a);
					continue;
				case "tblHeader":
					p1.SetAttr(4040, p0000a.m000c94());
					continue;
				case "tblCellSpacing":
					p1.SetAttr(4290, p0000a.m000c98());
					continue;
				case "jc":
					p1.SetAttr(4010, c00010e.m00036a(p0000a.m000c92()));
					continue;
				case "trPrChange":
					c0000fa.m000331(p0, p1);
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x00093ABC File Offset: 0x00091CBC
		private static void m0001f3(c000066 p0, c0004c6 p1)
		{
			bool flag = false;
			bool flag2 = false;
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "hRule"))
					{
						if (p0001e == "val")
						{
							p0.p0000b3 = c000239.m00076c(p1.p000158);
							flag2 = true;
						}
					}
					else
					{
						p0.p000674 = c00010e.m000368(p1.p000158);
						flag = true;
					}
				}
			}
			if (flag2 && !flag)
			{
				p0.p000674 = HeightRule.AtLeast;
			}
		}
	}
}
