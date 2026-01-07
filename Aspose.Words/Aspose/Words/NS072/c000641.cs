using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005C5 RID: 1477
	internal class c000641 : c000623
	{
		// Token: 0x0600392B RID: 14635 RVA: 0x001333C0 File Offset: 0x001315C0
		internal c000641(c000624 context) : base(context)
		{
		}

		// Token: 0x0600392C RID: 14636 RVA: 0x001333E0 File Offset: 0x001315E0
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m001138();
			writer.m00113a("/Type", "/ExtGState");
			if (this.f000129.p0004ea)
			{
				writer.m00113a("/CA", "1.0");
				writer.m00113a("/ca", "1.0");
			}
			else
			{
				writer.m00113a("/CA", this.f001bba);
				writer.m00113a("/ca", this.f001c1d);
			}
			writer.m001139();
			writer.m0013e5();
		}

		// Token: 0x0600392D RID: 14637 RVA: 0x00133468 File Offset: 0x00131668
		internal bool Equals(c000641 rhs)
		{
			return rhs != null && this.p0004f1 == rhs.p0004f1 && this.p00050c == rhs.p00050c;
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x0600392E RID: 14638 RVA: 0x0013348C File Offset: 0x0013168C
		internal override enum000629 p0004e7
		{
			get
			{
				return enum000629.f001bcf;
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x0600392F RID: 14639 RVA: 0x00133490 File Offset: 0x00131690
		// (set) Token: 0x06003930 RID: 14640 RVA: 0x00133498 File Offset: 0x00131698
		internal float p0004f1
		{
			get
			{
				return this.f001bba;
			}
			set
			{
				this.f001bba = value;
			}
		}

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06003931 RID: 14641 RVA: 0x001334A4 File Offset: 0x001316A4
		// (set) Token: 0x06003932 RID: 14642 RVA: 0x001334AC File Offset: 0x001316AC
		internal float p00050c
		{
			get
			{
				return this.f001c1d;
			}
			set
			{
				this.f001c1d = value;
			}
		}

		// Token: 0x040028F5 RID: 10485
		private float f001bba = 1f;

		// Token: 0x040028F6 RID: 10486
		private float f001c1d = 1f;
	}
}
