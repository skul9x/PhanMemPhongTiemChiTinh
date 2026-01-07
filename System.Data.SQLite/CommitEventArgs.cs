using System;

namespace System.Data.SQLite
{
	// Token: 0x02000035 RID: 53
	public class CommitEventArgs : EventArgs
	{
		// Token: 0x060002C5 RID: 709 RVA: 0x000B2092 File Offset: 0x000AD492
		internal CommitEventArgs()
		{
		}

		// Token: 0x040000D8 RID: 216
		public bool AbortTransaction;
	}
}
