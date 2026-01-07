using System;

namespace Aspose.Words.NS051
{
	// Token: 0x02000434 RID: 1076
	internal class c0003de : c0003d3
	{
		// Token: 0x060026F2 RID: 9970 RVA: 0x000D9828 File Offset: 0x000D7A28
		internal c0003de(c0003d4 ownerdocument, int index) : base(enum0003d1.f00008f, ownerdocument, index)
		{
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x060026F3 RID: 9971 RVA: 0x000D9834 File Offset: 0x000D7A34
		// (set) Token: 0x060026F4 RID: 9972 RVA: 0x000D984C File Offset: 0x000D7A4C
		internal override string p0002a5
		{
			get
			{
				if (this.f00152a == null)
				{
					return base.p0002a5;
				}
				return this.f00152a;
			}
			set
			{
				this.f00152a = value;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x060026F5 RID: 9973 RVA: 0x000D9858 File Offset: 0x000D7A58
		internal override string p0002a6
		{
			get
			{
				if (this.f00152a == null)
				{
					return base.p0002a6;
				}
				return "<!--" + this.f00152a + "-->";
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x060026F6 RID: 9974 RVA: 0x000D9880 File Offset: 0x000D7A80
		// (set) Token: 0x060026F7 RID: 9975 RVA: 0x000D9898 File Offset: 0x000D7A98
		internal string p0002c2
		{
			get
			{
				if (this.f00152a == null)
				{
					return base.p0002a5;
				}
				return this.f00152a;
			}
			set
			{
				this.f00152a = value;
			}
		}

		// Token: 0x0400202B RID: 8235
		private string f00152a;
	}
}
