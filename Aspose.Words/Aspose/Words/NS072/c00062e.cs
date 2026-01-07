using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005B3 RID: 1459
	internal class c00062e : c000623
	{
		// Token: 0x060038B2 RID: 14514 RVA: 0x00131818 File Offset: 0x0012FA18
		internal c00062e(c000624 context, c000628 parentFont) : base(context)
		{
			this.f001bda = parentFont;
			if (parentFont.p000509)
			{
				this.f001bdc = new c00062f(context, true);
			}
			if (this.f000129.p0004ea)
			{
				this.f001bdd = new c00062f(context, false);
			}
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x00131858 File Offset: 0x0012FA58
		public override void WriteToPdf(c000621 writer)
		{
			this.m001169(writer);
			if (this.f001bda.p000509)
			{
				this.f001bda.SubsetFont(this.f001bdc.p000110);
				this.f001bdc.WriteToPdf(writer);
			}
			if (this.f000129.p0004ea)
			{
				this.f001bdd.m0000a5(128);
				this.f001bdd.WriteToPdf(writer);
			}
		}

		// Token: 0x060038B4 RID: 14516 RVA: 0x001318C4 File Offset: 0x0012FAC4
		private void m001169(c000621 p0)
		{
			p0.m0013e4(this);
			p0.m001138();
			p0.m00113a("/Type", "/FontDescriptor");
			p0.m00113a("/FontName", string.Format("/{0}", this.f001bda.p000505));
			p0.m00113a("/StemV", 80);
			p0.m00113a("/Descent", this.f001bda.p000141);
			p0.m00113a("/Ascent", this.f001bda.p000140);
			p0.m00113a("/CapHeight", this.f001bda.p000506);
			p0.m00113a("/Flags", this.f001bda.p00010c);
			p0.m00113a("/ItalicAngle", this.f001bda.p000508);
			p0.m00113a("/FontBBox", this.f001bda.p000507);
			if (this.f000129.p0004ea)
			{
				p0.m00113a("/CIDSet", this.f001bdd.p0004e4);
			}
			if (this.f001bda.p000509)
			{
				p0.m00113a("/FontFile2", this.f001bdc.p0004e4);
			}
			p0.m001139();
			p0.m0013e5();
		}

		// Token: 0x040028AB RID: 10411
		private c000628 f001bda;

		// Token: 0x040028AC RID: 10412
		private c00062f f001bdc;

		// Token: 0x040028AD RID: 10413
		private c00062f f001bdd;
	}
}
