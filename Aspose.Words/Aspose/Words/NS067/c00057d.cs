using System;
using Aspose.Words.NS013;

namespace Aspose.Words.NS067
{
	// Token: 0x02000506 RID: 1286
	internal class c00057d : c00057a
	{
		// Token: 0x06002F80 RID: 12160 RVA: 0x001103D4 File Offset: 0x0010E5D4
		internal c00057d(string spanText)
		{
			this.f0004ff = spanText;
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06002F81 RID: 12161 RVA: 0x001103F0 File Offset: 0x0010E5F0
		internal override c00058a p000238
		{
			get
			{
				return 9217;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06002F82 RID: 12162 RVA: 0x001103FC File Offset: 0x0010E5FC
		internal override int p00001b
		{
			get
			{
				return this.f0004ff.Length;
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06002F83 RID: 12163 RVA: 0x0011040C File Offset: 0x0010E60C
		internal override string p00007c
		{
			get
			{
				if (this.p00022b == null || this.p00022b.p00068b == enum00059a.f0000e3)
				{
					return this.f0004ff;
				}
				return this.f0004ff.ToUpper();
			}
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x00110438 File Offset: 0x0010E638
		internal override c00057a m000634(int p0, c0002ca p1)
		{
			c00057d c00057d = new c00057d(this.p00007c.Substring(0, p0));
			this.f0004ff = this.f0004ff.Substring(p0, this.p00001b - p0);
			base.m0013be(c00057d, p1);
			return c00057d;
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x0011047C File Offset: 0x0010E67C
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
			if (this.p000409 != enum00058b.f000aba)
			{
				return false;
			}
			if (base.p0003e8.p00022b != this.p00022b)
			{
				return false;
			}
			this.f0004ff += base.p0003e8.p00007c;
			base.m0013bf();
			return true;
		}

		// Token: 0x06002F86 RID: 12166 RVA: 0x0011050C File Offset: 0x0010E70C
		internal override int m000f63(int p0)
		{
			int num;
			if (this.p0003f9.p000253.p000410)
			{
				if (this.f001f48 != null)
				{
					this.f001f48 = null;
				}
				num = this.p00022b.p000690.f0007c4.p000415.m000f63(this.p00007c[p0]);
			}
			else
			{
				if (this.f001f48 == null || this.f001f48.Length != this.p00001b)
				{
					this.f001f48 = this.p00022b.p000690.f0007c4.m000f65(this.p00007c);
				}
				num = this.f001f48[p0];
			}
			return num + base.m0013c0(p0);
		}

		// Token: 0x06002F87 RID: 12167 RVA: 0x001105B0 File Offset: 0x0010E7B0
		internal override int m000fed(int p0)
		{
			int num = 0;
			while (0 <= --p0)
			{
				num += this.m000f63(p0);
			}
			return num;
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x001105D8 File Offset: 0x0010E7D8
		internal override c00057a m0013c4()
		{
			return base.m0013c5(new c00057d(this.p00007c));
		}

		// Token: 0x04002571 RID: 9585
		private string f0004ff = string.Empty;

		// Token: 0x04002572 RID: 9586
		private int[] f001f48;
	}
}
