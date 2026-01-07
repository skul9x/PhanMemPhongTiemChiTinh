using System;

namespace Aspose.Words.NS015
{
	// Token: 0x02000220 RID: 544
	internal class c000134
	{
		// Token: 0x060012D2 RID: 4818 RVA: 0x0004C33C File Offset: 0x0004A53C
		private c000134()
		{
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x0004C344 File Offset: 0x0004A544
		internal static void m00001a(c0000d6 p0, c000146 p1, c000160 p2, bool p3)
		{
			c000147 c = new c000147();
			p0.p00008f = null;
			c000134.m0003b1(p0, c);
			c00016a c00016a = (c00016a)p0.p00008c.get_p000013(p0.p00008f, "table-row", p0.p000091, true);
			if (c00016a != null && c00016a.p0000ba != null)
			{
				c00016a.p0000ba.m0006ef(c.p0000ba);
			}
			p1.Add(c);
			c000134.m0003b2(p0, p2, c);
			if (p2 != null)
			{
				int num = (c.Count > 0) ? c.get_p000013(0).p000036.p000180.p00066d : 0;
				c.p0000ba.p0005d3 = p2.p0000af.p0000db.p0000d7 + num;
			}
			if (p3)
			{
				c.p0000ba.SetAttr(4040, true);
			}
			p1.p0000b9 = Math.Max(p1.p0000b9, c.Count);
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x0004C428 File Offset: 0x0004A628
		internal static void m00001a(c0000d6 p0, c000146 p1, c000160 p2)
		{
			c000134.m00001a(p0, p1, p2, false);
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x0004C434 File Offset: 0x0004A634
		private static void m0003b1(c0000d6 p0, c000147 p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "style-name"))
					{
						if (!(p0001e == "number-rows-repeated"))
						{
							if (p0001e == "default-cell-style-name")
							{
								p1.p0000bc = p00008b.p000158;
							}
						}
						else
						{
							p1.p0000bb = int.Parse(p00008b.p000158);
						}
					}
					else
					{
						p0.p00008f = p00008b.p000158;
					}
				}
			}
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0004C4B4 File Offset: 0x0004A6B4
		internal static void m0003b2(c0000d6 p0, c000160 p1, c000147 p2)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("table-row"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (p0001e == "table-cell")
					{
						c000135.m00001a(p0, p1, p2, false);
						continue;
					}
					if (p0001e == "covered-table-cell")
					{
						c000135.m00001a(p0, p1, p2, true);
						continue;
					}
				}
				p00008b.m00087d();
			}
		}
	}
}
