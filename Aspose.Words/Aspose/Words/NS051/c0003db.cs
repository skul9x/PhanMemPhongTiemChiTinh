using System;

namespace Aspose.Words.NS051
{
	// Token: 0x02000431 RID: 1073
	internal class c0003db : c0003d3
	{
		// Token: 0x060026C1 RID: 9921 RVA: 0x000D8BF4 File Offset: 0x000D6DF4
		internal c0003db(c0003d4 ownerdocument, int index) : base(enum0003d1.f000aba, ownerdocument, index)
		{
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060026C2 RID: 9922 RVA: 0x000D8C00 File Offset: 0x000D6E00
		// (set) Token: 0x060026C3 RID: 9923 RVA: 0x000D8C08 File Offset: 0x000D6E08
		internal override string p0002a5
		{
			get
			{
				return this.p0002a6;
			}
			set
			{
				this.f0014f2 = value;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060026C4 RID: 9924 RVA: 0x000D8C14 File Offset: 0x000D6E14
		internal override string p0002a6
		{
			get
			{
				if (this.f0014f2 == null)
				{
					return base.p0002a6;
				}
				return this.f0014f2;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x000D8C2C File Offset: 0x000D6E2C
		// (set) Token: 0x060026C6 RID: 9926 RVA: 0x000D8C44 File Offset: 0x000D6E44
		internal string p00007c
		{
			get
			{
				if (this.f0014f2 == null)
				{
					return base.p0002a6;
				}
				return this.f0014f2;
			}
			set
			{
				this.f0014f2 = value;
			}
		}

		// Token: 0x04002024 RID: 8228
		private string f0014f2;
	}
}
