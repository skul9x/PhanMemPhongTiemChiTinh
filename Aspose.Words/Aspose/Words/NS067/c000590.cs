using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Text;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000515 RID: 1301
	internal class c000590 : c000592
	{
		// Token: 0x060030D8 RID: 12504 RVA: 0x001135E0 File Offset: 0x001117E0
		internal c000590(c000589 cacheContext, c000591 measureContext) : base(cacheContext)
		{
			this.f001f65 = measureContext;
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x001135F0 File Offset: 0x001117F0
		static c000590()
		{
			FontFamily[] families = new InstalledFontCollection().Families;
			foreach (FontFamily fontFamily in families)
			{
				c000590.f001f67[fontFamily.Name] = fontFamily;
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x060030DA RID: 12506 RVA: 0x00113638 File Offset: 0x00111838
		// (set) Token: 0x060030DB RID: 12507 RVA: 0x00113640 File Offset: 0x00111840
		internal string p0000a1
		{
			get
			{
				return this.f00055e;
			}
			set
			{
				base.m000f60();
				this.f00055e = c000286.m000862(value);
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x060030DC RID: 12508 RVA: 0x00113654 File Offset: 0x00111854
		// (set) Token: 0x060030DD RID: 12509 RVA: 0x0011365C File Offset: 0x0011185C
		internal string p00068a
		{
			get
			{
				return this.f0015ce;
			}
			set
			{
				base.m000f60();
				this.f0015ce = c000286.m000862(value);
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060030DE RID: 12510 RVA: 0x00113670 File Offset: 0x00111870
		// (set) Token: 0x060030DF RID: 12511 RVA: 0x00113678 File Offset: 0x00111878
		internal int p00013c
		{
			get
			{
				return this.f00010d;
			}
			set
			{
				base.m000f60();
				this.f00010d = value;
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060030E0 RID: 12512 RVA: 0x00113688 File Offset: 0x00111888
		// (set) Token: 0x060030E1 RID: 12513 RVA: 0x00113690 File Offset: 0x00111890
		internal FontStyle p0000ce
		{
			get
			{
				return this.f0006f4;
			}
			set
			{
				base.m000f60();
				this.f0006f4 = value;
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x060030E2 RID: 12514 RVA: 0x001136A0 File Offset: 0x001118A0
		// (set) Token: 0x060030E3 RID: 12515 RVA: 0x001136A8 File Offset: 0x001118A8
		internal Color p0000e8
		{
			get
			{
				return this.f000105;
			}
			set
			{
				base.m000f60();
				this.f000105 = c000590.m0013d7(value);
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x060030E4 RID: 12516 RVA: 0x001136BC File Offset: 0x001118BC
		// (set) Token: 0x060030E5 RID: 12517 RVA: 0x001136C4 File Offset: 0x001118C4
		internal enum00059a p00068b
		{
			get
			{
				return this.f0000f9;
			}
			set
			{
				base.m000f60();
				this.f0000f9 = value;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x060030E6 RID: 12518 RVA: 0x001136D4 File Offset: 0x001118D4
		// (set) Token: 0x060030E7 RID: 12519 RVA: 0x001136DC File Offset: 0x001118DC
		internal enum00059b p00068c
		{
			get
			{
				return this.f001f61;
			}
			set
			{
				base.m000f60();
				this.f001f61 = value;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x060030E8 RID: 12520 RVA: 0x001136EC File Offset: 0x001118EC
		// (set) Token: 0x060030E9 RID: 12521 RVA: 0x001136F4 File Offset: 0x001118F4
		internal enum00059c p00068d
		{
			get
			{
				return this.f000100;
			}
			set
			{
				base.m000f60();
				this.f000100 = value;
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x060030EA RID: 12522 RVA: 0x00113704 File Offset: 0x00111904
		// (set) Token: 0x060030EB RID: 12523 RVA: 0x0011370C File Offset: 0x0011190C
		internal enum00059d p00068e
		{
			get
			{
				return this.f0000fb;
			}
			set
			{
				base.m000f60();
				this.f0000fb = value;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x060030EC RID: 12524 RVA: 0x0011371C File Offset: 0x0011191C
		// (set) Token: 0x060030ED RID: 12525 RVA: 0x00113724 File Offset: 0x00111924
		internal bool p00068f
		{
			get
			{
				return this.f001f62;
			}
			set
			{
				base.m000f60();
				this.f001f62 = value;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x060030EE RID: 12526 RVA: 0x00113734 File Offset: 0x00111934
		// (set) Token: 0x060030EF RID: 12527 RVA: 0x0011373C File Offset: 0x0011193C
		internal int p000250
		{
			get
			{
				return this.f00010c;
			}
			set
			{
				base.m000f60();
				this.f00010c = value;
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x060030F0 RID: 12528 RVA: 0x0011374C File Offset: 0x0011194C
		// (set) Token: 0x060030F1 RID: 12529 RVA: 0x00113754 File Offset: 0x00111954
		internal Underline p0005a1
		{
			get
			{
				return this.f000a1b;
			}
			set
			{
				base.m000f60();
				this.f000a1b = value;
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x060030F2 RID: 12530 RVA: 0x00113764 File Offset: 0x00111964
		// (set) Token: 0x060030F3 RID: 12531 RVA: 0x0011376C File Offset: 0x0011196C
		internal Color p0005b7
		{
			get
			{
				return this.f000111;
			}
			set
			{
				base.m000f60();
				this.f000111 = c000590.m0013d7(value);
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x060030F4 RID: 12532 RVA: 0x00113780 File Offset: 0x00111980
		// (set) Token: 0x060030F5 RID: 12533 RVA: 0x00113788 File Offset: 0x00111988
		internal Color p000597
		{
			get
			{
				return this.f001f63;
			}
			set
			{
				base.m000f60();
				this.f001f63 = value;
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x060030F6 RID: 12534 RVA: 0x00113798 File Offset: 0x00111998
		// (set) Token: 0x060030F7 RID: 12535 RVA: 0x001137BC File Offset: 0x001119BC
		internal c000597 p000218
		{
			get
			{
				if (this.f000117 == null)
				{
					this.f000117 = new c000597(this.f001a74);
				}
				return this.f000117;
			}
			set
			{
				base.m000f60();
				this.f000117 = value;
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x060030F8 RID: 12536 RVA: 0x001137CC File Offset: 0x001119CC
		// (set) Token: 0x060030F9 RID: 12537 RVA: 0x001137F0 File Offset: 0x001119F0
		internal c000598 p0005b3
		{
			get
			{
				if (this.f000116 == null)
				{
					this.f000116 = new c000598(this.f001a74);
				}
				return this.f000116;
			}
			set
			{
				base.m000f60();
				this.f000116 = value;
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x060030FA RID: 12538 RVA: 0x00113800 File Offset: 0x00111A00
		internal c000596 p000690
		{
			get
			{
				if (this.f001f64 == null)
				{
					string p = this.p0000a1;
					if (!c000590.m0013d9(p) && c000590.m0013d9(this.p00068a))
					{
						p = this.p00068a;
					}
					this.f001f64 = c000596.m000f62(p, this.m0013d8(false), this.p0000ce, this.p0000e8, this.f001a74, this.f001f65);
				}
				return this.f001f64;
			}
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x060030FB RID: 12539 RVA: 0x0011386C File Offset: 0x00111A6C
		internal bool p00023c
		{
			get
			{
				return Underline.None != this.p0005a1;
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x060030FC RID: 12540 RVA: 0x0011387C File Offset: 0x00111A7C
		internal bool p00013d
		{
			get
			{
				return FontStyle.Regular != (FontStyle.Bold & this.p0000ce);
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x060030FD RID: 12541 RVA: 0x0011388C File Offset: 0x00111A8C
		internal bool p00013e
		{
			get
			{
				return FontStyle.Regular != (FontStyle.Italic & this.p0000ce);
			}
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x0011389C File Offset: 0x00111A9C
		internal static c000590 m000f67(c000590 p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("pr");
			}
			return new c000590(p0.f001a74, p0.f001f65)
			{
				p0000a1 = p0.f00055e,
				p00068a = p0.f0015ce,
				p00013c = p0.f00010d,
				p0000ce = p0.f0006f4,
				p0000e8 = p0.f000105,
				p00068b = p0.f0000f9,
				p00068c = p0.f001f61,
				p00068d = p0.f000100,
				p00068e = p0.f0000fb,
				p000250 = p0.f00010c,
				p0005a1 = p0.f000a1b,
				p0005b7 = p0.f000111,
				p000597 = p0.p000597,
				p000218 = c000597.m000f67(p0.p000218),
				p0005b3 = c000598.m000f67(p0.p0005b3),
				p00068f = p0.p00068f
			};
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x00113994 File Offset: 0x00111B94
		internal static c000590 m000f62(c000590 p0, c000591 p1)
		{
			if (p0 == null)
			{
				p0 = new c000590(null, p1);
			}
			if (p0.f001a74 == null)
			{
				return p0;
			}
			if (!p0.p000412)
			{
				return p0;
			}
			c000590 c = p0.f001a74.f001a52[p0.Key] as c000590;
			if (c == null)
			{
				p0.f001a74.f001a52.Add(p0.Key, c = p0);
			}
			return c;
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06003100 RID: 12544 RVA: 0x001139FC File Offset: 0x00111BFC
		protected internal override c000593 Key
		{
			get
			{
				if (base.Key == null)
				{
					base.Key = new c000593(new object[]
					{
						this.p0000a1,
						this.p00068a,
						this.p00013c,
						this.p0000ce,
						this.p0000e8.ToArgb(),
						this.p00068b,
						this.p00068c,
						this.p00068d,
						this.p00068e,
						this.p00068f,
						this.p000250,
						this.p0005a1,
						this.p0005b7.ToArgb(),
						this.p000597.ToArgb(),
						c000598.m000f62(this.p0005b3),
						c000597.m000f62(this.p000218)
					});
				}
				return base.Key;
			}
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x00113B24 File Offset: 0x00111D24
		internal static Color m0013d7(Color p0)
		{
			if (p0.ToArgb() != c00019b.f00009e.ToArgb() && !p0.IsEmpty)
			{
				return c000603.m0010a3(p0);
			}
			return p0;
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06003102 RID: 12546 RVA: 0x00113B58 File Offset: 0x00111D58
		internal c000595 p000691
		{
			get
			{
				if (this.f001f66 == null)
				{
					this.f001f66 = c000595.m000f62(this.p0000a1, this.p00013c, this.p0000ce, this.f001f65, this.f001a74);
				}
				return this.f001f66;
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06003103 RID: 12547 RVA: 0x00113B94 File Offset: 0x00111D94
		internal int p000692
		{
			get
			{
				int num = 0;
				if (enum00059b.f0000ea == this.p00068c)
				{
					num = (int)((float)this.p00013c * 0.15f);
				}
				else if (enum00059b.f0000e9 == this.p00068c)
				{
					num = (int)((float)this.p00013c * -0.303f);
				}
				return num + this.p000250;
			}
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x00113BE0 File Offset: 0x00111DE0
		internal int m0013d8(bool p0)
		{
			float num = c000603.m00109f(this.p00013c);
			if (this.p00068c != enum00059b.f0000e3)
			{
				num *= 0.65f;
			}
			if (!p0 && enum00059a.f001a84 == this.p00068b)
			{
				num *= 0.8f;
			}
			return c000603.m00109e(num);
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x00113C24 File Offset: 0x00111E24
		internal static bool m0013d9(string p0)
		{
			return c0001c3.m00064e(p0) && c000590.f001f67.Contains(p0);
		}

		// Token: 0x04002600 RID: 9728
		internal const float f0015c5 = 0.15f;

		// Token: 0x04002601 RID: 9729
		internal const float f0015c6 = -0.303f;

		// Token: 0x04002602 RID: 9730
		internal const float f0015c4 = 0.65f;

		// Token: 0x04002603 RID: 9731
		internal const float f0015c3 = 0.8f;

		// Token: 0x04002604 RID: 9732
		internal const int f001f60 = 16;

		// Token: 0x04002605 RID: 9733
		private string f00055e;

		// Token: 0x04002606 RID: 9734
		private string f0015ce;

		// Token: 0x04002607 RID: 9735
		private int f00010d;

		// Token: 0x04002608 RID: 9736
		private FontStyle f0006f4;

		// Token: 0x04002609 RID: 9737
		private Color f000105;

		// Token: 0x0400260A RID: 9738
		private enum00059a f0000f9;

		// Token: 0x0400260B RID: 9739
		private enum00059b f001f61;

		// Token: 0x0400260C RID: 9740
		private enum00059c f000100;

		// Token: 0x0400260D RID: 9741
		private enum00059d f0000fb;

		// Token: 0x0400260E RID: 9742
		private bool f001f62;

		// Token: 0x0400260F RID: 9743
		private int f00010c;

		// Token: 0x04002610 RID: 9744
		private Underline f000a1b;

		// Token: 0x04002611 RID: 9745
		private Color f000111;

		// Token: 0x04002612 RID: 9746
		private Color f001f63;

		// Token: 0x04002613 RID: 9747
		private c000597 f000117;

		// Token: 0x04002614 RID: 9748
		private c000598 f000116;

		// Token: 0x04002615 RID: 9749
		private c000596 f001f64;

		// Token: 0x04002616 RID: 9750
		internal readonly c000591 f001f65;

		// Token: 0x04002617 RID: 9751
		private c000595 f001f66;

		// Token: 0x04002618 RID: 9752
		private static readonly Hashtable f001f67 = new Hashtable();
	}
}
