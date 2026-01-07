using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS067
{
	// Token: 0x02000523 RID: 1315
	internal class c0005a3 : c00057a
	{
		// Token: 0x060031EC RID: 12780 RVA: 0x00117780 File Offset: 0x00115980
		internal c0005a3(int spanLength)
		{
			this.f000087 = spanLength;
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x060031ED RID: 12781 RVA: 0x00117798 File Offset: 0x00115998
		internal override c00058a p000238
		{
			get
			{
				return 10754;
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x060031EE RID: 12782 RVA: 0x001177A4 File Offset: 0x001159A4
		internal override string p00007c
		{
			get
			{
				return new string(' ', this.p00001b);
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x060031EF RID: 12783 RVA: 0x001177B4 File Offset: 0x001159B4
		internal override int p00001b
		{
			get
			{
				return this.f000087;
			}
		}

		// Token: 0x060031F0 RID: 12784 RVA: 0x001177BC File Offset: 0x001159BC
		internal override c00057a m000634(int p0, c0002ca p1)
		{
			c0005a3 c0005a = new c0005a3(p0);
			this.f000087 -= p0;
			this.f001f68 = 0;
			base.m0013be(c0005a, p1);
			return c0005a;
		}

		// Token: 0x060031F1 RID: 12785 RVA: 0x001177F0 File Offset: 0x001159F0
		internal override bool m000909()
		{
			if (base.p0003ea)
			{
				return false;
			}
			if (base.p0003e8.p000238 != this.p000238)
			{
				return false;
			}
			if (this.p000409 != base.p0003e8.p000409)
			{
				return false;
			}
			if (this.p000409 != enum00058b.f0015a1)
			{
				return false;
			}
			if (base.p0003e8.p00022b != this.p00022b)
			{
				return false;
			}
			this.f000087 += base.p0003e8.p00001b;
			base.m0013bf();
			return true;
		}

		// Token: 0x060031F2 RID: 12786 RVA: 0x0011787C File Offset: 0x00115A7C
		internal override int m000f63(int p0)
		{
			return this.p00022b.p000690.f0007c4.p000415.m000f63(' ') + this.f001f68 + base.m0013c0(p0);
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x001178AC File Offset: 0x00115AAC
		internal override int m000fed(int p0)
		{
			int num = (p0 == 0) ? 0 : (p0 * this.m000f63(0));
			if (0 < p0)
			{
				num += base.m0013c0(0);
			}
			return num;
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x060031F4 RID: 12788 RVA: 0x001178D8 File Offset: 0x00115AD8
		internal override int p0000e9
		{
			get
			{
				return base.p0000e9 + this.f001f68 * this.p00001b;
			}
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x001178F0 File Offset: 0x00115AF0
		internal override void m0013c2(int p0)
		{
			this.f001f68 = p0;
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x001178FC File Offset: 0x00115AFC
		internal override void m0013c3()
		{
			this.m0013c2(0);
			base.m0013c3();
		}

		// Token: 0x060031F7 RID: 12791 RVA: 0x0011790C File Offset: 0x00115B0C
		internal override c00057a m0013c4()
		{
			return base.m0013c5(new c0005a3(this.p00001b));
		}

		// Token: 0x04002650 RID: 9808
		private int f000087 = 1;

		// Token: 0x04002651 RID: 9809
		private int f001f68;
	}
}
