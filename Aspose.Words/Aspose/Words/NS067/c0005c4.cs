using System;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000542 RID: 1346
	internal class c0005c4 : c000583, i0005b9
	{
		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06003383 RID: 13187 RVA: 0x0011BD60 File Offset: 0x00119F60
		internal override enum000582 p0003fa
		{
			get
			{
				return enum000582.f000f2c;
			}
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06003384 RID: 13188 RVA: 0x0011BD64 File Offset: 0x00119F64
		// (set) Token: 0x06003385 RID: 13189 RVA: 0x0011BD74 File Offset: 0x00119F74
		internal new c000579 p00022b
		{
			get
			{
				return base.p00022b as c000579;
			}
			set
			{
				base.p00022b = value;
				this.m000f7a(this);
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06003386 RID: 13190 RVA: 0x0011BD84 File Offset: 0x00119F84
		// (set) Token: 0x06003387 RID: 13191 RVA: 0x0011BD88 File Offset: 0x00119F88
		internal override c00057e p0003fb
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06003388 RID: 13192 RVA: 0x0011BD8C File Offset: 0x00119F8C
		// (set) Token: 0x06003389 RID: 13193 RVA: 0x0011BD90 File Offset: 0x00119F90
		internal override c00057e p0003fc
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x0600338A RID: 13194 RVA: 0x0011BD94 File Offset: 0x00119F94
		// (set) Token: 0x0600338B RID: 13195 RVA: 0x0011BDA4 File Offset: 0x00119FA4
		internal c0005c3 p000438
		{
			get
			{
				return this.f001a3d as c0005c3;
			}
			set
			{
				this.f001a3d = value;
			}
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x0600338C RID: 13196 RVA: 0x0011BDB0 File Offset: 0x00119FB0
		// (set) Token: 0x0600338D RID: 13197 RVA: 0x0011BDC0 File Offset: 0x00119FC0
		internal c0005c3 p000439
		{
			get
			{
				return this.f001a3e as c0005c3;
			}
			set
			{
				this.f001a3e = value;
			}
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x0011BDCC File Offset: 0x00119FCC
		internal override c000584 m000f32(c00057e p0)
		{
			return this.f000a35.m000f32(p0);
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x0011BDDC File Offset: 0x00119FDC
		internal override c000581 m0000f3()
		{
			return new c0005c4
			{
				p00022b = this.p00022b
			};
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x0011BDFC File Offset: 0x00119FFC
		internal override void m000152(c000583 p0)
		{
			if (p0 == null)
			{
				p0 = (this.f000a35.f001725 as c000583);
			}
			c00057e[] array = this.m0008dc(null, null);
			for (int i = array.Length - 1; i >= 0; i--)
			{
				array[i].f001a2f.m000f3e(array[i]);
			}
			c0005c4 c0005c = this.m0000f3() as c0005c4;
			p0.m000f4d(null, p0.f001a3d, c0005c);
			c000581[] array2 = base.m000f4f(null, null);
			for (int j = array2.Length - 1; j >= 0; j--)
			{
				array2[j].m000152(c0005c);
			}
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x0011BE88 File Offset: 0x0011A088
		internal override void m000f3d(c000583 p0)
		{
			if (p0 == null)
			{
				p0 = (this.f000a35.f001a3b as c000583);
			}
			c0005c4 c0005c = this.m0000f3() as c0005c4;
			p0.m000f4d(p0.f001a3e, null, c0005c);
			c000581[] array = base.m000f4f(null, null);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].m000f3d(c0005c);
			}
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x0011BEE4 File Offset: 0x0011A0E4
		internal override void m000f4d(c000581 p0, c000581 p1, c000581 p2)
		{
			this.m000f7a(this);
			base.m000f4d(p0, p1, p2);
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x0011BEF8 File Offset: 0x0011A0F8
		internal override void m000f4e(c000581 p0)
		{
			this.m000f7a(this);
			base.m000f4e(p0);
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x0011BF08 File Offset: 0x0011A108
		internal int m000fd2()
		{
			int num = 0;
			foreach (c0005c3 c0005c in base.m000f4f(null, null))
			{
				c000581[] array2 = c0005c.m000f4f(null, null);
				int num2 = 0;
				for (int j = 0; j < array2.Length - 1; j++)
				{
					num2 += ((c0005c1)array2[j]).p00022b.p00034e;
				}
				num = Math.Max(num, num2);
			}
			return num;
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x0011BF7C File Offset: 0x0011A17C
		internal override void m000f49()
		{
			for (c0005c3 c0005c = this.p000438; c0005c != null; c0005c = c0005c.p0003e8)
			{
				c0005c.m000f49();
			}
		}

		// Token: 0x06003396 RID: 13206 RVA: 0x0011BFA4 File Offset: 0x0011A1A4
		internal override void m000f4a()
		{
			for (c0005c3 c0005c = this.p000438; c0005c != null; c0005c = c0005c.p0003e8)
			{
				c0005c.m000f4a();
			}
		}

		// Token: 0x06003397 RID: 13207 RVA: 0x0011BFCC File Offset: 0x0011A1CC
		internal int m000fd3()
		{
			c000584 f001a2f = this.p000438.p0003fb.f001a2f;
			int num;
			if (enum000580.f000f2e == f001a2f.p0003e7)
			{
				c0005cd c0005cd = f001a2f as c0005cd;
				num = c0005cd.p0000e9;
				num -= c0005cd.p0003ff + c0005cd.p000401;
			}
			else if (enum000580.f000f31 == f001a2f.p0003e7)
			{
				c0005d4 c0005d = f001a2f as c0005d4;
				c0005aa p00022b = c0005d.p000212.p00022b;
				num = c0005d.p0000e9;
				if (1 < p00022b.p00034e && !p00022b.p00044c)
				{
					for (int i = 0; i < p00022b.p00034e; i++)
					{
						num = Math.Min(num, p00022b.p00044f[i]);
					}
				}
				num += this.m000fd4();
			}
			else
			{
				if (enum000580.f001a39 != f001a2f.p0003e7 && enum000580.f001a3a != f001a2f.p0003e7)
				{
					throw new NotImplementedException("Cannot compute width of " + f001a2f.ToString());
				}
				num = f001a2f.p0000e9 + this.m000fd4();
			}
			num -= this.p00022b.f0010da;
			return Math.Max(0, num);
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x0011C0D0 File Offset: 0x0011A2D0
		private int m000fd4()
		{
			return this.p000438.p000438.p00022b.p00066d + c0005d2.m001011(this.p000438.p000438, BorderType.Left) / 2 + this.p000438.p000439.p00020b.p00022b.p00066f + c0005d2.m001011(this.p000438.p000438, BorderType.Right) / 2;
		}

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06003399 RID: 13209 RVA: 0x0011C138 File Offset: 0x0011A338
		internal int p000422
		{
			get
			{
				if (-2147483648 == this.f001a8b)
				{
					this.m000f79();
				}
				return this.f001a8b;
			}
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x0600339A RID: 13210 RVA: 0x0011C154 File Offset: 0x0011A354
		// (set) Token: 0x0600339B RID: 13211 RVA: 0x0011C170 File Offset: 0x0011A370
		internal int p000423
		{
			get
			{
				if (-2147483648 == this.f001a8c)
				{
					this.m000f79();
				}
				return this.f001a8c;
			}
			set
			{
				this.f001a8c = value;
			}
		}

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x0600339C RID: 13212 RVA: 0x0011C17C File Offset: 0x0011A37C
		internal int[] p000464
		{
			get
			{
				if (this.f001acd == null)
				{
					int num = c0005c6.m000fe7(this);
					if (num == this.p00022b.p00034e)
					{
						foreach (int num2 in this.p00022b.p00044f)
						{
							if ((float)num2 <= 0f)
							{
								num = 0;
								break;
							}
						}
						if (0 < num)
						{
							this.f001acd = this.p00022b.p00044f;
						}
					}
					if (this.f001acd == null)
					{
						this.p000465.m000fd6();
						this.f001acd = new int[this.p000465.p00034e];
						for (int j = 0; j < this.f001acd.Length; j++)
						{
							int val = c000603.m00109c((float)this.p000465.m000f31(j).f000a46);
							this.f001acd[j] = Math.Max(0, val);
						}
						this.f001ace = null;
					}
				}
				return this.f001acd;
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x0600339D RID: 13213 RVA: 0x0011C264 File Offset: 0x0011A464
		private c0005c5 p000465
		{
			get
			{
				if (this.f001ace == null)
				{
					this.f001ace = new c0005c5(this);
				}
				return this.f001ace;
			}
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x0011C280 File Offset: 0x0011A480
		private void m000f79()
		{
			this.p000465.m000fd7();
			this.f001a8b = this.p000465.p000422;
			this.f001a8c = this.p000465.p000423;
		}

		// Token: 0x0600339F RID: 13215 RVA: 0x0011C2B0 File Offset: 0x0011A4B0
		internal void m000f7a(object p0)
		{
			if (this.p00022b == null || (p0 != this && !this.p00022b.f001f35))
			{
				return;
			}
			c000587 c = (c000587)base.m000f4c(enum000582.f000f2b);
			if (c == null)
			{
				return;
			}
			if (this.f001a4a == c.p000404)
			{
				return;
			}
			this.f001a4a = c.p000404;
			c000588 p = c.p000212;
			if (p != null)
			{
				p.p000408.m000fba(this, this, 3, null);
			}
		}

		// Token: 0x060033A0 RID: 13216 RVA: 0x0011C31C File Offset: 0x0011A51C
		object i0005b9.m000fc0(i0005b9 p0, int p1, object p2)
		{
			if (this.f000a35 == null)
			{
				return null;
			}
			c0005b5 p3 = base.m000f3f().p000408;
			if (p1 == 3 && this.m000fd5())
			{
				if (enum000582.f000f2e == this.f000a35.p0003fa)
				{
					((c0005c1)this.f000a35).p000422 = (((c0005c1)this.f000a35).p000423 = int.MinValue);
					c0005c4 c0005c = this.f000a35.f000a35.f000a35 as c0005c4;
					if (c0005c.p00022b.f001f35)
					{
						p3.m000fba(this, c0005c, 3, null);
					}
					else
					{
						p1 = 1;
					}
				}
				else
				{
					p1 = 1;
				}
			}
			if ((p1 & 1) != 0)
			{
				this.f001acd = null;
				for (c0005c3 c0005c2 = this.p000438; c0005c2 != null; c0005c2 = c0005c2.p0003e8)
				{
					for (c0005c1 c0005c3 = c0005c2.p000438; c0005c3 != null; c0005c3 = c0005c3.p0003e8)
					{
						for (c000581 c = c0005c3.f001a3d; c != null; c = c.f001725)
						{
							if (enum000582.f000f2c == c.p0003fa)
							{
								p3.m000fba(this, c as i0005b9, 1, null);
							}
							else if (enum000582.f000a31 == c.p0003fa)
							{
								for (c0005a0 c0005a = ((c00059f)c).p00041d; c0005a != null; c0005a = c0005a.p0003e8)
								{
									c0005a.m000f36();
								}
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060033A1 RID: 13217 RVA: 0x0011C464 File Offset: 0x0011A664
		private bool m000fd5()
		{
			if (-2147483648 == this.f001a8b || -2147483648 == this.f001a8c)
			{
				return true;
			}
			int num = this.f001a8b;
			int num2 = this.f001a8c;
			this.f001ace = null;
			this.f001a8b = (this.f001a8c = int.MinValue);
			return num != this.p000422 || num2 != this.p000423;
		}

		// Token: 0x040026AF RID: 9903
		private const int f001acb = 1;

		// Token: 0x040026B0 RID: 9904
		private const int f001acc = 3;

		// Token: 0x040026B1 RID: 9905
		private int f001a8b = int.MinValue;

		// Token: 0x040026B2 RID: 9906
		private int f001a8c = int.MinValue;

		// Token: 0x040026B3 RID: 9907
		private int[] f001acd;

		// Token: 0x040026B4 RID: 9908
		private c0005c5 f001ace;

		// Token: 0x040026B5 RID: 9909
		private int f001a4a = -1;
	}
}
