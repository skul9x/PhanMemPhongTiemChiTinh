using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005E8 RID: 1512
	internal abstract class c00066a : c00062f
	{
		// Token: 0x06003A51 RID: 14929 RVA: 0x001384F0 File Offset: 0x001366F0
		internal c00066a(c000624 context, int nInputs, int nOutputs, float[] domain, float[] range) : base(context, false)
		{
			this.f001ccb = nInputs;
			this.f001ccc = nOutputs;
			c00066a.m0011ce(domain, this.p000529);
			this.f001ccd = domain;
			c00066a.m0011ce(range, this.p00052a);
			this.f001cce = range;
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x00138540 File Offset: 0x00136740
		private static void m0011ce(float[] p0, int p1)
		{
			if (p0.Length % p1 != 0)
			{
				throw new ArgumentException("Incorrect array dimension.");
			}
			for (int i = 0; i < p1; i++)
			{
				if (p0[i * 2] > p0[i * 2 + 1])
				{
					throw new ArgumentException("Min is greater than Max.");
				}
			}
		}

		// Token: 0x06003A53 RID: 14931 RVA: 0x00138584 File Offset: 0x00136784
		internal override void m001162(c000621 p0)
		{
			p0.m00113a("/FunctionType", this.FunctionType);
			p0.m00113a("/Domain", this.f001ccd);
			p0.m00113a("/Range", this.f001cce);
			base.m001162(p0);
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06003A54 RID: 14932 RVA: 0x001385C0 File Offset: 0x001367C0
		internal float[] p000527
		{
			get
			{
				return this.f001ccd;
			}
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06003A55 RID: 14933 RVA: 0x001385C8 File Offset: 0x001367C8
		internal float[] p000528
		{
			get
			{
				return this.f001cce;
			}
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06003A56 RID: 14934 RVA: 0x001385D0 File Offset: 0x001367D0
		internal int p000529
		{
			get
			{
				return this.f001ccb;
			}
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06003A57 RID: 14935 RVA: 0x001385D8 File Offset: 0x001367D8
		internal int p00052a
		{
			get
			{
				return this.f001ccc;
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06003A58 RID: 14936
		protected abstract int FunctionType { get; }

		// Token: 0x040029C9 RID: 10697
		private readonly int f001ccb;

		// Token: 0x040029CA RID: 10698
		private readonly int f001ccc;

		// Token: 0x040029CB RID: 10699
		private readonly float[] f001ccd;

		// Token: 0x040029CC RID: 10700
		private readonly float[] f001cce;
	}
}
