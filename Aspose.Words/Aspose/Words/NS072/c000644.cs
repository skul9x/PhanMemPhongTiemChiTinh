using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005C8 RID: 1480
	internal class c000644 : c000623
	{
		// Token: 0x0600393A RID: 14650 RVA: 0x001335E8 File Offset: 0x001317E8
		internal c000644(c000624 context) : base(context)
		{
			this.f001c24 = new c000642(context);
			this.f0000fd = new c00064b(context);
			if (this.f000129.p0004ea)
			{
				this.f001c25 = new c00064e(this.f000129);
				this.f001c26 = new c00064f(this.f000129);
			}
		}

		// Token: 0x0600393B RID: 14651 RVA: 0x00133644 File Offset: 0x00131844
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m001138();
			writer.m00113a("/Type", "/Catalog");
			writer.m00113a("/Pages", this.f001c24.p0004e4);
			writer.m00113a("/Outlines", this.f0000fd.p0004e4);
			if (!this.f0000fd.p00003f)
			{
				writer.m00113a("/PageMode", "/UseOutlines");
			}
			if (this.f001c21 != null)
			{
				writer.m00113a("/ViewerPreferences", this.f001c21.p0004e4);
			}
			if (this.f001c22 != enum000645.f001c28)
			{
				writer.m00113a("/PageLayout", c000649.m001191(this.f001c22));
			}
			if (this.f001c23 != enum000646.f001c2e)
			{
				writer.m00113a("/PageMode", c000649.m001190(this.f001c23));
				if (this.p0004dd == enum000646.f001c31)
				{
					this.p0004e3.p000515 = true;
				}
			}
			if (this.p00050d)
			{
				writer.m00113a("/AcroForm", this.p0004de.p0004e4);
			}
			if (this.f000129.p0004ea)
			{
				writer.m00113a("/Metadata", this.f001c26.p0004e4);
				writer.m00113a("/OutputIntents", " ");
				writer.m000006("[");
				writer.m001138();
				writer.m00113a("/Type", "/OutputIntent");
				writer.m00113a("/Info", "(sRGB IEC61966-2.1)");
				writer.m00113a("/S", "/GTS_PDFA1");
				writer.m00113a("/OutputConditionIdentifier", "(Custom)");
				writer.m00113a("/DestOutputProfile", this.f001c25.p0004e4);
				writer.m001139();
				writer.m000006("]");
			}
			writer.m001139();
			writer.m0013e5();
			if (this.f001c21 != null)
			{
				this.f001c21.WriteToPdf(writer);
			}
			if (this.p00050d)
			{
				this.p0004de.WriteToPdf(writer);
			}
			this.f001c24.WriteToPdf(writer);
			this.f0000fd.m00118e(writer);
			if (this.f000129.p0004ea)
			{
				this.f001c25.WriteToPdf(writer);
				this.f001c26.WriteToPdf(writer);
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x0600393C RID: 14652 RVA: 0x00133864 File Offset: 0x00131A64
		internal c000642 p0004e2
		{
			get
			{
				return this.f001c24;
			}
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x0600393D RID: 14653 RVA: 0x0013386C File Offset: 0x00131A6C
		internal c00064b p0004e1
		{
			get
			{
				return this.f0000fd;
			}
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x0600393E RID: 14654 RVA: 0x00133874 File Offset: 0x00131A74
		// (set) Token: 0x0600393F RID: 14655 RVA: 0x0013387C File Offset: 0x00131A7C
		internal enum000645 p0004dc
		{
			get
			{
				return this.f001c22;
			}
			set
			{
				this.f001c22 = value;
			}
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06003940 RID: 14656 RVA: 0x00133888 File Offset: 0x00131A88
		internal c000651 p0004de
		{
			get
			{
				if (this.f001c27 == null)
				{
					this.f001c27 = new c000651(this.f000129);
				}
				return this.f001c27;
			}
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06003941 RID: 14657 RVA: 0x001338AC File Offset: 0x00131AAC
		private bool p00050d
		{
			get
			{
				return this.f001c27 != null;
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06003942 RID: 14658 RVA: 0x001338BC File Offset: 0x00131ABC
		internal c000647 p0004e3
		{
			get
			{
				if (this.f001c21 == null)
				{
					this.f001c21 = new c000647(this.f000129);
				}
				return this.f001c21;
			}
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06003943 RID: 14659 RVA: 0x001338E0 File Offset: 0x00131AE0
		// (set) Token: 0x06003944 RID: 14660 RVA: 0x001338E8 File Offset: 0x00131AE8
		internal enum000646 p0004dd
		{
			get
			{
				return this.f001c23;
			}
			set
			{
				this.f001c23 = value;
			}
		}

		// Token: 0x040028F9 RID: 10489
		private const enum000645 f001c1f = enum000645.f001c28;

		// Token: 0x040028FA RID: 10490
		private const enum000646 f001c20 = enum000646.f001c2e;

		// Token: 0x040028FB RID: 10491
		private c000647 f001c21;

		// Token: 0x040028FC RID: 10492
		private enum000645 f001c22;

		// Token: 0x040028FD RID: 10493
		private enum000646 f001c23;

		// Token: 0x040028FE RID: 10494
		private readonly c000642 f001c24;

		// Token: 0x040028FF RID: 10495
		private readonly c00064b f0000fd;

		// Token: 0x04002900 RID: 10496
		private readonly c00064e f001c25;

		// Token: 0x04002901 RID: 10497
		private readonly c00064f f001c26;

		// Token: 0x04002902 RID: 10498
		private c000651 f001c27;
	}
}
