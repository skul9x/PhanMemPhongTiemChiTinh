using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200011D RID: 285
	public class UpdatingCellEventArgs : EventArgs
	{
		// Token: 0x060018DC RID: 6364 RVA: 0x00099261 File Offset: 0x00097461
		internal UpdatingCellEventArgs(GridEXColumn column, object initialValue, object value)
		{
			this.a = column;
			this.b = initialValue;
			this.a = value;
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x0009927E File Offset: 0x0009747E
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x00099286 File Offset: 0x00097486
		// (set) Token: 0x060018DF RID: 6367 RVA: 0x0009928E File Offset: 0x0009748E
		public bool Cancel
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060018E0 RID: 6368 RVA: 0x00099297 File Offset: 0x00097497
		// (set) Token: 0x060018E1 RID: 6369 RVA: 0x0009929F File Offset: 0x0009749F
		public object Value
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060018E2 RID: 6370 RVA: 0x000992A8 File Offset: 0x000974A8
		public object InitialValue
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x040009A4 RID: 2468
		private readonly GridEXColumn a;

		// Token: 0x040009A5 RID: 2469
		private bool a;

		// Token: 0x040009A6 RID: 2470
		private object a;

		// Token: 0x040009A7 RID: 2471
		private readonly object b;
	}
}
