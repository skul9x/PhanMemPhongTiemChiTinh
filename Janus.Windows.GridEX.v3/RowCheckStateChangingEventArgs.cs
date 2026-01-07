using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000155 RID: 341
	public class RowCheckStateChangingEventArgs : RowCheckStateChangeEventArgs
	{
		// Token: 0x06001992 RID: 6546 RVA: 0x0009AA1D File Offset: 0x00098C1D
		internal RowCheckStateChangingEventArgs(GridEXRow row, CheckStateChangeType changeType, RowCheckState oldCheckState, RowCheckState checkState) : base(row, changeType, oldCheckState, checkState)
		{
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001993 RID: 6547 RVA: 0x0009AA2A File Offset: 0x00098C2A
		// (set) Token: 0x06001994 RID: 6548 RVA: 0x0009AA32 File Offset: 0x00098C32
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

		// Token: 0x04000AB6 RID: 2742
		private bool a;
	}
}
