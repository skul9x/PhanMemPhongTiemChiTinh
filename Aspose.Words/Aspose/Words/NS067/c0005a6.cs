using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS027;
using Aspose.Words.NS068;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000526 RID: 1318
	internal class c0005a6 : c000584
	{
		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x0600322B RID: 12843 RVA: 0x00118010 File Offset: 0x00116210
		internal override enum000580 p0003e7
		{
			get
			{
				return enum000580.f000f30;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x0600322C RID: 12844 RVA: 0x00118014 File Offset: 0x00116214
		// (set) Token: 0x0600322D RID: 12845 RVA: 0x00118024 File Offset: 0x00116224
		internal new c0005a6 p0003e8
		{
			get
			{
				return base.p0003e8 as c0005a6;
			}
			set
			{
				base.p0003e8 = value;
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x0600322E RID: 12846 RVA: 0x00118030 File Offset: 0x00116230
		// (set) Token: 0x0600322F RID: 12847 RVA: 0x00118040 File Offset: 0x00116240
		internal new c0005a6 p00020b
		{
			get
			{
				return base.p00020b as c0005a6;
			}
			set
			{
				base.p00020b = value;
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06003230 RID: 12848 RVA: 0x0011804C File Offset: 0x0011624C
		// (set) Token: 0x06003231 RID: 12849 RVA: 0x0011805C File Offset: 0x0011625C
		internal c0005d4 p0003fb
		{
			get
			{
				return this.f001a3f as c0005d4;
			}
			set
			{
				this.f001a3f = value;
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06003232 RID: 12850 RVA: 0x00118068 File Offset: 0x00116268
		// (set) Token: 0x06003233 RID: 12851 RVA: 0x00118078 File Offset: 0x00116278
		internal c0005d4 p0003fc
		{
			get
			{
				return this.f001a40 as c0005d4;
			}
			set
			{
				this.f001a40 = value;
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06003234 RID: 12852 RVA: 0x00118084 File Offset: 0x00116284
		// (set) Token: 0x06003235 RID: 12853 RVA: 0x0011808C File Offset: 0x0011628C
		internal c0005a7 p000017
		{
			get
			{
				return this.f00003e;
			}
			set
			{
				this.f00003e = value;
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06003236 RID: 12854 RVA: 0x00118098 File Offset: 0x00116298
		internal bool p00043b
		{
			get
			{
				return this.p000017 == null || this.p000017.p000201;
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06003237 RID: 12855 RVA: 0x001180B0 File Offset: 0x001162B0
		// (set) Token: 0x06003238 RID: 12856 RVA: 0x001180B8 File Offset: 0x001162B8
		internal c0005a7 p00043c
		{
			get
			{
				return this.f001a9a;
			}
			set
			{
				this.f001a9a = value;
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06003239 RID: 12857 RVA: 0x001180C4 File Offset: 0x001162C4
		internal bool p00043d
		{
			get
			{
				return this.p00043c == null || this.p00043c.p000201;
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x0600323A RID: 12858 RVA: 0x001180DC File Offset: 0x001162DC
		internal int p000306
		{
			get
			{
				if (!this.p00043b)
				{
					return Math.Max(this.p000017.p000174, this.p000212.p000306);
				}
				return this.p000212.p000306;
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x0600323B RID: 12859 RVA: 0x00118110 File Offset: 0x00116310
		internal int p000307
		{
			get
			{
				if (!this.p00043d)
				{
					return Math.Min(this.p00043c.p0003ee, this.p000212.p000307);
				}
				return this.p000212.p000307;
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x0600323C RID: 12860 RVA: 0x00118144 File Offset: 0x00116344
		internal c0005d4 p00043e
		{
			get
			{
				return this.p0003fb;
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x0600323D RID: 12861 RVA: 0x0011814C File Offset: 0x0011634C
		internal c0005d4 p00043f
		{
			get
			{
				if (this.p0003fc != null)
				{
					return this.p0003fc.f000a2e;
				}
				return null;
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x0600323E RID: 12862 RVA: 0x00118164 File Offset: 0x00116364
		// (set) Token: 0x0600323F RID: 12863 RVA: 0x00118174 File Offset: 0x00116374
		internal c000585 p000212
		{
			get
			{
				return this.f000a35 as c000585;
			}
			set
			{
				this.f000a35 = value;
			}
		}

		// Token: 0x06003240 RID: 12864 RVA: 0x00118180 File Offset: 0x00116380
		internal override void m000f41(c00057e p0)
		{
			this.m000f36();
			c0005d4 c0005d = (c0005d4)p0;
			c0005d.p000288 = this;
			if (this.p0003fb == null || c0005d.m000f29() == this.p0003fb)
			{
				this.p0003fb = c0005d;
			}
			if (this.p0003fc == null || c0005d.m000f2a() == this.p0003fc)
			{
				this.p0003fc = c0005d;
			}
			if (c0005d.p000476)
			{
				if (this.p00043e != null)
				{
					this.p000212 = this.p00043e.p000212;
				}
				if (c0005d.p000212.p000614 == c0005d)
				{
					c0005d.p000212.p000436 = this;
				}
				if (c0005d.p000212.p000437 == null)
				{
					c0005d.p000212.p000437 = this;
				}
			}
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x00118230 File Offset: 0x00116430
		internal override void m000f3e(c00057e p0)
		{
			this.m000f36();
			c0005d4 c0005d = p0 as c0005d4;
			c0005d4 f000a2e = c0005d.f000a2e;
			if (f000a2e.p00047f)
			{
				c0005d4 c0005d2 = f000a2e.m001021(true);
				if (c0005d2 != null && !c0005d2.p0003f7 && c0005d2.p000212 != f000a2e.p000212 && c0005d2.p000212.p000679)
				{
					c0005d2.m000f36();
				}
				if (c0005d2 != null && this != c0005d2.p000288)
				{
					c0005d2 = null;
				}
				c0005d4 c0005d3 = f000a2e.m001022(true);
				if (c0005d3 != null && this != c0005d3.p000288)
				{
					c0005d3 = null;
				}
				if (f000a2e == this.p00043f)
				{
					this.p0003fc = ((c0005d3 != null) ? c0005d3.m001024() : null);
				}
				if (f000a2e == this.p00043e)
				{
					this.p0003fb = c0005d2;
				}
				if (this.p00043e != null)
				{
					this.p000212 = this.p00043e.p000212;
				}
				if (f000a2e.p000212.p000436 == this)
				{
					f000a2e.p000212.p000436 = ((this.p0003e8 != null && this.p0003e8.p000212 == f000a2e.p000212) ? this.p0003e8 : null);
				}
				if (f000a2e.p000212.p000437 == this)
				{
					f000a2e.p000212.p000437 = ((this.p00020b != null && f000a2e.p000212.p000436 != null) ? this.p00020b : null);
				}
				c0005d4[] array = f000a2e.m001023();
				foreach (c0005d4 c0005d4 in array)
				{
					c0005d4.p000288 = null;
				}
				if (this.p00043e == null)
				{
					this.m000071();
				}
			}
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x001183A8 File Offset: 0x001165A8
		internal override c000584 m000634(c00057e p0)
		{
			c0005d4 f000a2e = ((c0005d4)p0).f000a2e;
			c0005d4 p = f000a2e.m001021(true);
			this.p0003fc = f000a2e.m001024();
			c0005a6 c0005a = new c0005a6();
			c00057e[] array = this.m0008dc(p, null);
			foreach (c0005d4 c0005d in array)
			{
				c0005d.m000f36();
				c0005d.p000288 = c0005a;
			}
			c0005a.p0003fb = (c0005d4)array[0];
			c0005a.p0003fc = (c0005d4)array[array.Length - 1];
			c0005a.p000212 = c0005a.p0003fb.p000212;
			foreach (c0005d4 c0005d2 in array)
			{
				if (c0005d2.p000476)
				{
					c0005d2.p000212.p000436 = c0005d2.p000212.p000614.p000288;
					c0005d2.p000212.p000437 = c0005d2.p000212.p000615.p000288;
					c0005d2.p000212.m000f45();
				}
			}
			c0005a.p0003fb.p000212.m000f41(this, null, c0005a, true);
			return c0005a;
		}

		// Token: 0x06003243 RID: 12867 RVA: 0x001184CC File Offset: 0x001166CC
		internal c0005d4[] m000fa6(c0005d4 p0, c0005d4 p1)
		{
			if (p0 == null)
			{
				p0 = this.p00043e;
			}
			ArrayList arrayList = new ArrayList();
			while (p0 != null && this == p0.p000288)
			{
				arrayList.Add(p0);
				if (p0 == p1)
				{
					break;
				}
				p0 = p0.m001021(true);
			}
			return arrayList.ToArray(typeof(c0005d4)) as c0005d4[];
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06003244 RID: 12868 RVA: 0x00118524 File Offset: 0x00116724
		internal bool p000421
		{
			get
			{
				return this.p000212.p000437 == this;
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06003245 RID: 12869 RVA: 0x00118534 File Offset: 0x00116734
		internal override bool p0003f5
		{
			get
			{
				return null == this.p00020b;
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06003246 RID: 12870 RVA: 0x00118540 File Offset: 0x00116740
		internal override bool p0003f4
		{
			get
			{
				return null == this.p0003e8;
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06003247 RID: 12871 RVA: 0x0011854C File Offset: 0x0011674C
		internal override int p0000e9
		{
			get
			{
				return base.p0000e9 = this.p000212.p00022b.p000444;
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06003248 RID: 12872 RVA: 0x00118574 File Offset: 0x00116774
		internal override int p0000b3
		{
			get
			{
				return base.p0000b3 = this.p000212.p00022b.p000445;
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06003249 RID: 12873 RVA: 0x0011859C File Offset: 0x0011679C
		internal override int p0003ed
		{
			get
			{
				return base.p0003ed = 0;
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x001185B4 File Offset: 0x001167B4
		internal override int p0003ee
		{
			get
			{
				return base.p0003ee = (base.p0003eb ? 0 : this.p00020b.p000174);
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x0600324B RID: 12875 RVA: 0x001185E0 File Offset: 0x001167E0
		// (set) Token: 0x0600324C RID: 12876 RVA: 0x001185FC File Offset: 0x001167FC
		internal c0002e4 p000440
		{
			get
			{
				if (this.f001a9b == null)
				{
					this.f001a9b = new c0002e4();
				}
				return this.f001a9b;
			}
			set
			{
				this.f001a9b = value;
			}
		}

		// Token: 0x0600324D RID: 12877 RVA: 0x00118608 File Offset: 0x00116808
		internal override Point m000f33()
		{
			return base.p0003f1;
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x0600324E RID: 12878 RVA: 0x00118610 File Offset: 0x00116810
		// (set) Token: 0x0600324F RID: 12879 RVA: 0x00118700 File Offset: 0x00116900
		internal ArrayList[] p000441
		{
			get
			{
				if (this.f0000d2 == null)
				{
					this.f0000d2 = new ArrayList[]
					{
						new ArrayList(),
						new ArrayList(),
						new ArrayList()
					};
					if (!this.p00043b)
					{
						c0005a6.m000fa7((c000584)this.p000017.f001a9c, this.f0000d2[0], this.f0000d2[1]);
					}
					if (!this.p00043d)
					{
						c0005a6.m000fa7((c000584)this.p00043c.f001a9c, this.f0000d2[0], this.f0000d2[1]);
					}
					this.f0000d2[0].Sort();
					this.f0000d2[1].Sort();
					ArrayList arrayList = new ArrayList();
					c0005a6.m000fa7(this, arrayList, this.f0000d2[2]);
					arrayList.Sort();
					this.f0000d2[1].AddRange(arrayList);
					this.f0000d2[2].Sort();
				}
				return this.f0000d2;
			}
			set
			{
				this.f0000d2 = value;
			}
		}

		// Token: 0x06003250 RID: 12880 RVA: 0x0011870C File Offset: 0x0011690C
		internal static void m000fa7(c000584 p0, ArrayList p1, ArrayList p2)
		{
			if (p0 == null)
			{
				return;
			}
			c00057e[] array = p0.m0008dc(null, null);
			if (p0.p0003e7 != enum000580.f000f32)
			{
				foreach (c00057e c00057e in array)
				{
					c0005a6.m000fa7((c000584)c00057e, p1, p2);
				}
				return;
			}
			foreach (c00057a c00057a in array)
			{
				if (c00057a.p000238 == 25604 && c00057a.p00027b.p000326 != WrapType.Inline)
				{
					if (c00057a.p00027b.p000659 >= 0)
					{
						p2.Add(c00057a);
					}
					else
					{
						p1.Add(c00057a);
					}
				}
			}
		}

		// Token: 0x06003251 RID: 12881 RVA: 0x001187BC File Offset: 0x001169BC
		internal override void m000f36()
		{
			this.f0000d2 = null;
			base.m000f36();
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06003252 RID: 12882 RVA: 0x001187CC File Offset: 0x001169CC
		// (set) Token: 0x06003253 RID: 12883 RVA: 0x001189A8 File Offset: 0x00116BA8
		internal override c0005eb p0003f6
		{
			get
			{
				if (base.p0003f6 == null)
				{
					c0005ee c0005ee = new c0005ee(c000603.m00109b(base.p00013c));
					ArrayList arrayList = new ArrayList();
					foreach (object obj in this.p000441[0])
					{
						c0005ac c0005ac = (c0005ac)obj;
						arrayList.Add(c0005ac.p0003f6);
					}
					if (!this.p00043b)
					{
						arrayList.Add(this.p000017.f001a9c.p0003f6);
					}
					if (!this.p00043d)
					{
						arrayList.Add(this.p00043c.f001a9c.p0003f6);
					}
					foreach (object obj2 in this.p000441[1])
					{
						c0005ac c0005ac2 = (c0005ac)obj2;
						arrayList.Add(c0005ac2.p0003f6);
					}
					arrayList.AddRange(c0005a8.m000fa8(this));
					foreach (object obj3 in this.p000441[2])
					{
						c0005ac c0005ac3 = (c0005ac)obj3;
						arrayList.Add(c0005ac3.p0003f6);
					}
					c0002d2 c0002d = c0005a8.m000fae(this);
					if (c0002d != null)
					{
						c0005f9 value = c0005a8.m000faf(c0002d);
						if (c0002d.p000234)
						{
							arrayList.Add(value);
						}
						else
						{
							arrayList.Insert(0, value);
						}
					}
					c0005ee.m001073(arrayList.ToArray(typeof(c0005eb)) as c0005eb[]);
					base.p0003f6 = c0005ee;
				}
				return base.p0003f6;
			}
			set
			{
				base.p0003f6 = value;
				if (value == null && this.f0000d2 != null)
				{
					for (int i = 0; i < 3; i++)
					{
						foreach (object obj in this.f0000d2[i])
						{
							c0005ac c0005ac = (c0005ac)obj;
							c0005ac.p0003f6 = null;
						}
					}
				}
			}
		}

		// Token: 0x0400265A RID: 9818
		private c0005a7 f00003e;

		// Token: 0x0400265B RID: 9819
		private c0005a7 f001a9a;

		// Token: 0x0400265C RID: 9820
		private c0002e4 f001a9b;

		// Token: 0x0400265D RID: 9821
		private ArrayList[] f0000d2;
	}
}
