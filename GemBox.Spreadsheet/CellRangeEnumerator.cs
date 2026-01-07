using System;
using System.Collections;
using System.Collections.Generic;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000171 RID: 369
	public sealed class CellRangeEnumerator : IEnumerator<ExcelCell>
	{
		// Token: 0x06000BE0 RID: 3040 RVA: 0x000464E0 File Offset: 0x000454E0
		internal CellRangeEnumerator(CellRange A_0, bool A_1)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = this.a.Parent.Rows;
			this.d = (this.b ? Math.Min(this.c.Count - 1, this.a.LastRowIndex) : this.a.LastRowIndex);
			this.Reset();
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00046555 File Offset: 0x00045555
		public void Dispose()
		{
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x00046557 File Offset: 0x00045557
		public CellRange Parent
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x0004655F File Offset: 0x0004555F
		public int CurrentRow
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x00046567 File Offset: 0x00045567
		public int CurrentColumn
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0004656F File Offset: 0x0004556F
		public void Reset()
		{
			this.e = this.a.FirstRowIndex;
			this.f = this.a.FirstColumnIndex - 1;
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00046598 File Offset: 0x00045598
		public bool MoveNext()
		{
			while (this.e <= this.d)
			{
				int num;
				if (this.b)
				{
					ExcelCellCollection allocatedCells = this.c[this.e].AllocatedCells;
					num = Math.Min(allocatedCells.Count - 1, this.a.LastColumnIndex);
				}
				else
				{
					num = this.a.LastColumnIndex;
				}
				this.f++;
				if (this.f <= num)
				{
					return true;
				}
				this.f = this.a.FirstColumnIndex - 1;
				this.e++;
			}
			return false;
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x0004663C File Offset: 0x0004563C
		public ExcelCell Current
		{
			get
			{
				if (this.a.f(this.e, this.f))
				{
					throw new InvalidOperationException("Enumerator is not pointing to valid cell. Use Reset() and/or MoveNext() methods.");
				}
				return this.c[this.e].AllocatedCells[this.f];
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x0004668E File Offset: 0x0004568E
		[Obsolete("Use Current instead.")]
		public ExcelCell CurrentCell
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x00046696 File Offset: 0x00045696
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0400081D RID: 2077
		private readonly CellRange a;

		// Token: 0x0400081E RID: 2078
		private readonly bool b;

		// Token: 0x0400081F RID: 2079
		private readonly ExcelRowCollection c;

		// Token: 0x04000820 RID: 2080
		private readonly int d;

		// Token: 0x04000821 RID: 2081
		private int e;

		// Token: 0x04000822 RID: 2082
		private int f;
	}
}
