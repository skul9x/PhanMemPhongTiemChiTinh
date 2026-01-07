using System;

namespace Aspose.Words.NS027
{
	// Token: 0x020002D1 RID: 721
	internal class c0002cf
	{
		// Token: 0x0600195A RID: 6490 RVA: 0x00076390 File Offset: 0x00074590
		internal c0002cf(int level, string description)
		{
			this.p00022f = level;
			this.p000230 = description;
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x0600195B RID: 6491 RVA: 0x000763A8 File Offset: 0x000745A8
		// (set) Token: 0x0600195C RID: 6492 RVA: 0x000763B0 File Offset: 0x000745B0
		internal int p00022f
		{
			get
			{
				return this.f000af6;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f000af6 = value;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x0600195D RID: 6493 RVA: 0x000763C8 File Offset: 0x000745C8
		// (set) Token: 0x0600195E RID: 6494 RVA: 0x000763D0 File Offset: 0x000745D0
		internal string p000230
		{
			get
			{
				return this.f000f60;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.f000f60 = value;
			}
		}

		// Token: 0x040017C4 RID: 6084
		private int f000af6;

		// Token: 0x040017C5 RID: 6085
		private string f000f60;
	}
}
