using System;
using System.Collections;
using Aspose.Words.NS019;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x0200033A RID: 826
	internal class c000118
	{
		// Token: 0x06001CC9 RID: 7369 RVA: 0x00097500 File Offset: 0x00095700
		internal static void m000385(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("sdt"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "sdtContent")
					{
						c0000fb.m0001ea(p0);
						continue;
					}
					if (p0001e == "sdtPr")
					{
						p0000a.m00087d();
						continue;
					}
					if (p0001e == "sdtEndPr")
					{
						p0000a.m00087d();
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x00097574 File Offset: 0x00095774
		internal static void m000386(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("sdt"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "sdtContent")
					{
						c000119.m0001ea(p0);
						continue;
					}
					if (p0001e == "sdtPr")
					{
						p0000a.m00087d();
						continue;
					}
					if (p0001e == "sdtEndPr")
					{
						p0000a.m00087d();
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x000975E8 File Offset: 0x000957E8
		internal static void m000387(c0004c1 p0, c000066 p1, ArrayList p2)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("sdt"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "sdtContent")
					{
						c000115.m0001ea(p0, p1, p2);
						continue;
					}
					if (p0001e == "sdtPr")
					{
						p0000a.m00087d();
						continue;
					}
					if (p0001e == "sdtEndPr")
					{
						p0000a.m00087d();
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x00097660 File Offset: 0x00095860
		internal static void m000388(c0004c1 p0, c000066 p1, ref int p2)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("sdt"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "sdtContent")
					{
						c000106.m0001ea(p0, p1, ref p2);
						continue;
					}
					if (p0001e == "sdtPr")
					{
						p0000a.m00087d();
						continue;
					}
					if (p0001e == "sdtEndPr")
					{
						p0000a.m00087d();
						continue;
					}
				}
				p0000a.m00087d();
			}
		}
	}
}
