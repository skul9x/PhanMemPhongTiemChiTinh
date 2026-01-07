using System;
using Aspose.Words.Lists;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x0200020A RID: 522
	internal class c00011e
	{
		// Token: 0x06001272 RID: 4722 RVA: 0x00048D54 File Offset: 0x00046F54
		private c00011e()
		{
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x00048D5C File Offset: 0x00046F5C
		internal static void m00001a(c0000d6 p0, ListLevel p1)
		{
			c0000dc p00008b = p0.p00008b;
			string p2 = "0cm";
			string p3 = "0cm";
			string p4 = "0cm";
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "space-before"))
					{
						if (!(p0001e == "min-label-width"))
						{
							if (!(p0001e == "min-label-distance"))
							{
								if (p0001e == "text-align")
								{
									p1.Alignment = c000159.m000457(p00008b.p000158);
								}
							}
							else
							{
								p4 = p00008b.p000158;
							}
						}
						else
						{
							p3 = p00008b.p000158;
						}
					}
					else
					{
						p2 = p00008b.p000158;
					}
				}
			}
			if (p1.Alignment == ListLevelAlignment.Right)
			{
				p1.p00017d.p0005d3 = c000158.m000404(p3);
				p1.p00017d.p0005d4 = c000158.m000404(p3) - c000158.m000404(p4) - p1.p00017d.p0005d3;
				return;
			}
			p1.p00017d.p0005d3 = c000158.m000404(p3) + c000158.m000404(p2);
			p1.p00017d.p0005d4 = c000158.m000404(p2) - p1.p00017d.p0005d3;
		}
	}
}
