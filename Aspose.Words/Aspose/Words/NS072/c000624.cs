using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005AA RID: 1450
	internal class c000624
	{
		// Token: 0x06003835 RID: 14389 RVA: 0x0013026C File Offset: 0x0012E46C
		public c000624(c000620 doc, c00061b options)
		{
			this.f0000cf = doc;
			this.f001bb0 = new c000625(this);
			this.f000f9b = options;
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x00130290 File Offset: 0x0012E490
		internal int m00114a()
		{
			return ++this.f001baf;
		}

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06003837 RID: 14391 RVA: 0x001302B0 File Offset: 0x0012E4B0
		internal c00061b p0004e8
		{
			get
			{
				return this.f000f9b;
			}
		}

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06003838 RID: 14392 RVA: 0x001302B8 File Offset: 0x0012E4B8
		internal c00062a p0004df
		{
			get
			{
				return this.f0000cf.p0004df;
			}
		}

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06003839 RID: 14393 RVA: 0x001302C8 File Offset: 0x0012E4C8
		internal c000642 p0004e2
		{
			get
			{
				return this.f0000cf.p0004e2;
			}
		}

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x0600383A RID: 14394 RVA: 0x001302D8 File Offset: 0x0012E4D8
		internal c000657 p0004e0
		{
			get
			{
				return this.f0000cf.p0004e0;
			}
		}

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x0600383B RID: 14395 RVA: 0x001302E8 File Offset: 0x0012E4E8
		internal c00064b p0004e1
		{
			get
			{
				return this.f0000cf.p0004e1;
			}
		}

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x0600383C RID: 14396 RVA: 0x001302F8 File Offset: 0x0012E4F8
		internal c000650 p000264
		{
			get
			{
				return this.f0000cf.p000264;
			}
		}

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x0600383D RID: 14397 RVA: 0x00130308 File Offset: 0x0012E508
		internal c000625 p0004e9
		{
			get
			{
				return this.f001bb0;
			}
		}

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x0600383E RID: 14398 RVA: 0x00130310 File Offset: 0x0012E510
		internal bool p0004ea
		{
			get
			{
				return this.f000f9b.p0004da == enum00061e.f001ba6 || this.f000f9b.p0004da == enum00061e.f001ba7;
			}
		}

		// Token: 0x0400287A RID: 10362
		private int f001baf;

		// Token: 0x0400287B RID: 10363
		private readonly c000620 f0000cf;

		// Token: 0x0400287C RID: 10364
		private readonly c000625 f001bb0;

		// Token: 0x0400287D RID: 10365
		private readonly c00061b f000f9b;
	}
}
