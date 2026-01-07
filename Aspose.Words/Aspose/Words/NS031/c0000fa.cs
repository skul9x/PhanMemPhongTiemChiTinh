using System;
using Aspose.Words.NS012;
using Aspose.Words.NS019;
using Aspose.Words.NS029;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000326 RID: 806
	internal class c0000fa
	{
		// Token: 0x06001C52 RID: 7250 RVA: 0x00091CE4 File Offset: 0x0008FEE4
		internal static void m00032b(c0004c1 p0)
		{
			c0000fc c0000fc = new c0000fc(p0.p0000a5);
			p0.f001f12 = new c0001f9(enum0001fa.f000ab6, c0000fc.p0000a8, c0000fc.p0000a7);
			c0000fb.m0001ea(p0);
			p0.f001f12 = null;
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x00091D24 File Offset: 0x0008FF24
		internal static void m00032c(c0004c1 p0)
		{
			c0000fc c0000fc = new c0000fc(p0.p0000a5);
			p0.f001f11 = new c0001f9(enum0001fa.f000ab5, c0000fc.p0000a8, c0000fc.p0000a7);
			c0000fb.m0001ea(p0);
			p0.f001f11 = null;
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x00091D64 File Offset: 0x0008FF64
		internal static void m00032d(c0004c6 p0, c0001fe p1)
		{
			c0000fc c0000fc = new c0000fc(p0);
			p1.p000593 = new c0001f9(enum0001fa.f000ab5, c0000fc.p0000a8, c0000fc.p0000a7);
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x00091D90 File Offset: 0x0008FF90
		internal static void m00032e(c0004c6 p0, c0001fe p1)
		{
			c0000fc c0000fc = new c0000fc(p0);
			p1.p000592 = new c0001f9(enum0001fa.f000ab6, c0000fc.p0000a8, c0000fc.p0000a7);
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x00091DBC File Offset: 0x0008FFBC
		internal static void m00023c(c0004c1 p0, c00028a p1, c0001fe p2)
		{
			c0004c6 p0000a = p0.p0000a5;
			c0000fc c0000fc = new c0000fc(p0000a);
			while (p0000a.m000238("pPrChange"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "pPr")
				{
					object obj = p1.m0006ed(1580);
					p1.m000071(1580);
					object obj2 = p1.m0006ed(1125);
					p1.m000071(1125);
					c00028a c00028a = (c00028a)p1.Clone();
					p1.ClearAttrs();
					c0004bf.m00001a(p0, p1, p2, true);
					c00028a.m0006f0(p1);
					if (obj != null)
					{
						p1.SetAttr(1580, obj);
					}
					if (obj2 != null)
					{
						p1.SetAttr(1125, obj2);
					}
					p1.p000577 = new c00026c(c00028a, c0000fc.p0000a8, c0000fc.p0000a7);
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x00091EA0 File Offset: 0x000900A0
		internal static void m00023d(c0004c1 p0, c0001e0 p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			c0000fc c0000fc = new c0000fc(p0000a);
			while (p0000a.m000238("sectPrChange"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "sectPr")
				{
					c0001e0 c0001e = (c0001e0)p1.Clone();
					p1.ClearAttrs();
					c000104.m00001a(p0, p1);
					c0001e.m0006f0(p1);
					p1.p000577 = new c00026c(c0001e, c0000fc.p0000a8, c0000fc.p0000a7);
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x00091F24 File Offset: 0x00090124
		internal static void m000240(c0004c1 p0, c0001fe p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			c0000fc c0000fc = new c0000fc(p0000a);
			while (p0000a.m000238("rPrChange"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "rPr")
				{
					object obj = p1.m0006ed(14);
					p1.m000071(14);
					object obj2 = p1.m0006ed(12);
					p1.m000071(12);
					object obj3 = p1.m0006ed(40);
					p1.m000071(40);
					object obj4 = p1.m0006ed(30);
					p1.m000071(30);
					c0001fe c0001fe = (c0001fe)p1.Clone();
					p1.ClearAttrs();
					c000111.m00001a(p0, p1);
					p1.m000071(14);
					p1.m000071(12);
					c0001fe.m0006f0(p1);
					if (obj != null)
					{
						p1.SetAttr(14, obj);
					}
					if (obj2 != null)
					{
						p1.SetAttr(12, obj2);
					}
					if (obj3 != null)
					{
						p1.SetAttr(40, obj3);
					}
					if (obj4 != null)
					{
						p1.SetAttr(30, obj4);
					}
					p1.p000577 = new c00026c(c0001fe, c0000fc.p0000a8, c0000fc.p0000a7);
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x00092044 File Offset: 0x00090244
		internal static void m00032f(c0004c6 p0, c00028a p1)
		{
			c0000fc c0000fc = new c0000fc(p0);
			p1.p0005d2 = new c00023b
			{
				p0000a8 = c0000fc.p0000a8,
				p0003a1 = c0000fc.p0000a7,
				p0005c0 = true
			};
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x00092084 File Offset: 0x00090284
		internal static void m000330(c0004c6 p0, c00028a p1)
		{
			c0000fc c0000fc = new c0000fc(p0);
			c00023b c00023b = new c00023b();
			c00023b.p0000a8 = c0000fc.p0000a8;
			c00023b.p0003a1 = c0000fc.p0000a7;
			c0000d2.m00023b(c00023b, c0000fc.p0000aa);
			c00023b.p0005c1 = true;
			p1.p0005d2 = c00023b;
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x000920D0 File Offset: 0x000902D0
		internal static void m00023f(c0004c1 p0, c000066 p1)
		{
			c0000fa.m00023f(p0, p1, false);
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x000920DC File Offset: 0x000902DC
		internal static void m000331(c0004c1 p0, c000066 p1)
		{
			c0000fa.m00023f(p0, p1, true);
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x000920E8 File Offset: 0x000902E8
		internal static void m00023e(c0004c1 p0, c000068 p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			c0000fc c0000fc = new c0000fc(p0000a);
			while (p0000a.m000238("tcPrChange"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "tcPr")
				{
					c00009f c00009f = (c00009f)p1.Clone();
					p1.ClearAttrs();
					c000103.m00001a(p0, p1);
					c00009f.m0006f0(p1);
					p1.p000577 = new c00026c(c00009f, c0000fc.p0000a8, c0000fc.p0000a7);
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x0009216C File Offset: 0x0009036C
		private static void m00023f(c0004c1 p0, c000066 p1, bool p2)
		{
			c0004c6 p0000a = p0.p0000a5;
			c0000fc c0000fc = new c0000fc(p0000a);
			string p3 = p2 ? "trPrChange" : "tblPrChange";
			while (p0000a.m000238(p3))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && (p0001e == "tblPr" || p0001e == "trPr"))
				{
					c00009f c00009f = (c00009f)p1.Clone();
					p1.ClearAttrs();
					c000116.m0001eb(p0, p1);
					c00009f.m0006f0(p1);
					p1.p000577 = new c00026c(c00009f, c0000fc.p0000a8, c0000fc.p0000a7);
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}
	}
}
