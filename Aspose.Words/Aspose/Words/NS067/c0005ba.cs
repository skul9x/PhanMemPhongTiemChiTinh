using System;
using System.Collections;

namespace Aspose.Words.NS067
{
	// Token: 0x02000539 RID: 1337
	internal class c0005ba
	{
		// Token: 0x06003310 RID: 13072 RVA: 0x0011A680 File Offset: 0x00118880
		internal static c0005ad m000fc1(c0005a6 p0, bool p1)
		{
			c0005ad c0005ad = null;
			c0005ad c0005ad2 = p0.p000212.m0013cf(p0, p1);
			if (c0005ad2 != null)
			{
				c0005ad = new c0005ad(((c00059f)p0.p000212.f001a3e).p000420, c0005ad2.p000403);
				c0005ad.p000231 = p0;
				c0005ba.m000fc3(c0005ad2, c0005ad);
			}
			return c0005ad;
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x0011A6D0 File Offset: 0x001188D0
		internal static c0005b2 m000fc2(c0005ac p0, c0005b2 p1)
		{
			c0005b2 c0005b = new c0005b2(p0);
			c0005ba.m000fc3(p1, c0005b);
			return c0005b;
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x0011A6EC File Offset: 0x001188EC
		internal static void m000fc3(c000588 p0, c000588 p1)
		{
			c00057a p2 = null;
			Hashtable p3 = new Hashtable();
			c0005bb c0005bb = new c0005bb(p1);
			p0.p000407.Reset();
			while (p0.p000407.MoveNext())
			{
				c00057a c00057a = (c00057a)p0.p000407.Current;
				c00057a c00057a2 = c00057a.m0013c4();
				c0005ba.m000fc4(p3, c00057a, c00057a2);
				c0005bb.m00006f(p2, c00057a2);
				p2 = c00057a2;
			}
			c0005bb.m000f9e();
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x0011A758 File Offset: 0x00118958
		internal static void m000fc4(Hashtable p0, c00057a p1, c00057a p2)
		{
			p0.Add(p1, p2);
			if (p1.p00065c != null)
			{
				c00057a p00065c = p0[p1.p00065c] as c00057a;
				p2.p00065c = p00065c;
			}
			if (p1.p00065b != null)
			{
				c00057a c00057a = p0[p1.p00065b] as c00057a;
				if (c00057a != null)
				{
					p2.p00065b = c00057a;
					p2.p00065b.p00065b = p2;
				}
			}
		}
	}
}
