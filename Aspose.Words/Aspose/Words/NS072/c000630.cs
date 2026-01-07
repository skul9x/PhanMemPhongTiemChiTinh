using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005B5 RID: 1461
	internal class c000630 : c000623
	{
		// Token: 0x060038CA RID: 14538 RVA: 0x00131CFC File Offset: 0x0012FEFC
		public c000630(c000624 context) : base(context)
		{
		}

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x060038CC RID: 14540 RVA: 0x00131D14 File Offset: 0x0012FF14
		// (set) Token: 0x060038CB RID: 14539 RVA: 0x00131D08 File Offset: 0x0012FF08
		internal long p00001b
		{
			get
			{
				return this.f000087;
			}
			set
			{
				this.f000087 = value;
			}
		}

		// Token: 0x060038CD RID: 14541 RVA: 0x00131D1C File Offset: 0x0012FF1C
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m001137(this.f000087.ToString());
			writer.m0013e5();
		}

		// Token: 0x040028B1 RID: 10417
		private long f000087;
	}
}
