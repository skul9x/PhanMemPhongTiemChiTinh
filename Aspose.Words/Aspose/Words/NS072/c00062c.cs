using System;
using System.Drawing;
using System.IO;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS073;

namespace Aspose.Words.NS072
{
	// Token: 0x020005B1 RID: 1457
	internal class c00062c : c000628
	{
		// Token: 0x060038A3 RID: 14499 RVA: 0x00131214 File Offset: 0x0012F414
		public c00062c(c000624 context, string familyName, FontStyle requestedStyle) : base(context, familyName, requestedStyle)
		{
			this.f001bd7 = new c00062d(context, this);
			this.f001bd8 = new c00062f(context, false);
			this.f001bd9 = new c000670(this.f001bcd);
			this.f001bd9.m001168('A');
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x00131264 File Offset: 0x0012F464
		public int m001168(char p0)
		{
			return this.f001bd9.m001168(p0);
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x00131274 File Offset: 0x0012F474
		public override void SubsetFont(Stream dstStream)
		{
			this.f001bd9.m0011d4(dstStream, false);
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x00131284 File Offset: 0x0012F484
		internal override string m00115a()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			for (int i = 0; i < this.f001bd9.p000540.p000006; i++)
			{
				char p = (char)this.f001bd9.p000540.m00006c(i);
				int num = (int)this.f001bd9.p000540.m00006b(i);
				c00066f c00066f = this.f001bcd.p000530.m0011d3(p);
				stringBuilder.AppendFormat("{0}[{1}]", num, base.m00115c(c00066f.p00053e));
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x00131334 File Offset: 0x0012F534
		public override void WriteToPdf(c000621 writer)
		{
			this.m001169(writer);
			this.f001bd7.WriteToPdf(writer);
			this.m00116a(writer);
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x00131350 File Offset: 0x0012F550
		internal override string m001149()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("F");
			string text = string.Format("{0:D05}", base.p0000a6);
			for (int i = 0; i < text.Length; i++)
			{
				stringBuilder.Append(text[i] + '\u0011');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x001313B0 File Offset: 0x0012F5B0
		private void m001169(c000621 p0)
		{
			p0.m0013e4(this);
			p0.m001138();
			p0.m00113a("/Type", "/Font");
			p0.m00113a("/Subtype", "/Type0");
			p0.m00113a("/Encoding", "/Identity-H");
			p0.m00113a("/BaseFont", string.Format("/{0}", this.f001bce));
			p0.m00113a("/DescendantFonts", string.Format("[{0}]", this.f001bd7.p0004e4));
			p0.m00113a("/ToUnicode", this.f001bd8.p0004e4);
			p0.m001139();
			p0.m0013e5();
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x00131458 File Offset: 0x0012F658
		private void m00116a(c000621 p0)
		{
			this.f001bd8.m0007c7("/CIDInit /ProcSet findresource begin");
			this.f001bd8.m0007c7("11 dict begin");
			this.f001bd8.m0007c7("begincmap");
			this.f001bd8.m0007c7("/CIDSystemInfo");
			this.f001bd8.m0007c7("<< /Registry (Adobe)");
			this.f001bd8.m0007c7("/Ordering (UCS)");
			this.f001bd8.m0007c7("/Supplement 0");
			this.f001bd8.m0007c7(">> def");
			this.f001bd8.m0007c7("/CMapName /Adobe-Identity-UCS def");
			this.f001bd8.m0007c7("/CMapType 2 def");
			this.f001bd8.m0007c7("1 begincodespacerange");
			this.f001bd8.m0007c7("<0000><FFFF>");
			this.f001bd8.m0007c7("endcodespacerange");
			this.m00116b();
			this.f001bd8.m0007c7("endcmap");
			this.f001bd8.m0007c7("CMapName currentdict /CMap defineresource pop");
			this.f001bd8.m0007c7("end");
			this.f001bd8.m0007c7("end");
			this.f001bd8.WriteToPdf(p0);
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x00131588 File Offset: 0x0012F788
		private void m00116b()
		{
			c00002f c00002f = this.m00116c();
			this.f001bd8.m0007c7("{0} beginbfchar", c00002f.p000006);
			for (int i = 0; i < c00002f.p000006; i++)
			{
				int num = c00002f.m00006c(i);
				int num2 = (int)c00002f.m00006b(i);
				this.f001bd8.m0007c7("<{0:X4}><{1:X4}>", num, num2);
			}
			this.f001bd8.m0007c7("endbfchar");
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x0013160C File Offset: 0x0012F80C
		private c00002f m00116c()
		{
			c00002f c00002f = new c00002f();
			for (int i = 0; i < this.f001bd9.p000540.p000006; i++)
			{
				int num = this.f001bd9.p000540.m00006c(i);
				int p = (int)this.f001bd9.p000540.m00006b(i);
				c00002f.set_p000013(p, num);
			}
			return c00002f;
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x00131674 File Offset: 0x0012F874
		protected override void BuildBaseFontName()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.f001bae);
			stringBuilder.Append("+");
			stringBuilder.Append(this.f001bcd.p00052e);
			if (base.p000504 && base.p000503)
			{
				stringBuilder.Append(",BoldItalic");
			}
			else if (base.p000504)
			{
				stringBuilder.Append(",Bold");
			}
			else if (base.p000503)
			{
				stringBuilder.Append(",Italic");
			}
			this.f001bce = stringBuilder.ToString();
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x060038AE RID: 14510 RVA: 0x00131708 File Offset: 0x0012F908
		internal override bool p000509
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040028A6 RID: 10406
		private readonly c00062d f001bd7;

		// Token: 0x040028A7 RID: 10407
		private readonly c00062f f001bd8;

		// Token: 0x040028A8 RID: 10408
		private readonly c000670 f001bd9;
	}
}
