using System;
using Aspose.Words.NS013;
using Aspose.Words.Tables;

namespace Aspose.Words.NS015
{
	// Token: 0x02000221 RID: 545
	internal class c000135
	{
		// Token: 0x060012D7 RID: 4823 RVA: 0x0004C51C File Offset: 0x0004A71C
		private c000135()
		{
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0004C524 File Offset: 0x0004A724
		internal static void m00001a(c0000d6 p0, c000160 p1, c000147 p2, bool p3)
		{
			if (p3 && p2.Count > 0 && p2.get_p000013(p2.Count - 1).p0000b7 == CellMerge.Previous)
			{
				return;
			}
			c000145 c = new c000145();
			c.p000036 = new Cell(p0.p00001f);
			p0.p00008f = null;
			c000135.m0003b4(p0, c);
			if (!c0001c3.m00064e(p0.p00008f))
			{
				p0.p00008f = p2.p0000bc;
			}
			c000168 c2 = (c000168)p0.p00008c.get_p000013(p0.p00008f, "table-cell", p0.p000091, true);
			if (c2 != null && c2.p000180 != null)
			{
				c2.p000180.m0006ef(c.p000036.p000180);
			}
			c000135.m0003b5(p0, c2, c.p000036, p1);
			p2.Add(c);
			c000135.m0003b3(p1, p2, c);
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x0004C5F4 File Offset: 0x0004A7F4
		private static void m0003b3(c000160 p0, c000147 p1, c000145 p2)
		{
			int num = 1;
			while (num < p2.p0000b5 && p1.Count < p0.p0000e0.Count)
			{
				p1.Add(new c000145
				{
					p0000b7 = CellMerge.Previous,
					p0000b8 = p2.p0000b8,
					p0000b5 = p2.p0000b5,
					p0000b6 = p2.p0000b6
				});
				num++;
			}
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0004C660 File Offset: 0x0004A860
		private static void m0003b4(c0000d6 p0, c000145 p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "style-name"))
					{
						if (!(p0001e == "number-columns-spanned"))
						{
							if (p0001e == "number-rows-spanned")
							{
								p1.p0000b6 = int.Parse(p00008b.p000158);
							}
						}
						else
						{
							p1.p0000b5 = int.Parse(p00008b.p000158);
						}
					}
					else
					{
						p0.p00008f = p00008b.p000158;
					}
				}
			}
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x0004C6E8 File Offset: 0x0004A8E8
		internal static void m0003b5(c0000d6 p0, c000168 p1, Cell p2, c000160 p3)
		{
			c0000dc p00008b = p0.p00008b;
			p00008b.m000880();
			c00013d.m00001a(p0, p00008b.p0001e3, p2, p3);
		}
	}
}
