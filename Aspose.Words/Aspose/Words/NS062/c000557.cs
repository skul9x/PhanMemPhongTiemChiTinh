using System;

namespace Aspose.Words.NS062
{
	// Token: 0x020004DF RID: 1247
	internal class c000557
	{
		// Token: 0x06002D46 RID: 11590 RVA: 0x001066E8 File Offset: 0x001048E8
		internal c000557(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f001969 = new c000544(this.f0000c2);
		}

		// Token: 0x06002D47 RID: 11591 RVA: 0x00106708 File Offset: 0x00104908
		internal VisitorAction m000e73(Footnote p0)
		{
			if (p0.FootnoteType == FootnoteType.Endnote && !this.f0000c2.p0003d1)
			{
				this.f0000c2.p0003d1 = true;
			}
			if (p0.ParentParagraph.p00064f || !this.f0000c2.p0003bf)
			{
				if (this.f0000c2.p0003c0)
				{
					if (!p0.ParentParagraph.p00017d.p0005e2)
					{
						this.f001969.m00079a(p0);
					}
				}
				else
				{
					c00053c p = this.f0000c2.p000277;
					p.m000df5("text:span");
					p.m000df8("text:style-name", this.f001969.m000e3b());
					p.m000a38("text:note", new object[]
					{
						"text:note-class",
						(p0.FootnoteType == FootnoteType.Endnote) ? "endnote" : "footnote"
					});
					p.m000708("text:note-body");
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D48 RID: 11592 RVA: 0x001067F4 File Offset: 0x001049F4
		internal VisitorAction m000e74(Footnote p0)
		{
			c00053c p = this.f0000c2.p000277;
			if ((p0.ParentParagraph.p00064f || !this.f0000c2.p0003bf) && !this.f0000c2.p0003c0)
			{
				p.m000709();
				p.m000709();
				p.m000df6("text:span");
			}
			return VisitorAction.Continue;
		}

		// Token: 0x040024B2 RID: 9394
		private readonly c000544 f001969;

		// Token: 0x040024B3 RID: 9395
		private readonly c000539 f0000c2;
	}
}
