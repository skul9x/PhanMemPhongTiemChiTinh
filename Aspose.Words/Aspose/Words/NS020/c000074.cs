using System;
using Aspose.Words.Tables;

namespace Aspose.Words.NS020
{
	// Token: 0x0200028E RID: 654
	internal struct c000074
	{
		// Token: 0x06001668 RID: 5736 RVA: 0x000617D8 File Offset: 0x0005F9D8
		internal c000074(Cell cell, int columnIndex)
		{
			this.f000161 = cell;
			this.f000139 = c000075.m00011b(cell);
			this.f000162 = columnIndex;
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001669 RID: 5737 RVA: 0x000617F4 File Offset: 0x0005F9F4
		internal Cell p000036
		{
			get
			{
				return this.f000161;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x0600166A RID: 5738 RVA: 0x000617FC File Offset: 0x0005F9FC
		internal int p000027
		{
			get
			{
				return this.f000139;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x0600166B RID: 5739 RVA: 0x00061804 File Offset: 0x0005FA04
		internal int p000037
		{
			get
			{
				return this.f000162;
			}
		}

		// Token: 0x040015DD RID: 5597
		private Cell f000161;

		// Token: 0x040015DE RID: 5598
		private int f000139;

		// Token: 0x040015DF RID: 5599
		private int f000162;
	}
}
