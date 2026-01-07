using System;
using Aspose.Words.NS019;
using Aspose.Words.NS047;
using Aspose.Words.NS051;
using Aspose.Words.Tables;

namespace Aspose.Words.NS043
{
	// Token: 0x020003B7 RID: 951
	internal class c00033d
	{
		// Token: 0x060021C8 RID: 8648 RVA: 0x000B37D4 File Offset: 0x000B19D4
		internal c00033d(c0003d3 node)
		{
			this.f000f46 = node;
			this.f001245 = c0003bf.m000b3d(node.m000b8f("width", ""));
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x000B3800 File Offset: 0x000B1A00
		internal c00033d()
		{
			this.f001245 = new c0001b8();
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060021CA RID: 8650 RVA: 0x000B3814 File Offset: 0x000B1A14
		internal c0003d3 p00020a
		{
			get
			{
				return this.f000f46;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060021CB RID: 8651 RVA: 0x000B381C File Offset: 0x000B1A1C
		internal c0001b8 p000266
		{
			get
			{
				return this.f001245;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060021CC RID: 8652 RVA: 0x000B3824 File Offset: 0x000B1A24
		internal int p0000b5
		{
			get
			{
				if (this.f000f46 == null)
				{
					return 1;
				}
				return this.f000f46.m000b8f("colspan", 1);
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060021CD RID: 8653 RVA: 0x000B3844 File Offset: 0x000B1A44
		internal int p0000b6
		{
			get
			{
				if (this.f000f46 == null)
				{
					return 1;
				}
				return this.f000f46.m000b8f("rowspan", 1);
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060021CE RID: 8654 RVA: 0x000B3864 File Offset: 0x000B1A64
		// (set) Token: 0x060021CF RID: 8655 RVA: 0x000B386C File Offset: 0x000B1A6C
		internal CellMerge p0000b7
		{
			get
			{
				return this.f0006bf;
			}
			set
			{
				this.f0006bf = value;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x000B3878 File Offset: 0x000B1A78
		// (set) Token: 0x060021D1 RID: 8657 RVA: 0x000B3880 File Offset: 0x000B1A80
		internal CellMerge p0000b8
		{
			get
			{
				return this.f0006c0;
			}
			set
			{
				this.f0006c0 = value;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x060021D2 RID: 8658 RVA: 0x000B388C File Offset: 0x000B1A8C
		// (set) Token: 0x060021D3 RID: 8659 RVA: 0x000B3894 File Offset: 0x000B1A94
		internal double p000034
		{
			get
			{
				return this.f000148;
			}
			set
			{
				this.f000148 = value;
			}
		}

		// Token: 0x04001D41 RID: 7489
		private c0003d3 f000f46;

		// Token: 0x04001D42 RID: 7490
		private c0001b8 f001245;

		// Token: 0x04001D43 RID: 7491
		private CellMerge f0006bf;

		// Token: 0x04001D44 RID: 7492
		private CellMerge f0006c0;

		// Token: 0x04001D45 RID: 7493
		private double f000148;
	}
}
