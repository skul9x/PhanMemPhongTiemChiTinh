using System;
using System.Collections;
using System.Reflection;
using Aspose.Words.Markup;
using Aspose.Words.NS002;
using Aspose.Words.NS003;
using Aspose.Words.NS009;

namespace Aspose.Words.NS021
{
	// Token: 0x0200029C RID: 668
	[DefaultMember("Item")]
	internal class c0000bb : ArrayList
	{
		// Token: 0x060016EF RID: 5871 RVA: 0x00064364 File Offset: 0x00062564
		internal c0000bb()
		{
			for (int i = 0; i <= 6; i++)
			{
				this.Add(new c0000b9((enum0000b5)i));
			}
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x000643B4 File Offset: 0x000625B4
		internal void m0001d3(enum0000b5 p0)
		{
			bool flag = c0000bb.f00000d;
			this.f000509.Push(this.get_p000013(p0));
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x000643D0 File Offset: 0x000625D0
		internal void m0001d4()
		{
			bool flag = c0000bb.f00000d;
			this.f000509.Pop();
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x000643E4 File Offset: 0x000625E4
		internal void m000011(int p0)
		{
			this.m0001d1();
			this.m0001d5(p0);
			this.m0001d6();
			this.m0001d7();
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x00064400 File Offset: 0x00062600
		private void m0001d1()
		{
			int p = this.p000087;
			foreach (object obj in this)
			{
				c0000b9 c0000b = (c0000b9)obj;
				c0000b.m0001d1(p);
			}
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x0006445C File Offset: 0x0006265C
		private void m0001d5(int p0)
		{
			int num = p0;
			foreach (object obj in this)
			{
				c0000b9 c0000b = (c0000b9)obj;
				c0000b.p000071.m001294(num);
				c0000b.p000072.m001294(num);
				num += c0000b.p00007c.Length * 2;
			}
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x000644D4 File Offset: 0x000626D4
		private void m0001d6()
		{
			int num = 0;
			foreach (object obj in this)
			{
				c0000b9 c0000b = (c0000b9)obj;
				this.f0004fd.m000038(c0000b.p00007a, num);
				num += c0000b.p00007c.Length;
			}
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x00064544 File Offset: 0x00062744
		private void m0001d7()
		{
			int num = 0;
			foreach (object obj in this)
			{
				c0000b9 c0000b = (c0000b9)obj;
				this.f0004fe.m00000e(c0000b.p00007b, num);
				num += c0000b.p00007c.Length;
			}
			this.f0004fe.m000011(this.p000087);
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x000645C4 File Offset: 0x000627C4
		internal void m0001d8(string p0)
		{
			this.p000088.p00007c.Append(p0);
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x000645D8 File Offset: 0x000627D8
		internal void m0001d9(int p0, int p1, c00009c p2)
		{
			this.p000088.p000072.m000063(p0, p1, p2);
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x000645F0 File Offset: 0x000627F0
		internal void m0001da(c00009d p0)
		{
			this.p000088.p000079.m000063(this.p000086, p0);
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x0006460C File Offset: 0x0006280C
		internal void m0001db(string p0, int p1)
		{
			this.p000088.p00007a.m00000c(this.p000086, p0, p1);
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x00064628 File Offset: 0x00062828
		internal void m0001dc(string p0)
		{
			this.p000088.p00007a.m00000d(this.p000086, p0);
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x00064644 File Offset: 0x00062844
		internal void m0001dd(SmartTag p0)
		{
			this.p000088.p00007b.m00000c(this.p000086, p0);
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x00064660 File Offset: 0x00062860
		internal void m0001de(SmartTag p0)
		{
			this.p000088.p00007b.m00000d(this.p000086, p0);
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x0006467C File Offset: 0x0006287C
		internal void m0001df(c0000a3 p0)
		{
			this.p000088.p000071.m000063(this.p000086, p0);
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x00064698 File Offset: 0x00062898
		internal void m0001cf()
		{
			this.p000088.m0001cf();
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x000646A8 File Offset: 0x000628A8
		internal void m0001d0()
		{
			this.p000088.m0001d0();
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001701 RID: 5889 RVA: 0x000646B8 File Offset: 0x000628B8
		internal int p000086
		{
			get
			{
				return this.p000088.p00001b;
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001702 RID: 5890 RVA: 0x000646C8 File Offset: 0x000628C8
		internal int p000087
		{
			get
			{
				int num = 0;
				foreach (object obj in this)
				{
					c0000b9 c0000b = (c0000b9)obj;
					num += c0000b.p00007c.Length;
				}
				return num;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x00064728 File Offset: 0x00062928
		internal c0000b9 p000013
		{
			get
			{
				return base[(int)p0] as c0000b9;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001704 RID: 5892 RVA: 0x00064738 File Offset: 0x00062938
		internal enum0000b5 p000078
		{
			get
			{
				return this.p000088.p000078;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x00064748 File Offset: 0x00062948
		internal int p00007d
		{
			get
			{
				return this.p000088.p00007d;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001706 RID: 5894 RVA: 0x00064758 File Offset: 0x00062958
		internal c00001d p00007a
		{
			get
			{
				return this.f0004fd;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001707 RID: 5895 RVA: 0x00064760 File Offset: 0x00062960
		internal c000004 p00007b
		{
			get
			{
				return this.f0004fe;
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001708 RID: 5896 RVA: 0x00064768 File Offset: 0x00062968
		private c0000b9 p000088
		{
			get
			{
				return this.f000509.Peek() as c0000b9;
			}
		}

		// Token: 0x0400161A RID: 5658
		private readonly Stack f000509 = new Stack();

		// Token: 0x0400161B RID: 5659
		private readonly c00001d f0004fd = new c00001d();

		// Token: 0x0400161C RID: 5660
		private readonly c000004 f0004fe = new c000004();

		// Token: 0x0400161D RID: 5661
		private static bool f00000d;
	}
}
