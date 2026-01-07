using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000541 RID: 1345
	internal class c0005c3 : c000583
	{
		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x0600336E RID: 13166 RVA: 0x0011BB04 File Offset: 0x00119D04
		internal override enum000582 p0003fa
		{
			get
			{
				return enum000582.f000f2d;
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x0600336F RID: 13167 RVA: 0x0011BB08 File Offset: 0x00119D08
		internal c0005c1 p000438
		{
			get
			{
				return this.f001a3d as c0005c1;
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06003370 RID: 13168 RVA: 0x0011BB18 File Offset: 0x00119D18
		internal c0005c1 p000439
		{
			get
			{
				return this.f001a3e as c0005c1;
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06003371 RID: 13169 RVA: 0x0011BB28 File Offset: 0x00119D28
		internal c0005c4 p000212
		{
			get
			{
				return this.f000a35 as c0005c4;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06003372 RID: 13170 RVA: 0x0011BB38 File Offset: 0x00119D38
		// (set) Token: 0x06003373 RID: 13171 RVA: 0x0011BB40 File Offset: 0x00119D40
		internal override c00057e p0003fb
		{
			get
			{
				return this.f001a48;
			}
			set
			{
				this.f001a48 = value;
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06003374 RID: 13172 RVA: 0x0011BB4C File Offset: 0x00119D4C
		// (set) Token: 0x06003375 RID: 13173 RVA: 0x0011BB54 File Offset: 0x00119D54
		internal override c00057e p0003fc
		{
			get
			{
				return this.f001a49;
			}
			set
			{
				this.f001a49 = value;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06003376 RID: 13174 RVA: 0x0011BB60 File Offset: 0x00119D60
		internal c0005c3 p0003e8
		{
			get
			{
				return this.f001725 as c0005c3;
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06003377 RID: 13175 RVA: 0x0011BB70 File Offset: 0x00119D70
		internal c0005c3 p00020b
		{
			get
			{
				return this.f001a3b as c0005c3;
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06003378 RID: 13176 RVA: 0x0011BB80 File Offset: 0x00119D80
		// (set) Token: 0x06003379 RID: 13177 RVA: 0x0011BB90 File Offset: 0x00119D90
		internal new c00057c p00022b
		{
			get
			{
				return base.p00022b as c00057c;
			}
			set
			{
				base.p00022b = value;
			}
		}

		// Token: 0x0600337A RID: 13178 RVA: 0x0011BB9C File Offset: 0x00119D9C
		internal override c000584 m000f32(c00057e p0)
		{
			if (enum000580.f000f2d == p0.p0003e7)
			{
				return this.p000212.m000f32(p0);
			}
			if (this.p0003fb == null)
			{
				this.m000f41(null, null, new c0005ce(), true);
				return this.p0003fb as c000584;
			}
			if (this.p0003fb == this.p0003fc)
			{
				return this.p0003fb as c000584;
			}
			c00057e c00057e = p0.f000a35.m000f44(p0);
			if (p0.p00020b != null && c00057e != null)
			{
				return c00057e.f001a2f;
			}
			return this.p0003fb as c000584;
		}

		// Token: 0x0600337B RID: 13179 RVA: 0x0011BC28 File Offset: 0x00119E28
		internal override c000581 m0000f3()
		{
			return new c0005c3
			{
				p00022b = this.p00022b
			};
		}

		// Token: 0x0600337C RID: 13180 RVA: 0x0011BC48 File Offset: 0x00119E48
		internal c0005c1 m000fd0(int p0)
		{
			p0 -= this.p00022b.p000045;
			c0005c1 c0005c = this.p000438;
			while (c0005c != null && c0005c.p0003e8 != null)
			{
				if (0 > (p0 -= c0005c.p00022b.p00034e))
				{
					return c0005c;
				}
				c0005c = c0005c.p0003e8;
			}
			return null;
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x0600337D RID: 13181 RVA: 0x0011BC98 File Offset: 0x00119E98
		internal int p000460
		{
			get
			{
				if (-2147483648 == this.f001ac8)
				{
					this.f001ac8 = c0005d3.m00101d(this);
				}
				return this.f001ac8;
			}
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x0600337E RID: 13182 RVA: 0x0011BCBC File Offset: 0x00119EBC
		internal int p000461
		{
			get
			{
				return this.p000462 + this.p000463;
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x0600337F RID: 13183 RVA: 0x0011BCCC File Offset: 0x00119ECC
		internal int p000462
		{
			get
			{
				if (-2147483648 == this.f001ac9)
				{
					this.f001ac9 = c0005d3.m00101f(this);
				}
				return this.f001ac9;
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06003380 RID: 13184 RVA: 0x0011BCF0 File Offset: 0x00119EF0
		internal int p000463
		{
			get
			{
				if (-2147483648 == this.f001aca)
				{
					this.f001aca = c0005d3.m00101e(this);
				}
				return this.f001aca;
			}
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x0011BD14 File Offset: 0x00119F14
		internal void m000fd1()
		{
			this.f001ac8 = int.MinValue;
			this.f001ac9 = int.MinValue;
			this.f001aca = int.MinValue;
		}

		// Token: 0x040026AA RID: 9898
		private int f001ac8 = int.MinValue;

		// Token: 0x040026AB RID: 9899
		private int f001ac9 = int.MinValue;

		// Token: 0x040026AC RID: 9900
		private int f001aca = int.MinValue;

		// Token: 0x040026AD RID: 9901
		private c00057e f001a48;

		// Token: 0x040026AE RID: 9902
		private c00057e f001a49;
	}
}
