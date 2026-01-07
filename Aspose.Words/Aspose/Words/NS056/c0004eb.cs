using System;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS016;
using Aspose.Words.NS055;

namespace Aspose.Words.NS056
{
	// Token: 0x02000474 RID: 1140
	internal class c0004eb
	{
		// Token: 0x060028EF RID: 10479 RVA: 0x000E3E94 File Offset: 0x000E2094
		internal c0004eb(c0004f0 context)
		{
			this.f000129 = context;
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x000E3EA4 File Offset: 0x000E20A4
		internal void m000cf0(bool p0)
		{
			this.f000129.p000277.m000cc7("\\field");
			this.f000129.p000277.m000cc4("\\fldlock", p0);
			this.f000129.p000277.m000cc7("\\*\\fldinst");
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x000E3EF4 File Offset: 0x000E20F4
		internal void m000cf0(string p0, c0001fe p1, bool p2)
		{
			this.m000cf0(p2);
			this.f000129.p000277.m000cc1();
			this.f000129.p000390.m000006(p1, true, false);
			this.f000129.p000277.m000ccb(p0);
			this.f000129.p000277.m000cc2();
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x000E3F4C File Offset: 0x000E214C
		internal void m000cf1()
		{
			this.f000129.p000277.m000cc8();
			this.f000129.p000277.m000cc7("\\fldrslt");
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x000E3F74 File Offset: 0x000E2174
		internal void m000cf2(bool p0)
		{
			this.f000129.p000277.m000cc8();
			if (!p0)
			{
				this.f000129.p000277.m000cc7("\\fldrslt");
				this.f000129.p000277.m000cc8();
			}
			this.f000129.p000277.m000cc8();
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x000E3FCC File Offset: 0x000E21CC
		internal void m000cf3(FormField p0)
		{
			c0004e6 p = this.f000129.p000277;
			p.m000cc7("\\*\\formfield");
			c0004d2 p2 = p0.p000358;
			p.m000cc3("\\fftype", Convert.ToInt32(p0.p0006d6));
			p.m000cc4("\\ffownhelp", p2.p000369);
			p.m000cc4("\\ffownstat", p2.p00036b);
			p.m000cc4("\\ffprot", !p2.p000365);
			p.m000cc4("\\ffrecalc", p2.p000366);
			p.m000cc9("\\*\\ffname", p2.p0000a1);
			p.m000cc9("\\*\\ffhelptext", p2.p00036a);
			p.m000cc9("\\*\\ffstattext", p2.p00036c);
			p.m000cc9("\\*\\ffentrymcr", p2.p000367);
			p.m000cc9("\\*\\ffexitmcr", p2.p000368);
			p.m000cc3("\\ffres", c000231.m00075e(p2, p0.p0006d6));
			FieldType type = p0.Type;
			switch (type)
			{
			case FieldType.FieldFormTextInput:
				p.m000cc3("\\fftypetxt", Convert.ToInt32(p2.p00036e));
				p.m000cc3("\\ffmaxlen", p2.p00036d);
				p.m000cc9("\\*\\ffdeftext", p2.p00036f);
				p.m000cc9("\\*\\ffformat", p2.p000370);
				break;
			case FieldType.FieldFormCheckBox:
				p.m000cc4("\\ffsize1", !p2.p000371);
				p.m000cc3("\\ffhps", p2.p000372);
				p.m000cc3("\\ffdefres", p2.p000373 ? 1 : 0);
				break;
			default:
				if (type != FieldType.FieldFormDropDown)
				{
					throw new InvalidOperationException(string.Intern("Unknown form field type."));
				}
				if (p2.p000379.Count > 0)
				{
					p.m000cc3("\\ffhaslistbox");
					p.m000cc3("\\ffdefres", p2.p000376);
					for (int i = 0; i < p2.p000379.Count; i++)
					{
						p.m000cc9("\\*\\ffl", p2.p000379[i]);
					}
				}
				break;
			}
			p.m000cc8();
		}

		// Token: 0x04002133 RID: 8499
		private readonly c0004f0 f000129;
	}
}
