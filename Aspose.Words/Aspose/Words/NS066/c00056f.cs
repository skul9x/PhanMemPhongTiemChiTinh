using System;

namespace Aspose.Words.NS066
{
	// Token: 0x020004F8 RID: 1272
	internal abstract class c00056f
	{
		// Token: 0x06002EB5 RID: 11957 RVA: 0x0010ED38 File Offset: 0x0010CF38
		protected c00056f(int rowCount)
		{
			this.f0006b9 = -1;
			this.f001a28 = rowCount;
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x0010ED50 File Offset: 0x0010CF50
		public bool MoveNext()
		{
			if (this.p000381)
			{
				return false;
			}
			this.f0006b9++;
			return !this.p000381;
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06002EB7 RID: 11959 RVA: 0x0010ED74 File Offset: 0x0010CF74
		protected int p000269
		{
			get
			{
				return this.f0006b9;
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06002EB8 RID: 11960 RVA: 0x0010ED7C File Offset: 0x0010CF7C
		protected bool p000381
		{
			get
			{
				return this.f0006b9 >= this.f001a28;
			}
		}

		// Token: 0x0400253C RID: 9532
		private int f0006b9;

		// Token: 0x0400253D RID: 9533
		private int f001a28;
	}
}
