using System;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000339 RID: 825
	internal class c000117
	{
		// Token: 0x06001CC6 RID: 7366 RVA: 0x00097390 File Offset: 0x00095590
		private c000117()
		{
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x00097398 File Offset: 0x00095598
		internal static bool m00001a(c0004c1 p0)
		{
			bool result = false;
			Paragraph paragraph = new Paragraph(p0.p00001f);
			p0.m000abb(paragraph);
			p0.m000eb1();
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && !(p0001e == "rsidDel"))
				{
					if (!(p0001e == "rsidP"))
					{
						if (!(p0001e == "rsidR"))
						{
							if (!(p0001e == "rsidRDefault"))
							{
								if (p0001e == "rsidRPr")
								{
									paragraph.p000642.SetAttr(30, c0001b6.m0005f6(p0000a.p000158));
								}
							}
							else
							{
								p0000a.p000357 = c0001b6.m0005f6(p0000a.p000158);
							}
						}
						else
						{
							paragraph.p000642.SetAttr(40, c0001b6.m0005f6(p0000a.p000158));
						}
					}
					else
					{
						paragraph.p00017d.SetAttr(1580, c0001b6.m0005f6(p0000a.p000158));
					}
				}
			}
			p0000a.m000880();
			while (p0000a.m000238("p"))
			{
				string p0001e2;
				if ((p0001e2 = p0000a.p0001e3) != null && p0001e2 == "pPr")
				{
					result = c0004bf.m00001a(p0, paragraph.p00017d, paragraph.p000642, true);
				}
				else
				{
					c0000fb.m000238(p0);
				}
			}
			p0000a.p000357 = 0;
			p0.m000abd(NodeType.Paragraph);
			return result;
		}
	}
}
