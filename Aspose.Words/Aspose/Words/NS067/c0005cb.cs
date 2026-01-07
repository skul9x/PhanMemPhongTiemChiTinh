using System;
using System.Collections;

namespace Aspose.Words.NS067
{
	// Token: 0x02000549 RID: 1353
	internal class c0005cb : IEnumerator
	{
		// Token: 0x060033D7 RID: 13271 RVA: 0x0011DFF0 File Offset: 0x0011C1F0
		internal c0005cb(c00057a first, c00057a after)
		{
			this.f001ac2 = first;
			this.f001ae0 = after;
			this.Reset();
		}

		// Token: 0x060033D8 RID: 13272 RVA: 0x0011E014 File Offset: 0x0011C214
		internal c0005cb(c0005cb src)
		{
			this.f001ac2 = src.f001ac2;
			this.f001ae0 = src.f001ae0;
			this.f000f49 = src.p0001fe;
			this.f000139 = src.p000027;
		}

		// Token: 0x060033D9 RID: 13273 RVA: 0x0011E054 File Offset: 0x0011C254
		public void Reset()
		{
			this.m000fee(this.f001ac2, true);
			this.f000f49 = -1;
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x060033DA RID: 13274 RVA: 0x0011E06C File Offset: 0x0011C26C
		public object Current
		{
			get
			{
				return this.p000469;
			}
		}

		// Token: 0x060033DB RID: 13275 RVA: 0x0011E07C File Offset: 0x0011C27C
		internal bool m0008f5()
		{
			if (this.p000201)
			{
				return this.m0008f7();
			}
			if (this.p0001ff)
			{
				this.Reset();
				return false;
			}
			if (this.p0001fe == 0)
			{
				this.m000fee(this.p000027.p00020b, false);
				this.f000f49 = Math.Max(0, this.p00046a - 1);
			}
			else
			{
				this.f000f49--;
			}
			return true;
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x0011E0E8 File Offset: 0x0011C2E8
		public bool MoveNext()
		{
			if (this.p000201)
			{
				return this.m0008f6();
			}
			if (this.p000200)
			{
				this.Reset();
				return false;
			}
			if (this.p00046b)
			{
				this.m000fee(this.p000027.p0003e8, true);
				this.f000f49 = 0;
			}
			else
			{
				this.f000f49++;
			}
			return true;
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x0011E148 File Offset: 0x0011C348
		internal bool m0008f6()
		{
			this.m000fee(this.f001ac2, true);
			this.f000f49 = 0;
			return true;
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x0011E160 File Offset: 0x0011C360
		internal bool m0008f7()
		{
			this.m000fee((this.f001ae0 == null) ? this.f001ac2.p000212.p000420 : this.f001ae0, false);
			this.f000f49 = Math.Max(0, this.p00046a - 1);
			return true;
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x0011E1A0 File Offset: 0x0011C3A0
		internal bool m000fec(c00057a p0, bool p1)
		{
			this.m000fee(p0, true);
			this.f000f49 = (p1 ? Math.Max(0, this.p00046a - 1) : 0);
			return true;
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x060033E0 RID: 13280 RVA: 0x0011E1C8 File Offset: 0x0011C3C8
		internal char p000469
		{
			get
			{
				this.m000900();
				return this.p000027.p00007c[this.p0001fe];
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x060033E1 RID: 13281 RVA: 0x0011E1E8 File Offset: 0x0011C3E8
		internal bool p000201
		{
			get
			{
				return 0 > this.p0001fe;
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x060033E2 RID: 13282 RVA: 0x0011E1F4 File Offset: 0x0011C3F4
		internal bool p000200
		{
			get
			{
				this.m000900();
				return this.p00046b && (this.p000027.p0003e8 == null || this.f001ae0 == this.p000027 || null == c0005a1.m000f92(this.p000027.p0003e8, this.f001ac2, this.f001ae0, true, true));
			}
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x060033E3 RID: 13283 RVA: 0x0011E254 File Offset: 0x0011C454
		internal bool p0001ff
		{
			get
			{
				this.m000900();
				return this.p0001fe == 0 && (this.p000027.p00020b == null || this.f001ac2 == this.p000027 || null == c0005a1.m000f92(this.p000027.p00020b, this.f001ac2, this.f001ae0, false, true));
			}
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x0011E2B4 File Offset: 0x0011C4B4
		internal int m000fed()
		{
			this.m000900();
			return this.p000027.p0003ed + this.f000139.m000fed(this.p0001fe);
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x0011E2DC File Offset: 0x0011C4DC
		internal int m000f63()
		{
			this.m000900();
			if (1 >= this.p00046a)
			{
				return this.p000027.p0000e9;
			}
			return this.f000139.m000f63(this.p0001fe);
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x060033E6 RID: 13286 RVA: 0x0011E30C File Offset: 0x0011C50C
		private int p00046a
		{
			get
			{
				if (25604 == this.p000027.p000238)
				{
					return 1;
				}
				if (this.p000027.p000238.p0001f0 || this.p000027.p000238.p00040d)
				{
					return 1;
				}
				if (enum00058b.f001a6f == this.p000027.p000409)
				{
					return 1;
				}
				return this.p000027.p00007c.Length;
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x060033E7 RID: 13287 RVA: 0x0011E388 File Offset: 0x0011C588
		internal c00057a p000027
		{
			get
			{
				return this.f000139;
			}
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x0011E390 File Offset: 0x0011C590
		private void m000900()
		{
			if (this.p000201)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x060033E9 RID: 13289 RVA: 0x0011E3A0 File Offset: 0x0011C5A0
		internal bool p00046b
		{
			get
			{
				return !this.p000201 && this.p0001fe >= this.p00046a - 1;
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x060033EA RID: 13290 RVA: 0x0011E3C0 File Offset: 0x0011C5C0
		internal int p0001fe
		{
			get
			{
				return this.f000f49;
			}
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x0011E3C8 File Offset: 0x0011C5C8
		private void m000fee(c00057a p0, bool p1)
		{
			this.f000139 = c0005a1.m000f92(p0, this.f001ac2, this.f001ae0, p1, true);
		}

		// Token: 0x040026DB RID: 9947
		private c00057a f000139;

		// Token: 0x040026DC RID: 9948
		internal readonly c00057a f001ac2;

		// Token: 0x040026DD RID: 9949
		internal readonly c00057a f001ae0;

		// Token: 0x040026DE RID: 9950
		private int f000f49 = -1;
	}
}
