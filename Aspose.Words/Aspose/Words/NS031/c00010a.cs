using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS030;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x0200032F RID: 815
	internal class c00010a
	{
		// Token: 0x06001C88 RID: 7304 RVA: 0x00093BD8 File Offset: 0x00091DD8
		internal c00010a(c00010b reader)
		{
			this.f000053 = reader;
			this.m00001a(FootnoteType.Footnote);
			this.m00001a(FootnoteType.Endnote);
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x00093C0C File Offset: 0x00091E0C
		internal Footnote m000364(FootnoteType p0, int p1)
		{
			switch (p0)
			{
			case FootnoteType.Footnote:
				return (Footnote)this.f0005c5[p1];
			case FootnoteType.Endnote:
				return (Footnote)this.f0005c4[p1];
			default:
				throw new Exception(string.Intern("Unknown footnote type."));
			}
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x00093C6C File Offset: 0x00091E6C
		private void m00001a(FootnoteType p0)
		{
			string p;
			string b;
			Hashtable hashtable;
			bool p2;
			switch (p0)
			{
			case FootnoteType.Footnote:
				p = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/footnotes";
				b = "footnote";
				hashtable = this.f0005c5;
				p2 = false;
				break;
			case FootnoteType.Endnote:
				p = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/endnotes";
				b = "endnote";
				hashtable = this.f0005c4;
				p2 = true;
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown footnote type."));
			}
			c0004c6 c0004c = this.f000053.m001400(p);
			if (c0004c == null)
			{
				return;
			}
			c0004c.m000880();
			string p0001e = c0004c.p0001e3;
			while (c0004c.m000238(p0001e))
			{
				if (c0004c.p0001e3 == b)
				{
					enum0000ad enum0000ad = enum0000ad.f00035f;
					string p3 = null;
					while (c0004c.m000881())
					{
						string p0001e2;
						if ((p0001e2 = c0004c.p0001e3) != null)
						{
							if (!(p0001e2 == "type"))
							{
								if (p0001e2 == "id")
								{
									p3 = c0004c.p000158;
								}
							}
							else
							{
								enum0000ad = c0000f3.m0002f5(c0004c.p000158, p2);
							}
						}
					}
					if (c0001c3.m00064e(p3))
					{
						if (enum0000ad == enum0000ad.f00035f)
						{
							Footnote footnote = new Footnote(this.f000053.p00001f, p0);
							c000119.m00001a(this.f000053, footnote);
							hashtable[c000239.m00076c(p3)] = footnote;
						}
						else
						{
							c0000af p4 = new c0000af(this.f000053.p00001f, enum0000ad);
							c000119.m00001a(this.f000053, p4);
							this.f000053.p00001f.p00061c.set_p000013(enum0000ad, p4);
						}
					}
				}
				else
				{
					c0004c.m00087d();
				}
			}
			this.f000053.m0013ac();
		}

		// Token: 0x04001915 RID: 6421
		private readonly c00010b f000053;

		// Token: 0x04001916 RID: 6422
		private readonly Hashtable f0005c4 = new Hashtable();

		// Token: 0x04001917 RID: 6423
		private readonly Hashtable f0005c5 = new Hashtable();
	}
}
