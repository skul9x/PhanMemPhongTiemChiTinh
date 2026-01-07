using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS067
{
	// Token: 0x0200050F RID: 1295
	internal abstract class c000588 : c000583
	{
		// Token: 0x06003054 RID: 12372 RVA: 0x001123C8 File Offset: 0x001105C8
		internal c000588(c00057a storyMaster)
		{
			this.f000fa0 = storyMaster;
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06003055 RID: 12373 RVA: 0x001123D8 File Offset: 0x001105D8
		internal c00057a p000405
		{
			get
			{
				return this.f000fa0;
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06003056 RID: 12374 RVA: 0x001123E0 File Offset: 0x001105E0
		internal override c0005a4 p0003f9
		{
			get
			{
				return this.p000405.p0003f9;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06003057 RID: 12375 RVA: 0x001123F0 File Offset: 0x001105F0
		internal virtual StoryType p000403
		{
			get
			{
				return this.p000405.p000403;
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06003058 RID: 12376 RVA: 0x00112400 File Offset: 0x00110600
		internal c000589 p000252
		{
			get
			{
				return this.p0003f9.p000252;
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06003059 RID: 12377 RVA: 0x00112410 File Offset: 0x00110610
		internal override enum000582 p0003fa
		{
			get
			{
				return enum000582.f000f2a;
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x0600305A RID: 12378 RVA: 0x00112414 File Offset: 0x00110614
		internal virtual bool p000406
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x00112418 File Offset: 0x00110618
		internal int p00001b
		{
			get
			{
				return this.p000407.p000047;
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x0600305C RID: 12380 RVA: 0x00112428 File Offset: 0x00110628
		internal c0002ca p000407
		{
			get
			{
				if (this.f001a4b == null)
				{
					this.f001a4b = new c0002ca();
				}
				return this.f001a4b;
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x0600305D RID: 12381 RVA: 0x00112444 File Offset: 0x00110644
		internal c0005b5 p000408
		{
			get
			{
				if (this.f001a4c == null)
				{
					this.f001a4c = new c0005b5();
				}
				return this.f001a4c;
			}
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x00112460 File Offset: 0x00110660
		internal override bool m000f46()
		{
			if (base.p0003fd)
			{
				for (c000587 c = (c000587)this.f001a3d; c != null; c = (c000587)c.f001725)
				{
					c.m000f46();
				}
				base.p0003fd = false;
			}
			if (this.p000408.p00003f)
			{
				return false;
			}
			this.p000408.m00019d();
			return true;
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x0600305F RID: 12383 RVA: 0x001124BC File Offset: 0x001106BC
		// (set) Token: 0x06003060 RID: 12384 RVA: 0x001124C4 File Offset: 0x001106C4
		internal virtual c0005a6 p000231
		{
			get
			{
				return this.f001a4d;
			}
			set
			{
				this.f001a4d = value;
			}
		}

		// Token: 0x040025A1 RID: 9633
		private readonly c00057a f000fa0;

		// Token: 0x040025A2 RID: 9634
		private c0002ca f001a4b;

		// Token: 0x040025A3 RID: 9635
		private c0005b5 f001a4c;

		// Token: 0x040025A4 RID: 9636
		private c0005a6 f001a4d;
	}
}
