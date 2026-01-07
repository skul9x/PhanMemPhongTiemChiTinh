using System;
using Aspose.Words.NS019;

namespace Aspose.Words.NS020
{
	// Token: 0x0200028B RID: 651
	internal class c000071
	{
		// Token: 0x06001632 RID: 5682 RVA: 0x0005F808 File Offset: 0x0005DA08
		internal c000071()
		{
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x0005F828 File Offset: 0x0005DA28
		internal void m0000f4()
		{
			this.f000146 = this.f000144.m0000f3();
			this.f000147 = this.f000145.m0000f3();
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x0005F84C File Offset: 0x0005DA4C
		// (set) Token: 0x06001635 RID: 5685 RVA: 0x0005F854 File Offset: 0x0005DA54
		internal c0001b8 p000030
		{
			get
			{
				return this.f000144;
			}
			set
			{
				this.f000144 = value;
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x0005F860 File Offset: 0x0005DA60
		// (set) Token: 0x06001637 RID: 5687 RVA: 0x0005F868 File Offset: 0x0005DA68
		internal c00006a p000031
		{
			get
			{
				return this.f000145;
			}
			set
			{
				this.f000145 = value;
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001638 RID: 5688 RVA: 0x0005F874 File Offset: 0x0005DA74
		// (set) Token: 0x06001639 RID: 5689 RVA: 0x0005F87C File Offset: 0x0005DA7C
		internal c0001b8 p000032
		{
			get
			{
				return this.f000146;
			}
			set
			{
				this.f000146 = value;
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x0600163A RID: 5690 RVA: 0x0005F888 File Offset: 0x0005DA88
		// (set) Token: 0x0600163B RID: 5691 RVA: 0x0005F890 File Offset: 0x0005DA90
		internal c00006a p000033
		{
			get
			{
				return this.f000147;
			}
			set
			{
				this.f000147 = value;
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x0600163C RID: 5692 RVA: 0x0005F89C File Offset: 0x0005DA9C
		// (set) Token: 0x0600163D RID: 5693 RVA: 0x0005F8A4 File Offset: 0x0005DAA4
		internal double p000034
		{
			get
			{
				return this.f000148;
			}
			set
			{
				this.f000148 = value;
			}
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x0005F8B0 File Offset: 0x0005DAB0
		internal void m0000f5()
		{
			this.p000031.p000023 = Math.Max(this.p000031.p000023, 0.75);
			this.p000031.p000024 = Math.Max(this.p000031.p000024, 0.75);
		}

		// Token: 0x040015BF RID: 5567
		private c0001b8 f000144 = new c0001b8();

		// Token: 0x040015C0 RID: 5568
		private c00006a f000145 = new c00006a();

		// Token: 0x040015C1 RID: 5569
		private c0001b8 f000146;

		// Token: 0x040015C2 RID: 5570
		private c00006a f000147;

		// Token: 0x040015C3 RID: 5571
		private double f000148;
	}
}
