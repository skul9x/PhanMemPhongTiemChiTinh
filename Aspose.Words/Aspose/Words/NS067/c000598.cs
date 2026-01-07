using System;
using System.Drawing;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x0200051D RID: 1309
	internal class c000598 : c000592
	{
		// Token: 0x06003141 RID: 12609 RVA: 0x00114ABC File Offset: 0x00112CBC
		internal c000598(c000589 context) : base(context)
		{
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06003143 RID: 12611 RVA: 0x00114B04 File Offset: 0x00112D04
		// (set) Token: 0x06003144 RID: 12612 RVA: 0x00114B0C File Offset: 0x00112D0C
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

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06003145 RID: 12613 RVA: 0x00114B20 File Offset: 0x00112D20
		// (set) Token: 0x06003146 RID: 12614 RVA: 0x00114B28 File Offset: 0x00112D28
		internal LineStyle p0000e7
		{
			get
			{
				return this.f00072e;
			}
			set
			{
				base.m000f60();
				this.f00072e = value;
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06003147 RID: 12615 RVA: 0x00114B38 File Offset: 0x00112D38
		// (set) Token: 0x06003148 RID: 12616 RVA: 0x00114B40 File Offset: 0x00112D40
		internal float p00041a
		{
			get
			{
				return this.f000f14;
			}
			set
			{
				base.m000f60();
				this.f000f14 = value;
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06003149 RID: 12617 RVA: 0x00114B50 File Offset: 0x00112D50
		// (set) Token: 0x0600314A RID: 12618 RVA: 0x00114B58 File Offset: 0x00112D58
		internal bool p00041b
		{
			get
			{
				return this.f001a81;
			}
			set
			{
				base.m000f60();
				this.f001a81 = value;
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x0600314B RID: 12619 RVA: 0x00114B68 File Offset: 0x00112D68
		// (set) Token: 0x0600314C RID: 12620 RVA: 0x00114B70 File Offset: 0x00112D70
		internal bool p00041c
		{
			get
			{
				return this.f001a82;
			}
			set
			{
				base.m000f60();
				this.f001a82 = value;
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x0600314D RID: 12621 RVA: 0x00114B80 File Offset: 0x00112D80
		// (set) Token: 0x0600314E RID: 12622 RVA: 0x00114B88 File Offset: 0x00112D88
		internal float p0000d3
		{
			get
			{
				return this.f0006f9;
			}
			set
			{
				base.m000f60();
				this.f0006f9 = value;
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x0600314F RID: 12623 RVA: 0x00114B98 File Offset: 0x00112D98
		internal bool p000235
		{
			get
			{
				return Border.m000bc7(this.p0000e7, this.p00041a);
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06003150 RID: 12624 RVA: 0x00114BAC File Offset: 0x00112DAC
		internal float p0000e6
		{
			get
			{
				return Border.m000bd5(this.p0000e7, this.p00041a);
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06003151 RID: 12625 RVA: 0x00114BC0 File Offset: 0x00112DC0
		internal int p0000e9
		{
			get
			{
				if (this.p000235)
				{
					int num = c000603.m00109a(this.p0000e6);
					if (this.p00041b)
					{
						num *= 2;
					}
					return num + c000603.m00109a(this.p0000d3);
				}
				return 0;
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06003152 RID: 12626 RVA: 0x00114C00 File Offset: 0x00112E00
		internal Pen p000111
		{
			get
			{
				if (this.f0008cd == null)
				{
					this.f0008cd = new Pen(this.p0000e8, this.p00041a);
				}
				return this.f0008cd;
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06003153 RID: 12627 RVA: 0x00114C28 File Offset: 0x00112E28
		internal int p0002cd
		{
			get
			{
				return Border.m000bd4(this.p0000e7);
			}
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x00114C38 File Offset: 0x00112E38
		internal bool m000f68(c000598 p0)
		{
			return this.p000235 && this.Equals(p0);
		}

		// Token: 0x06003155 RID: 12629 RVA: 0x00114C4C File Offset: 0x00112E4C
		internal bool m000f69(c000598 p0)
		{
			return Border.m000bce(this.p0000e7, p0.p0000e7);
		}

		// Token: 0x06003156 RID: 12630 RVA: 0x00114C60 File Offset: 0x00112E60
		internal bool m000f6a(c000598 p0, out bool p1)
		{
			if (!this.p000235 || this.p0002cd == 1)
			{
				p1 = false;
				return false;
			}
			p1 = this.m000f69(p0);
			return (this.p0000e7 == p0.p0000e7 || p1) && this.p00041a == p0.p00041a && this.p00041c == p0.p00041c;
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x00114CBC File Offset: 0x00112EBC
		internal static c000598 m000f62(c000598 p0)
		{
			if (p0 == null)
			{
				p0 = new c000598(null);
			}
			if (p0.f001a74 == null)
			{
				return p0;
			}
			if (!p0.p000412)
			{
				return p0;
			}
			c000598 c = p0.f001a74.f001a54[p0.Key] as c000598;
			if (c == null)
			{
				p0.f001a74.f001a54.Add(p0.Key, c = p0);
			}
			return c;
		}

		// Token: 0x06003158 RID: 12632 RVA: 0x00114D24 File Offset: 0x00112F24
		internal static c000598 m000f67(c000598 p0)
		{
			if (p0 == null)
			{
				return new c000598(null);
			}
			return new c000598(p0.f001a74)
			{
				p0000e8 = p0.p0000e8,
				p00041a = p0.p00041a,
				p0000e7 = p0.p0000e7,
				p00041b = p0.p00041b,
				p00041c = p0.p00041c,
				p0000d3 = p0.p0000d3
			};
		}

		// Token: 0x06003159 RID: 12633 RVA: 0x00114D90 File Offset: 0x00112F90
		internal static c000598 m000f62(c000589 p0, float p1, LineStyle p2, Color p3, float p4, bool p5, bool p6)
		{
			return c000598.m000f62(new c000598(p0)
			{
				p00041a = p1,
				p0000e7 = p2,
				p0000e8 = p3,
				p0000d3 = p4,
				p00041b = p5,
				p00041c = p6
			});
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x0600315A RID: 12634 RVA: 0x00114DD8 File Offset: 0x00112FD8
		protected internal override c000593 Key
		{
			get
			{
				if (base.Key == null)
				{
					base.Key = new c000593(new object[]
					{
						this.p00041a,
						this.p0000e7,
						this.p0000e8.ToArgb(),
						this.p00041b,
						this.p00041c,
						this.p0000d3
					});
				}
				return base.Key;
			}
		}

		// Token: 0x04002637 RID: 9783
		private Color f000105;

		// Token: 0x04002638 RID: 9784
		private LineStyle f00072e;

		// Token: 0x04002639 RID: 9785
		private float f000f14;

		// Token: 0x0400263A RID: 9786
		private bool f001a81;

		// Token: 0x0400263B RID: 9787
		private bool f001a82;

		// Token: 0x0400263C RID: 9788
		private float f0006f9;

		// Token: 0x0400263D RID: 9789
		internal static readonly c000598 f0014c8 = c000598.m000f62(null, 0f, LineStyle.None, Color.Empty, 0f, false, false);

		// Token: 0x0400263E RID: 9790
		internal static readonly c000598 f001a83 = c000598.m000f62(null, 0.1f, LineStyle.Single, Color.Gray, 0f, false, false);

		// Token: 0x0400263F RID: 9791
		private Pen f0008cd;
	}
}
