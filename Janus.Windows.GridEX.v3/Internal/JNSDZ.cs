using System;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000113 RID: 275
	internal class JNSDZ
	{
		// Token: 0x060018A5 RID: 6309 RVA: 0x00098711 File Offset: 0x00096911
		internal JNSDZ(GridEXColumn column, int row, int col) : this(column, row, col, 1, 1)
		{
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x0009871E File Offset: 0x0009691E
		internal JNSDZ(GridEXColumn column, int row, int col, int rowSpan, int colSpan)
		{
			this.a = column;
			this.a = col;
			this.b = row;
			this.d = rowSpan;
			this.c = colSpan;
		}

		// Token: 0x0400098C RID: 2444
		internal int a;

		// Token: 0x0400098D RID: 2445
		internal int b;

		// Token: 0x0400098E RID: 2446
		internal int c;

		// Token: 0x0400098F RID: 2447
		internal int d;

		// Token: 0x04000990 RID: 2448
		internal GridEXColumn a;
	}
}
