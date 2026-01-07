using System;
using Aspose.Words.NS013;
using Aspose.Words.Tables;

namespace Aspose.Words.NS019
{
	// Token: 0x0200027C RID: 636
	internal class c000082
	{
		// Token: 0x060015C2 RID: 5570 RVA: 0x0005E848 File Offset: 0x0005CA48
		internal c000082(Table table)
		{
			this.m00014d(table);
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x0005E858 File Offset: 0x0005CA58
		private void m00014d(Table p0)
		{
			c00002f c00002f = new c00002f();
			RowCollection rows = p0.Rows;
			this.f0001c5 = new int[rows.Count];
			int num = int.MaxValue;
			for (int i = 0; i < rows.Count; i++)
			{
				Row row = rows[i];
				int num2 = c000066.m0013f9(row.p0000ba, row.FirstCell.p000180);
				if (num > num2)
				{
					num = num2;
				}
				this.f0001c5[i] = num2;
				c00002f.set_p000013(num2, null);
				CellCollection cells = row.Cells;
				for (int j = 0; j < cells.Count; j++)
				{
					num2 += cells[j].p000180.p0000e9;
					c00002f.set_p000013(num2, null);
				}
			}
			this.f0001c4 = new int[Math.Max(c00002f.p000006 - 1, 0)];
			for (int k = 0; k < this.f0001c4.Length; k++)
			{
				this.f0001c4[k] = c00002f.m00006c(k + 1) - c00002f.m00006c(k);
			}
			for (int l = 0; l < rows.Count; l++)
			{
				this.f0001c5[l] = this.f0001c5[l] - num;
			}
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x0005E994 File Offset: 0x0005CB94
		internal void m00014e(Row p0)
		{
			int i = 0;
			this.f0001cc = 0;
			this.f0001c9 = this.f0001c5[this.f0001c6];
			int j = 0;
			while (j < this.f0001c9)
			{
				j += this.f0001c4[i];
				i++;
			}
			this.f0001c8 = i;
			CellCollection cells = p0.Cells;
			this.f0001c7 = new int[cells.Count];
			for (int k = 0; k < cells.Count; k++)
			{
				int num = this.m00014f(i, cells[k].p000180.p0000e9);
				this.f0001c7[k] = num;
				i += num;
			}
			this.f0001cb = 0;
			this.f0001ca = this.f0001c4.Length - i;
			while (i < this.f0001c4.Length)
			{
				this.f0001cb += this.f0001c4[i];
				i++;
			}
			this.f0001c6++;
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x0005EA80 File Offset: 0x0005CC80
		private int m00014f(int p0, int p1)
		{
			int num = 0;
			while (p1 > 0 && p0 < this.f0001c4.Length)
			{
				p1 -= this.f0001c4[p0];
				p0++;
				num++;
			}
			return num;
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060015C6 RID: 5574 RVA: 0x0005EAB8 File Offset: 0x0005CCB8
		internal int[] p000043
		{
			get
			{
				return this.f0001c4;
			}
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x0005EAC0 File Offset: 0x0005CCC0
		internal int m000150()
		{
			return this.f0001c7[this.f0001cc++];
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x0005EAE8 File Offset: 0x0005CCE8
		internal int p000044
		{
			get
			{
				return this.f0001c8;
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x0005EAF0 File Offset: 0x0005CCF0
		internal int p000045
		{
			get
			{
				return this.f0001c9;
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x0005EAF8 File Offset: 0x0005CCF8
		internal int p000046
		{
			get
			{
				return this.f0001ca;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x0005EB00 File Offset: 0x0005CD00
		internal int p000047
		{
			get
			{
				return this.f0001cb;
			}
		}

		// Token: 0x04001579 RID: 5497
		private int[] f0001c4;

		// Token: 0x0400157A RID: 5498
		private int[] f0001c5;

		// Token: 0x0400157B RID: 5499
		private int f0001c6;

		// Token: 0x0400157C RID: 5500
		private int[] f0001c7;

		// Token: 0x0400157D RID: 5501
		private int f0001c8;

		// Token: 0x0400157E RID: 5502
		private int f0001c9;

		// Token: 0x0400157F RID: 5503
		private int f0001ca;

		// Token: 0x04001580 RID: 5504
		private int f0001cb;

		// Token: 0x04001581 RID: 5505
		private int f0001cc;
	}
}
