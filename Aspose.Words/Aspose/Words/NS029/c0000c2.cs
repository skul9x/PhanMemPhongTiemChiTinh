using System;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS028;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x020002F7 RID: 759
	internal class c0000c2
	{
		// Token: 0x06001AF7 RID: 6903 RVA: 0x000819C0 File Offset: 0x0007FBC0
		private c0000c2()
		{
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x000819C8 File Offset: 0x0007FBC8
		internal static void m00001a(c000066 p0, c0004c1 p1, ref int p2)
		{
			c0004c6 p0000a = p1.p0000a5;
			p0.SetAttr(4999, 0);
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
					p0.SetAttr(4360, !p0000a.m000c94());
					continue;
				case "trHeight":
					c0000c2.m0001f3(p0, p0000a);
					continue;
				case "tblHeader":
					p0.SetAttr(4040, p0000a.m000c94());
					continue;
				case "tblCellSpacing":
					p0.SetAttr(4290, p0000a.m000c98());
					continue;
				case "jc":
					p0.SetAttr(4010, c0000bd.m0001e2(p0000a.m000c92()));
					continue;
				case "annotation":
					c0000d2.m00001a(p1);
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x00081BB8 File Offset: 0x0007FDB8
		private static void m0001f3(c000066 p0, c0004c6 p1)
		{
			bool flag = false;
			bool flag2 = false;
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "h-rule"))
					{
						if (p0001e == "val")
						{
							p0.p0000b3 = c000239.m00076c(p1.p000158);
							flag2 = true;
						}
					}
					else
					{
						p0.p000674 = c0000bd.m0001e0(p1.p000158);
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
