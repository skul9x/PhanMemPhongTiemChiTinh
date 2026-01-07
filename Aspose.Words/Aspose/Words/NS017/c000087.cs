using System;
using Aspose.Words.NS012;
using Aspose.Words.NS030;

namespace Aspose.Words.NS017
{
	// Token: 0x02000266 RID: 614
	internal class c000087
	{
		// Token: 0x060014D2 RID: 5330 RVA: 0x00056E68 File Offset: 0x00055068
		internal c000087(FootnoteType footnoteType, c000063 writer)
		{
			this.f0001cf = footnoteType;
			this.f0000c2 = writer;
			string p;
			string p2;
			string p3;
			string p4;
			switch (footnoteType)
			{
			case FootnoteType.Footnote:
				p = "footnotes.xml";
				p2 = "application/vnd.openxmlformats-officedocument.wordprocessingml.footnotes+xml";
				p3 = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/footnotes";
				p4 = "w:footnotes";
				break;
			case FootnoteType.Endnote:
				p = "endnotes.xml";
				p2 = "application/vnd.openxmlformats-officedocument.wordprocessingml.endnotes+xml";
				p3 = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/endnotes";
				p4 = "w:endnotes";
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown footnote type."));
			}
			this.f00012d = this.f0000c2.m001291(p, p2, p3);
			this.f00012d.m001281(p4);
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x00056F04 File Offset: 0x00055104
		internal void m000011()
		{
			this.f00012d.m000707();
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x00056F14 File Offset: 0x00055114
		internal void m00016c(enum0000ad p0)
		{
			this.f00012d.m000708(this.p000049 ? "w:endnote" : "w:footnote");
			this.f00012d.m000a3a("w:type", c0000f3.m0002f6(p0, this.p000049), "normal");
			this.f00012d.m000a3a("w:id", this.f0001ce);
			this.f0001d0 = this.f0000c2.p000568;
			this.f0000c2.p000568 = this.f00012d;
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x00056F9C File Offset: 0x0005519C
		internal int m00016d()
		{
			this.f00012d.m000709();
			this.f0000c2.p000568 = this.f0001d0;
			return this.f0001ce++;
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x00056FD8 File Offset: 0x000551D8
		internal void m00016e(c000212 p0, bool p1)
		{
			int num = this.p000049 ? 100 : 0;
			object obj = p0.m0006ed(2500 + num);
			object obj2 = p0.m0006ed(2530 + num);
			object obj3 = p0.m0006ed(2520 + num);
			object obj4 = p0.m0006ed(2510 + num);
			if (obj == null && obj2 == null && obj3 == null && obj4 == null && !p1)
			{
				return;
			}
			c00005f p2 = this.f0000c2.p000568;
			p2.m000708(this.p000049 ? "w:endnotePr" : "w:footnotePr");
			p2.m000a33("w:pos", c000108.m000355(obj));
			p2.m000a33("w:numFmt", c0000f3.m0002ec(obj2));
			if (obj3 != null)
			{
				p2.m000a33("w:numStart", (int)obj3, 1);
			}
			p2.m000a33("w:numRestart", c000108.m000353(obj4), "continuous");
			if (p1)
			{
				this.m00016f(this.p000049 ? enum0000ad.f000363 : enum0000ad.f000360);
				this.m00016f(this.p000049 ? enum0000ad.f000364 : enum0000ad.f000361);
			}
			p2.m000709();
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x000570E8 File Offset: 0x000552E8
		private void m00016f(enum0000ad p0)
		{
			c0000af c0000af = this.f0000c2.p00001f.p00061c.get_p000013(p0);
			if (c0000af == null)
			{
				return;
			}
			this.m00016c(p0);
			c0000af.Accept(this.f0000c2);
			int p = this.m00016d();
			this.f0000c2.m00128e(this.p000049 ? "w:endnote" : "w:footnote", p);
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x0005714C File Offset: 0x0005534C
		private bool p000049
		{
			get
			{
				return this.f0001cf == FootnoteType.Endnote;
			}
		}

		// Token: 0x04001566 RID: 5478
		private readonly FootnoteType f0001cf;

		// Token: 0x04001567 RID: 5479
		private readonly c000063 f0000c2;

		// Token: 0x04001568 RID: 5480
		private readonly c00005f f00012d;

		// Token: 0x04001569 RID: 5481
		private c00005f f0001d0;

		// Token: 0x0400156A RID: 5482
		private int f0001ce;
	}
}
