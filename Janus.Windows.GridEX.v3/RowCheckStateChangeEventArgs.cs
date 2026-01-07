using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200013B RID: 315
	public class RowCheckStateChangeEventArgs : EventArgs
	{
		// Token: 0x06001920 RID: 6432 RVA: 0x0009A4C5 File Offset: 0x000986C5
		internal RowCheckStateChangeEventArgs(GridEXRow row, CheckStateChangeType changeType, RowCheckState oldCheckState, RowCheckState checkState)
		{
			this.a = changeType;
			this.a = row;
			this.a = oldCheckState;
			this.b = checkState;
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x0009A4EA File Offset: 0x000986EA
		public RowCheckState CheckState
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06001922 RID: 6434 RVA: 0x0009A4F2 File Offset: 0x000986F2
		public RowCheckState OldCheckState
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001923 RID: 6435 RVA: 0x0009A4FA File Offset: 0x000986FA
		public GridEXRow Row
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001924 RID: 6436 RVA: 0x0009A502 File Offset: 0x00098702
		public CheckStateChangeType ChangeType
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000A51 RID: 2641
		private readonly GridEXRow a;

		// Token: 0x04000A52 RID: 2642
		private readonly CheckStateChangeType a;

		// Token: 0x04000A53 RID: 2643
		private readonly RowCheckState a;

		// Token: 0x04000A54 RID: 2644
		private readonly RowCheckState b;
	}
}
