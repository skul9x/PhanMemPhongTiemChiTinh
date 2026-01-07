using System;
using System.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS038
{
	// Token: 0x0200035B RID: 859
	internal class c000202
	{
		// Token: 0x06001E97 RID: 7831 RVA: 0x000A6514 File Offset: 0x000A4714
		private c000202()
		{
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x000A651C File Offset: 0x000A471C
		private c000202(int left, int top, int width, int height, double hRes, double vRes)
		{
			this.f000926 = left;
			this.f000927 = top;
			this.f00072f = width;
			this.f0006b6 = height;
			this.f000ac3 = hRes;
			this.f000ac4 = vRes;
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x000A6554 File Offset: 0x000A4754
		public static c000202 m0006d3()
		{
			return c000202.m0006d4(0, 0, (double)c0001c1.f000939, (double)c0001c1.f000939);
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x000A656C File Offset: 0x000A476C
		public static c000202 m0006d4(int p0, int p1, double p2, double p3)
		{
			return new c000202(0, 0, p0, p1, p2, p3);
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x000A657C File Offset: 0x000A477C
		public static c000202 m0006d4(int p0, int p1, int p2, int p3, double p4, double p5)
		{
			int width = p2 - p0;
			int height = p3 - p1;
			return new c000202(p0, p1, width, height, p4, p5);
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x000A65A0 File Offset: 0x000A47A0
		public static c000202 m0006d5(int p0, int p1, int p2, int p3, int p4, int p5)
		{
			int num = p2 - p0;
			int num2 = p3 - p1;
			double hRes = (p4 != 0) ? ((double)num / c00026e.m00080e(p4)) : ((double)c0001c1.f000939);
			double vRes = (p5 != 0) ? ((double)num2 / c00026e.m00080e(p5)) : ((double)c0001c1.f000939);
			return new c000202(p0, p1, num, num2, hRes, vRes);
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06001E9D RID: 7837 RVA: 0x000A65F0 File Offset: 0x000A47F0
		// (set) Token: 0x06001E9E RID: 7838 RVA: 0x000A65F8 File Offset: 0x000A47F8
		public int p000171
		{
			get
			{
				return this.f000926;
			}
			set
			{
				this.f000926 = value;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06001E9F RID: 7839 RVA: 0x000A6604 File Offset: 0x000A4804
		// (set) Token: 0x06001EA0 RID: 7840 RVA: 0x000A660C File Offset: 0x000A480C
		public int p000172
		{
			get
			{
				return this.f000927;
			}
			set
			{
				this.f000927 = value;
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06001EA1 RID: 7841 RVA: 0x000A6618 File Offset: 0x000A4818
		public int p000173
		{
			get
			{
				return this.p000171 + this.p0000e9;
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x000A6628 File Offset: 0x000A4828
		public int p000174
		{
			get
			{
				return this.p000172 + this.p0000b3;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x000A6638 File Offset: 0x000A4838
		// (set) Token: 0x06001EA4 RID: 7844 RVA: 0x000A6640 File Offset: 0x000A4840
		public int p0000e9
		{
			get
			{
				return this.f00072f;
			}
			set
			{
				this.f00072f = value;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x000A664C File Offset: 0x000A484C
		// (set) Token: 0x06001EA6 RID: 7846 RVA: 0x000A6654 File Offset: 0x000A4854
		public int p0000b3
		{
			get
			{
				return this.f0006b6;
			}
			set
			{
				this.f0006b6 = value;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06001EA7 RID: 7847 RVA: 0x000A6660 File Offset: 0x000A4860
		// (set) Token: 0x06001EA8 RID: 7848 RVA: 0x000A6668 File Offset: 0x000A4868
		public double p0000f4
		{
			get
			{
				return this.f000ac3;
			}
			set
			{
				this.f000ac3 = value;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06001EA9 RID: 7849 RVA: 0x000A6674 File Offset: 0x000A4874
		// (set) Token: 0x06001EAA RID: 7850 RVA: 0x000A667C File Offset: 0x000A487C
		public double p0000f5
		{
			get
			{
				return this.f000ac4;
			}
			set
			{
				this.f000ac4 = value;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001EAB RID: 7851 RVA: 0x000A6688 File Offset: 0x000A4888
		public double p000175
		{
			get
			{
				return c00026e.m0007f8((double)this.f00072f, this.f000ac3);
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001EAC RID: 7852 RVA: 0x000A669C File Offset: 0x000A489C
		public double p000176
		{
			get
			{
				return c00026e.m0007f8((double)this.f0006b6, this.f000ac4);
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001EAD RID: 7853 RVA: 0x000A66B0 File Offset: 0x000A48B0
		public int p000177
		{
			get
			{
				double p = c00026e.m0007f8((double)this.p0000e9, this.p0000f4);
				return c00026e.m00080c(p);
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001EAE RID: 7854 RVA: 0x000A66D8 File Offset: 0x000A48D8
		public int p000178
		{
			get
			{
				double p = c00026e.m0007f8((double)this.p0000b3, this.p0000f5);
				return c00026e.m00080c(p);
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001EAF RID: 7855 RVA: 0x000A6700 File Offset: 0x000A4900
		public int p000179
		{
			get
			{
				return c00026e.m0007f9((double)this.p0000e9, this.p0000f4);
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x000A6714 File Offset: 0x000A4914
		public int p00017a
		{
			get
			{
				return c00026e.m0007f9((double)this.p0000b3, this.p0000f5);
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001EB1 RID: 7857 RVA: 0x000A6728 File Offset: 0x000A4928
		public Size p00013c
		{
			get
			{
				return new Size(this.f00072f, this.f0006b6);
			}
		}

		// Token: 0x040019CA RID: 6602
		private int f000926;

		// Token: 0x040019CB RID: 6603
		private int f000927;

		// Token: 0x040019CC RID: 6604
		private int f00072f;

		// Token: 0x040019CD RID: 6605
		private int f0006b6;

		// Token: 0x040019CE RID: 6606
		private double f000ac3;

		// Token: 0x040019CF RID: 6607
		private double f000ac4;
	}
}
