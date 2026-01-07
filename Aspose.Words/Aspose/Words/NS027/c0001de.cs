using System;
using System.Collections;
using System.Reflection;
using Aspose.Words.NS010;
using Aspose.Words.NS012;
using Aspose.Words.NS067;

namespace Aspose.Words.NS027
{
	// Token: 0x020002CE RID: 718
	[DefaultMember("Item")]
	internal class c0001de : c0002c7
	{
		// Token: 0x0600192F RID: 6447 RVA: 0x000759CC File Offset: 0x00073BCC
		internal c0001de(c00057e part) : base(part)
		{
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x000759D8 File Offset: 0x00073BD8
		internal static c0001de m0012de(Document p0, c0000ba p1)
		{
			c0002e5 c0002e = new c0002e5();
			c000216 p2 = new c000216(p0, null, null, SaveFormat.None);
			c0002e.m00124e(p0, p2);
			c0005a4 c0005a = new c0005a4();
			c0002f2 c0002f = new c0002f2(p0, p1);
			while (c0002f.m000951())
			{
				c0005a.m00006f(c0002f.p000250, c0002f.p000027);
			}
			c0005a.m000f9e();
			while (c0005a.m000f46())
			{
			}
			c0001de.m0012df(c0002f, c0005a);
			return new c0001de(c0005a.p000434.p000436);
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x00075A4C File Offset: 0x00073C4C
		internal static void m0012df(c0002f2 p0, c0005a4 p1)
		{
			if (0 >= p0.p000251.Count)
			{
				return;
			}
			foreach (object obj in p0.p000251)
			{
				c00057a c00057a = (c00057a)obj;
				c00057a.m0013b9(enum00059e.f000ade);
			}
			if (p1.p000434.p0003fd)
			{
				p1.m000f9e();
				while (p1.m000f46())
				{
				}
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001932 RID: 6450 RVA: 0x00075AD0 File Offset: 0x00073CD0
		internal c0002d1 p000013
		{
			get
			{
				c0005a6 c0005a = (c0005a6)this.f000f20;
				if (p0 != 0)
				{
					c0005a = (c0005a6)((IList)c0005a.p000212.p000212.f001a98)[p0];
				}
				return new c0002d1(c0005a);
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001933 RID: 6451 RVA: 0x00075B10 File Offset: 0x00073D10
		internal int p000006
		{
			get
			{
				return ((c0005a6)this.f000f20).p000212.p000212.f001a98.Count;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001934 RID: 6452 RVA: 0x00075B34 File Offset: 0x00073D34
		internal override float p000171
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001935 RID: 6453 RVA: 0x00075B3C File Offset: 0x00073D3C
		internal override float p000172
		{
			get
			{
				throw new InvalidOperationException();
			}
		}
	}
}
