using System;
using System.Collections;
using System.Collections.Specialized;
using Aspose.Words.Drawing;
using Aspose.Words.NS003;
using Aspose.Words.NS011;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS041;

namespace Aspose.Words.NS007
{
	// Token: 0x020000DB RID: 219
	internal class c0000b6 : c0000b2
	{
		// Token: 0x0600093E RID: 2366 RVA: 0x00024544 File Offset: 0x00022744
		internal c0000b6(c0001f5 fs, string password, Document doc) : base(fs, password)
		{
			this.f0004d9 = doc;
			this.f0004da = new c00003d(doc);
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00024564 File Offset: 0x00022764
		internal void m00001a()
		{
			c000226.m00001a(this.f0004d9.FontInfos, base.p000068, base.p000066, base.p000064);
			c000051 revisionAuthors = new c000051(base.p000068, base.p000066);
			this.f0004db = new c000050(revisionAuthors);
			this.f0004dc = new c00005a(this.f0004d9.FontInfos, revisionAuthors);
			bool isIgnoreCantSplitOld = base.p000068.f0003a6 > 108;
			this.f0004dd = new c00005d(base.p000067, revisionAuthors, isIgnoreCantSplitOld);
			this.f0004de = new c000057(this.f0004d9);
			this.f0004de.m00001a(base.p000066, base.p000068.f00040b, base.p000068.f00040c, base.p000064);
			if (Shape.m00140d(this.f0004de.p00001e))
			{
				this.f0004d9.p00001e = this.f0004de.p00001e;
			}
			c000246 c = new c000246(this.f0004d9.FontInfos, revisionAuthors, this.f0004d9.Styles);
			c.m00001a(base.p000066, base.p000068);
			c000245 c2 = new c000245(this.f0004d9.FontInfos, revisionAuthors, this.f0004d9.Lists);
			c2.m00001a(base.p000068, base.p000066);
			c000227.m00001a(base.p000066, base.p000068.f0003e5, base.p000068.f0003e6, this.f0004d9);
			this.f0004d9.p000619.f000a01 = base.p000068.f000372;
			this.f0004d9.p000619.f0009bf.ReadOnlyRecommended = base.p000068.f000379;
			c000242 c3 = new c000242();
			c3.m00001a(base.p000063.p00016e, this.f0004d9.BuiltInDocumentProperties, this.f0004d9.CustomDocumentProperties);
			this.m0001b6();
			this.m0001b8();
			base.p000066.BaseStream.Position = (long)base.p000068.f000401;
			this.f0004d9.p0006bf = base.p000066.ReadBytes(base.p000068.f000402);
			base.p000066.BaseStream.Position = (long)base.p000068.f0003d7;
			this.f0004d9.p0006c0 = base.p000066.ReadBytes(base.p000068.f0003d8);
			c000229.m00001a(base.p000068, base.p000066, this.f0004d9);
			this.f0004d9.p000166 = base.p000063.p00016e.m000602("\u0001CompObj");
			this.f0004d9.p0006c1 = base.p000063.p00016e.m000604("Macros");
			c00022f c00022f = new c00022f(this);
			c00022f.m000171();
			if (base.p000068.f00036e <= enum0000b3.f0004ce)
			{
				this.m0001b5();
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00024844 File Offset: 0x00022A44
		private void m0001b5()
		{
			foreach (object obj in this.f0004d9.Sections)
			{
				Section section = (Section)obj;
				this.f0004d9.p000619.f0009f1.m0006ef(section.p0000ae);
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x000248B8 File Offset: 0x00022AB8
		private void m0001b6()
		{
			if (base.p000068.f0003e8 == 0)
			{
				return;
			}
			base.p000066.BaseStream.Position = (long)base.p000068.f0003e7;
			StringCollection stringCollection = new StringCollection();
			c00001c.m00001a(base.p000066, base.p000068.f0003e8, stringCollection);
			c0001d1 p = this.f0004d9.p000619;
			p.f0009ae = c0000b6.m0001b7(stringCollection, enum000228.f000b0a);
			p.f0009b7.f000a97 = c0000b6.m0001b7(stringCollection, enum000228.f000b10);
			p.f0009b7.f000a98 = c0000b6.m0001b7(stringCollection, enum000228.f000b11);
			if (base.p000068.f00037a)
			{
				p.f0009bf.SetPassword(c0000b6.m0001b7(stringCollection, enum000228.f000b19));
			}
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0002496C File Offset: 0x00022B6C
		private static string m0001b7(StringCollection p0, enum000228 p1)
		{
			if (p1 < enum000228.f0000e3 || p1 > (enum000228)(p0.Count - 1))
			{
				return "";
			}
			return p0[(int)p1];
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00024998 File Offset: 0x00022B98
		private void m0001b8()
		{
			if (base.p000068.f000460 == 0)
			{
				return;
			}
			base.p000066.BaseStream.Position = (long)base.p000068.f00045f;
			StringCollection stringCollection = new StringCollection();
			c00001c.m00001a(base.p000066, base.p000068.f000460, stringCollection);
			this.f0004d9.p000619.f000a00 = stringCollection.Count;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00024A04 File Offset: 0x00022C04
		internal c0001e0 m0001b9(int p0)
		{
			int num = base.p000070.m00018a(p0);
			if (num < 0)
			{
				return null;
			}
			c0000a0 c0000a = base.p000070.get_p000013(num);
			if (c0000a.f001e4d == null)
			{
				return null;
			}
			c0001e0 c0001e = new c0001e0();
			this.f0004db.m00001a(c0000a.f001e4d.p00005d, c0001e);
			int num2 = base.p000070.m00018e(num + 1);
			int num3 = base.p000069.m0001b2(num2 - 1);
			if (num3 != -1)
			{
				c000098 c = base.p000069.p000074.get_p000013(num3);
				this.f0004db.m00001a(c.p00056f.p00005d, c0001e);
			}
			return c0001e;
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x00024AAC File Offset: 0x00022CAC
		internal bool p000075
		{
			get
			{
				if (base.p000070.p00005a > 0)
				{
					c0000a0 c0000a = base.p000070.get_p000013(base.p000070.p00005a - 1);
					return c0000a.f001e4b == 1;
				}
				return false;
			}
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x00024AEC File Offset: 0x00022CEC
		internal c000230 m0001ba(int p0, c000094 p1)
		{
			int p2 = base.p000071.m000189(p0);
			this.f0004dd.m00001a(base.p000071.get_p000013(p2), p1.p00005d);
			return new c000230(this.f0004dd.p00017d, this.f0004dd.p000562, this.f0004dd.p0000ba);
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x00024B4C File Offset: 0x00022D4C
		internal int m0001bb(int p0, c000094 p1, out c0001fe p2, out c00005c p3)
		{
			int num = base.p000072.m000189(p0);
			c00009c c00009c = base.p000072.get_p000013(num);
			p2 = new c0001fe();
			p3 = new c00005c();
			this.f0004dc.m00001a(c00009c.p00005d, p2, p3);
			this.f0004dc.m00001a(p1.p00005d, p2, p3);
			return base.p000072.m00018e(num + 1);
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00024BBC File Offset: 0x00022DBC
		internal ShapeBase m0001bc(int p0, enum00002b p1)
		{
			ShapeBase result = this.f0004de.m0000c4(p0, p1);
			this.f0004de.m0000c5(p0, p1);
			return result;
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00024BE8 File Offset: 0x00022DE8
		internal Shape m0001bd(int p0)
		{
			return c00025c.m0001bd(this.f0004de, base.p000067, p0);
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00024BFC File Offset: 0x00022DFC
		internal c0001f0 m0001be(int p0)
		{
			c0001b9 c0001b = base.p000063.p00016e.m000604("ObjectPool");
			if (c0001b == null)
			{
				return null;
			}
			foreach (object obj in c0001b)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				text = text.TrimStart(new char[]
				{
					'_'
				});
				int num;
				if (c0001c3.m000657(text, out num) && p0 == num)
				{
					return new c0001f0(p0, (c0001b9)dictionaryEntry.Value);
				}
			}
			return null;
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x00024CB4 File Offset: 0x00022EB4
		internal Document p00001f
		{
			get
			{
				return this.f0004d9;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x00024CBC File Offset: 0x00022EBC
		internal i0001ae p000076
		{
			get
			{
				return this.f0004da;
			}
		}

		// Token: 0x04000816 RID: 2070
		private readonly Document f0004d9;

		// Token: 0x04000817 RID: 2071
		private readonly i0001ae f0004da;

		// Token: 0x04000818 RID: 2072
		private c000050 f0004db;

		// Token: 0x04000819 RID: 2073
		private c00005a f0004dc;

		// Token: 0x0400081A RID: 2074
		private c00005d f0004dd;

		// Token: 0x0400081B RID: 2075
		private c000057 f0004de;
	}
}
