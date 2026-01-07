using System;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200000B RID: 11
	public class RecoveryStack : IRecoveryStack
	{
		// Token: 0x0600004F RID: 79 RVA: 0x000026B0 File Offset: 0x000016B0
		public void Add(IRequiresRecovery recovery)
		{
			Guard.ArgumentNotNull(recovery, "recovery");
			lock (this.lockObj)
			{
				this.recoveries.Push(recovery);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000026FC File Offset: 0x000016FC
		public int Count
		{
			get
			{
				int count;
				lock (this.lockObj)
				{
					count = this.recoveries.Count;
				}
				return count;
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000273C File Offset: 0x0000173C
		public void ExecuteRecovery()
		{
			while (this.recoveries.Count > 0)
			{
				this.recoveries.Pop().Recover();
			}
		}

		// Token: 0x04000010 RID: 16
		private Stack<IRequiresRecovery> recoveries = new Stack<IRequiresRecovery>();

		// Token: 0x04000011 RID: 17
		private object lockObj = new object();
	}
}
