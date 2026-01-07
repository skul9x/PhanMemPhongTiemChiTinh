using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005B2 RID: 1458
	internal class c00062d : c000623
	{
		// Token: 0x060038AF RID: 14511 RVA: 0x0013170C File Offset: 0x0012F90C
		internal c00062d(c000624 context, c00062c parentFont) : base(context)
		{
			this.f001bda = parentFont;
			this.f001bdb = new c00062e(context, parentFont);
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x0013172C File Offset: 0x0012F92C
		public override void WriteToPdf(c000621 writer)
		{
			this.m001169(writer);
			this.f001bdb.WriteToPdf(writer);
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x00131744 File Offset: 0x0012F944
		private void m001169(c000621 p0)
		{
			p0.m0013e4(this);
			p0.m001138();
			p0.m00113a("/Type", "/Font");
			p0.m00113a("/Subtype", "/CIDFontType2");
			p0.m00113a("/BaseFont", string.Format("/{0}", this.f001bda.p000505));
			p0.m00113a("/CIDToGIDMap", "/Identity");
			p0.m00113a("/FontDescriptor", this.f001bdb.p0004e4);
			p0.m00113a("/DW", 1000);
			p0.m00113a("/W", this.f001bda.m00115a());
			p0.m000006("/CIDSystemInfo ");
			p0.m001138();
			p0.m000006("/Ordering (Identity)/Registry (Adobe)/Supplement 0");
			p0.m001139();
			p0.m001139();
			p0.m0013e5();
		}

		// Token: 0x040028A9 RID: 10409
		private c00062c f001bda;

		// Token: 0x040028AA RID: 10410
		private c00062e f001bdb;
	}
}
