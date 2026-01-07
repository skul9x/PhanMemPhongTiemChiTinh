using System;
using System.Collections;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x0200051F RID: 1311
	internal class c00059f : c000581
	{
		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06003163 RID: 12643 RVA: 0x0011506C File Offset: 0x0011326C
		internal override enum000582 p0003fa
		{
			get
			{
				return enum000582.f000a31;
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06003164 RID: 12644 RVA: 0x00115070 File Offset: 0x00113270
		// (set) Token: 0x06003165 RID: 12645 RVA: 0x00115080 File Offset: 0x00113280
		internal c0005a0 p00041d
		{
			get
			{
				return this.f001a87 as c0005a0;
			}
			set
			{
				this.f001a87 = value;
			}
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06003166 RID: 12646 RVA: 0x0011508C File Offset: 0x0011328C
		// (set) Token: 0x06003167 RID: 12647 RVA: 0x0011509C File Offset: 0x0011329C
		internal c0005a0 p00041e
		{
			get
			{
				return this.f001a88 as c0005a0;
			}
			set
			{
				this.f001a88 = value;
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06003168 RID: 12648 RVA: 0x001150A8 File Offset: 0x001132A8
		// (set) Token: 0x06003169 RID: 12649 RVA: 0x001150B8 File Offset: 0x001132B8
		internal c00057a p00041f
		{
			get
			{
				return this.f001a89 as c00057a;
			}
			set
			{
				this.f001a89 = value;
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x0600316A RID: 12650 RVA: 0x001150C4 File Offset: 0x001132C4
		// (set) Token: 0x0600316B RID: 12651 RVA: 0x001150D4 File Offset: 0x001132D4
		internal c00057a p000420
		{
			get
			{
				return this.f001a8a as c00057a;
			}
			set
			{
				this.f001a8a = value;
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x0600316C RID: 12652 RVA: 0x001150E0 File Offset: 0x001132E0
		// (set) Token: 0x0600316D RID: 12653 RVA: 0x001150E8 File Offset: 0x001132E8
		internal override c00057e p0003fb
		{
			get
			{
				return this.f001a87;
			}
			set
			{
				this.f001a87 = value;
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x0600316E RID: 12654 RVA: 0x001150F4 File Offset: 0x001132F4
		// (set) Token: 0x0600316F RID: 12655 RVA: 0x001150FC File Offset: 0x001132FC
		internal override c00057e p0003fc
		{
			get
			{
				return this.f001a88;
			}
			set
			{
				this.f001a88 = value;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06003170 RID: 12656 RVA: 0x00115108 File Offset: 0x00113308
		// (set) Token: 0x06003171 RID: 12657 RVA: 0x00115118 File Offset: 0x00113318
		internal new c00058e p00022b
		{
			get
			{
				return base.p00022b as c00058e;
			}
			set
			{
				base.p00022b = value;
				this.m000f7a();
			}
		}

		// Token: 0x06003172 RID: 12658 RVA: 0x00115128 File Offset: 0x00113328
		internal void m000f6b(c00057a p0, c00057a p1)
		{
			if (p0 == null)
			{
				this.m000f6c(p0, p1);
			}
			else if (p1.p000238.p0001f6)
			{
				this.m000f6c(p0, p1);
			}
			else if (this.p000420 == null || this.p000420 == p0.p00020b)
			{
				this.m000f6c(p0, p1);
				this.m000f6d(p1);
				if (p1.p0003eb && p1.p00020b != null && !p1.p00020b.p000238.p0001f6)
				{
					p1.p00020b.p000212.m000f6d(p1.p00020b);
				}
				c00059f.m000962(p1);
			}
			else
			{
				c00057a p00020b = p0.p00020b;
				c00059f c00059f;
				if (p00020b != null && p00020b.p000212 == this)
				{
					this.m000634(p00020b);
					if (base.m00097b() != p1.p00028d)
					{
						c00059f = this.m000f6e(p1.p00028d, false);
					}
					else
					{
						c00059f = this;
					}
				}
				else if (p00020b == null)
				{
					c00059f = this.m000f6e(p1.p00028d, true);
				}
				else if (p00020b.p000238.p0001f6)
				{
					if (p00020b.p00028d == p1.p00028d)
					{
						c00059f = p00020b.p000212;
					}
					else
					{
						c00059f = p00020b.p000212.m000f6e(p1.p00028d, false);
					}
				}
				else
				{
					c00059f = p00020b.p000212.m000f6e(p1.p00028d, false);
				}
				c00059f.m000f6b(p0, p1);
			}
			c0005bb.m000fc8(base.m000f3f(), true);
		}

		// Token: 0x06003173 RID: 12659 RVA: 0x00115284 File Offset: 0x00113484
		internal void m000f6c(c00057a p0, c00057a p1)
		{
			p1.p0003e8 = p0;
			p1.p00020b = ((p0 == null) ? null : p0.p00020b);
			if (p1.p0003e8 != null)
			{
				p1.p0003e8.p00020b = p1;
			}
			if (p1.p00020b != null)
			{
				p1.p00020b.p0003e8 = p1;
			}
			if (this.p00041f == null || this.p00041f.p00020b == p1)
			{
				this.p00041f = p1;
			}
			if (this.p000420 == null || this.p000420.p0003e8 == p1)
			{
				this.p000420 = p1;
			}
			p1.p000212 = this;
			this.m000f32(p1).m000f41(p1);
			p1.m0013ba();
			p1.m0013bb();
			this.m000f7a();
		}

		// Token: 0x06003174 RID: 12660 RVA: 0x00115334 File Offset: 0x00113534
		internal void m000f6d(c00057a p0)
		{
			if (p0.p000238 == 21537)
			{
				return;
			}
			if (p0.p000238.p0001f7)
			{
				if (this.f001725 != null)
				{
					this.f000a35.m000634(this);
					return;
				}
			}
			else
			{
				if (p0.p000238.p0001f9 && this.f001725 != null)
				{
					this.f000a35.m000634(this);
				}
				if (p0.p000238.p0001fa && this.f000a35.f001725 != null)
				{
					this.f000a35.f000a35.m000634(this.f000a35);
				}
				if (p0.p000238.p0001fb && this.f000a35.f000a35.f001725 != null)
				{
					this.f000a35.f000a35.f000a35.m000634(this.f000a35.f000a35);
				}
			}
		}

		// Token: 0x06003175 RID: 12661 RVA: 0x0011541C File Offset: 0x0011361C
		internal static void m000962(c00057a p0)
		{
			if (p0.p000238.p0001f8)
			{
				p0.p000212.p00022b = p0.p000662;
			}
			if (!p0.p000238.p0001f7)
			{
				if (p0.p000238.p0001f9 && !p0.p000238.p0001fa)
				{
					((c0005c1)p0.p000212.f000a35).p00022b = p0.p000180;
				}
				if (p0.p000238.p0001fa)
				{
					((c0005c3)p0.p000212.f000a35.f000a35).p00022b = p0.p00017f;
				}
				if (p0.p000238.p0001fb)
				{
					((c0005c4)p0.p000212.f000a35.f000a35.f000a35).p00022b = p0.p0000ba;
				}
			}
			else
			{
				((c000585)p0.p000212.m000f4c(enum000582.f000f2b)).p00022b = p0.p000663;
			}
			p0.m0013bd();
		}

		// Token: 0x06003176 RID: 12662 RVA: 0x00115524 File Offset: 0x00113724
		internal c00059f m000f6e(int p0, bool p1)
		{
			c00059f c00059f = this.m0000f3() as c00059f;
			int num = base.m00097b();
			if (p0 == num)
			{
				this.f000a35.m000f4d(p1 ? this.f001a3b : this, null, c00059f);
			}
			else if (p0 > num)
			{
				c000583 c = this.m000f71(p0 - num, p1);
				c.m000f4d(null, null, c00059f);
			}
			else
			{
				c000581 c2 = this.m000f6f(num - p0, p1);
				c2.f000a35.m000f4d(p1 ? c2.f001a3b : c2, null, c00059f);
			}
			return c00059f;
		}

		// Token: 0x06003177 RID: 12663 RVA: 0x001155A4 File Offset: 0x001137A4
		internal c000581 m000f6f(int p0, bool p1)
		{
			c000581 c = this;
			c000583 f000a = c.f000a35;
			while (0 < p0)
			{
				c = c00059f.m000f70(ref f000a, c, p1);
				c = c00059f.m000f70(ref f000a, c, p1);
				c = c00059f.m000f70(ref f000a, c, p1);
				p0--;
			}
			c00059f.m000f70(ref f000a, c, p1);
			return c;
		}

		// Token: 0x06003178 RID: 12664 RVA: 0x001155F0 File Offset: 0x001137F0
		private static c000581 m000f70(ref c000583 p0, c000581 p1, bool p2)
		{
			if ((p1.f001725 != null && !p2) || (p1.f001a3b != null && p2))
			{
				p0.m000634(p2 ? p1.f001a3b : p1);
			}
			p1 = p0;
			p0 = p1.f000a35;
			return p1;
		}

		// Token: 0x06003179 RID: 12665 RVA: 0x00115628 File Offset: 0x00113828
		internal c0005c1 m000f71(int p0, bool p1)
		{
			c000581 p2 = p1 ? this.f001a3b : this;
			c000583 c = this.f000a35;
			c000583 c2 = null;
			while (0 < p0)
			{
				c2 = new c0005c4();
				c.m000f4d(p2, null, c2);
				c = c2;
				p2 = null;
				c2 = new c0005c3();
				c.m000f4d(p2, null, c2);
				c = c2;
				c2 = new c0005c1();
				c.m000f4d(p2, null, c2);
				c = c2;
				p0--;
			}
			return c2 as c0005c1;
		}

		// Token: 0x0600317A RID: 12666 RVA: 0x00115694 File Offset: 0x00113894
		internal c00059f m000634(c00057a p0)
		{
			if (p0.p0003e8 == null || this != p0.p0003e8.p000212)
			{
				return this;
			}
			c0005bb.m000fc8(base.m000f3f(), true);
			if (p0.p000288.p0003fc != p0)
			{
				p0.p000288.m000634(p0);
			}
			c00059f c00059f = this.m0000f3() as c00059f;
			this.f000a35.m000f4d(this, null, c00059f);
			this.p00041e = p0.p000288;
			c00057e[] array = this.m0008dc(p0.p0003e8.p000288, null);
			foreach (c00057e c00057e in array)
			{
				c00057e.f000a35 = c00059f;
			}
			c00059f.p00041d = (array[0] as c0005a0);
			c00059f.p00041e = (array[array.Length - 1] as c0005a0);
			p0.p000288.p0003e8 = null;
			p0.p0003e8.p000288.p00020b = null;
			this.p000420 = p0;
			array = this.m0008dc(p0.p0003e8, null);
			foreach (c00057e c00057e2 in array)
			{
				c00057e2.f000a35 = c00059f;
			}
			c00059f.p00041f = (array[0] as c00057a);
			c00059f.p000420 = (array[array.Length - 1] as c00057a);
			c0005bb.m000fc8(base.m000f3f(), true);
			return c00059f;
		}

		// Token: 0x0600317B RID: 12667 RVA: 0x001157DC File Offset: 0x001139DC
		internal void m000f72(c00057a p0)
		{
			if (p0 == this.p00041f)
			{
				this.p00041f = ((this.p00041f.p0003e8 != null && this == this.p00041f.p0003e8.p000212) ? this.p00041f.p0003e8 : null);
			}
			if (p0 == this.p000420)
			{
				this.p000420 = ((this.p000420.p00020b != null && this == this.p000420.p00020b.p000212) ? this.p000420.p00020b : null);
			}
			if (p0.p00020b != null)
			{
				p0.p00020b.p0003e8 = p0.p0003e8;
			}
			if (p0.p0003e8 != null)
			{
				p0.p0003e8.p00020b = p0.p00020b;
			}
			p0.p000212 = null;
			if (this.p00041f == null)
			{
				this.m000071();
			}
		}

		// Token: 0x0600317C RID: 12668 RVA: 0x001158AC File Offset: 0x00113AAC
		internal override void m000f3e(c00057e p0)
		{
			if (p0.p0003e7 == enum000580.f001a37)
			{
				this.m000f72(p0 as c00057a);
				return;
			}
			base.m000f3e(p0);
		}

		// Token: 0x0600317D RID: 12669 RVA: 0x001158CC File Offset: 0x00113ACC
		internal override void m000071()
		{
			if (this.f000a35 != null && enum000582.f000f2e == this.f000a35.p0003fa && this.f001a3b != null && enum000582.f000f2c == this.f001a3b.p0003fa && this.f001725 != null && this.f001725.p0003ec)
			{
				c00059f c00059f = this.f001725 as c00059f;
				if (c00059f != null && !c00059f.p00003f && c00059f.p0003fb == c00059f.p0003fc)
				{
					c0005a0 p00041d = c00059f.p00041d;
					if (p00041d != null && p00041d.p000212 != null && !p00041d.p00003f && p00041d.p0003fb == p00041d.p0003fc && p00041d.p0003fb.p000238 == 21577)
					{
						p00041d.m000f36();
					}
				}
			}
			base.m000071();
		}

		// Token: 0x0600317E RID: 12670 RVA: 0x001159A4 File Offset: 0x00113BA4
		internal override c000584 m000f32(c00057e p0)
		{
			if (p0.p0003e7 == enum000580.f001a37)
			{
				return this.m000f73(p0 as c00057a);
			}
			if (p0.p0003e7 == enum000580.f000f32)
			{
				return this.m000f74(p0 as c0005a0);
			}
			throw new ArgumentException();
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x001159D8 File Offset: 0x00113BD8
		internal c000584 m000f73(c00057a p0)
		{
			c00057e c00057e = base.m000f44(p0) as c00057a;
			c00057e c00057e2 = base.m000f43(p0) as c00057a;
			if (c00057e != null && !((c00057a)c00057e).p000238.p0001f0)
			{
				return c00057e.f001a2f;
			}
			if (c00057e2 != null && p0.p000238.p0001f6)
			{
				return c00057e2.f001a2f;
			}
			if (c00057e != null)
			{
				c00057e = c00057e.f001a2f;
			}
			if (c00057e2 != null)
			{
				c00057e2 = c00057e2.f001a2f;
			}
			c0005a0 c0005a = new c0005a0();
			this.m000f41(c00057e, c00057e2, c0005a, true);
			return c0005a;
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x00115A60 File Offset: 0x00113C60
		internal c000584 m000f74(c0005a0 p0)
		{
			c00057e c00057e;
			if ((c00057e = base.m000f44(p0)) != null)
			{
				return c00057e.f001a2f;
			}
			if ((c00057e = base.m000f43(p0)) != null)
			{
				return c00057e.f001a2f;
			}
			return this.f000a35.m000f32(p0);
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x00115AA0 File Offset: 0x00113CA0
		internal void m000f75()
		{
			c00057a p0003e = this.p000420.p0003e8;
			if (p0003e == null)
			{
				return;
			}
			c000581[] array = this.m000f78();
			c000581[] array2 = p0003e.p000212.m000f78();
			int num = 0;
			if (array[num] != array2[num] && !this.p000420.p000238.p0001f7)
			{
				array[num].m000909();
			}
			num++;
			if (5 < array.Length)
			{
				while (num < array.Length - 4 && num < array2.Length - 1)
				{
					if (array[num] != array2[num])
					{
						array[num].m000909();
					}
					num++;
				}
				int num2 = array2.Length - 1;
			}
			if (2 < array.Length && num < array2.Length - 1)
			{
				if (array[num] != array2[num] && !this.p000420.p000238.p0001fb)
				{
					array[num].m000909();
				}
				num++;
				if (array[num] != array2[num] && !this.p000420.p000238.p0001fa)
				{
					array[num].m000909();
				}
				num++;
				if (array[num] != array2[num] && !this.p000420.p000238.p0001f9)
				{
					array[num].m000909();
				}
				num++;
			}
			if (array[num] != array2[num] && !this.p000420.p000238.p0001f8)
			{
				array[num].m000909();
			}
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x00115BE8 File Offset: 0x00113DE8
		internal c00059f m000f76()
		{
			if (this.p00041f.p00020b == null)
			{
				return null;
			}
			return this.p00041f.p00020b.p000212;
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x00115C0C File Offset: 0x00113E0C
		internal static c00059f m000f77(c000581 p0)
		{
			while (p0 != null && enum000582.f000a31 != p0.p0003fa)
			{
				c000583 c = p0 as c000583;
				p0 = c.f001a3d;
			}
			return p0 as c00059f;
		}

		// Token: 0x06003184 RID: 12676 RVA: 0x00115C3C File Offset: 0x00113E3C
		internal c000581[] m000f78()
		{
			ArrayList arrayList = new ArrayList();
			for (c000581 c = this; c != null; c = c.f000a35)
			{
				arrayList.Add(c);
			}
			c000581[] array = new c000581[arrayList.Count - 1];
			arrayList.CopyTo(0, array, 0, arrayList.Count - 1);
			Array.Reverse(array);
			return array;
		}

		// Token: 0x06003185 RID: 12677 RVA: 0x00115C8C File Offset: 0x00113E8C
		internal override c000581 m0000f3()
		{
			return new c00059f
			{
				p00022b = this.p00022b
			};
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06003186 RID: 12678 RVA: 0x00115CAC File Offset: 0x00113EAC
		internal override bool p00003f
		{
			get
			{
				return this.p00041f == null && null == this.p00041d;
			}
		}

		// Token: 0x06003187 RID: 12679 RVA: 0x00115CC4 File Offset: 0x00113EC4
		internal override void m000909()
		{
			if (this.f001725 == null)
			{
				return;
			}
			if (this.f001725.p0003fa != this.p0003fa)
			{
				return;
			}
			if (this.p000420 != null && this.p000420.p000238.p0001f8)
			{
				return;
			}
			c00059f c00059f = this.f001725 as c00059f;
			while (c00059f.p00041d != null)
			{
				c00059f.p00041d.m000071();
			}
			c00057a c00057a = c00059f.p000420;
			for (;;)
			{
				c00057a.p000212 = this;
				c00057a.p000288 = null;
				if (c00057a.p00020b == this.p000420)
				{
					break;
				}
				c00057a = c00057a.p00020b;
			}
			this.p000420 = c00059f.p000420;
			while (c00057a != null && this == c00057a.p000212)
			{
				c0005a0 c0005a = this.m000f32(c00057a) as c0005a0;
				c0005a.m000f41(c00057a);
				c00057a = c00057a.p0003e8;
			}
			c00058e p00022b = (this.f001725 as c00059f).p00022b;
			this.f001725.m000071();
			this.p00022b = p00022b;
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06003188 RID: 12680 RVA: 0x00115DB4 File Offset: 0x00113FB4
		internal bool p000421
		{
			get
			{
				return this.p000420.p000238.p0001f7;
			}
		}

		// Token: 0x06003189 RID: 12681 RVA: 0x00115DD4 File Offset: 0x00113FD4
		internal override void m000f48()
		{
			while (this.p00041d != null)
			{
				c0005a0 p00041d = this.p00041d;
				while (p00041d.p0003fb != null)
				{
					p00041d.m000f3e(p00041d.p0003fb);
				}
			}
			c00057a c00057a = this.p000420;
			while (c00057a != null && c00057a.p000288 == null)
			{
				this.m000f32(c00057a).m000f41(c00057a);
				c00057a = c00057a.p00020b;
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x0600318A RID: 12682 RVA: 0x00115E30 File Offset: 0x00114030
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

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x0600318B RID: 12683 RVA: 0x00115E4C File Offset: 0x0011404C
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
		}

		// Token: 0x0600318C RID: 12684 RVA: 0x00115E68 File Offset: 0x00114068
		private void m000f79()
		{
			c0005ca c0005ca = new c0005ca(this);
			c0005ca.m000fe9();
			this.f001a8b = (int)c000603.m00109d(c0005ca.p000422);
			this.f001a8c = (int)c000603.m00109d(c0005ca.p000423);
		}

		// Token: 0x0600318D RID: 12685 RVA: 0x00115EA8 File Offset: 0x001140A8
		internal void m000f7a()
		{
			if (this.f000a35 != null && enum000582.f000f2e == this.f000a35.p0003fa)
			{
				this.f001a8b = (this.f001a8c = int.MinValue);
				((c0005c1)this.f000a35).m000f7a();
			}
		}

		// Token: 0x0600318E RID: 12686 RVA: 0x00115EF0 File Offset: 0x001140F0
		internal override void m000f47(out int p0, out int p1)
		{
			p0 = this.p00041d.p000193;
			p1 = this.p00041e.m000f7e();
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x0600318F RID: 12687 RVA: 0x00115F0C File Offset: 0x0011410C
		internal bool p000424
		{
			get
			{
				return this.f001a3b != null && enum000582.f000a31 == this.f001a3b.p0003fa && ((c00059f)this.f001a3b).p000425;
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06003190 RID: 12688 RVA: 0x00115F38 File Offset: 0x00114138
		internal bool p000425
		{
			get
			{
				if (this.p000420.p000238.p0001f3)
				{
					return false;
				}
				if (this.f001725 == null)
				{
					return false;
				}
				if (enum000582.f000a31 != this.f001725.p0003fa)
				{
					return false;
				}
				c00059f c00059f = (c00059f)this.f001725;
				if (c00059f.p00041f.p000238.p00040a)
				{
					return false;
				}
				c00058e p00022b = c00059f.p00022b;
				if (p00022b.p0005d3 != this.p00022b.p0005d3 || p00022b.p0005d5 != this.p00022b.p0005d5)
				{
					return false;
				}
				for (int i = 0; i <= 3; i++)
				{
					if (this.p00022b.p000452.get_p000013((BorderType)i) != p00022b.p000452.get_p000013((BorderType)i))
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06003191 RID: 12689 RVA: 0x00115FFC File Offset: 0x001141FC
		internal bool p000426
		{
			get
			{
				return this.p00041f == this.p000420 && this.p00041f.p000238.p00040a;
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06003192 RID: 12690 RVA: 0x0011602C File Offset: 0x0011422C
		internal bool p000427
		{
			get
			{
				return this.p00022b.p000452.get_p000013(BorderType.Left).p000235 || this.p00022b.p000452.get_p000013(BorderType.Right).p000235 || 0 < this.p00041d.p00021f.p0000e9 || 0 < this.p00041e.p000220.p0000e9;
			}
		}

		// Token: 0x04002641 RID: 9793
		private c00057e f001a87;

		// Token: 0x04002642 RID: 9794
		private c00057e f001a88;

		// Token: 0x04002643 RID: 9795
		internal c00057e f001a89;

		// Token: 0x04002644 RID: 9796
		internal c00057e f001a8a;

		// Token: 0x04002645 RID: 9797
		private int f001a8b = int.MinValue;

		// Token: 0x04002646 RID: 9798
		private int f001a8c = int.MinValue;
	}
}
