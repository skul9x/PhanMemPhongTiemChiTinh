using System;

namespace Excel.Log.Logger
{
	// Token: 0x02000048 RID: 72
	public class NullLog : ILog, ILog<NullLog>
	{
		// Token: 0x060001E4 RID: 484 RVA: 0x00007CC6 File Offset: 0x00005EC6
		public void InitializeFor(string loggerName)
		{
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00007CC8 File Offset: 0x00005EC8
		public void Debug(string message, params object[] formatting)
		{
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00007CCA File Offset: 0x00005ECA
		public void Info(string message, params object[] formatting)
		{
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00007CCC File Offset: 0x00005ECC
		public void Warn(string message, params object[] formatting)
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00007CCE File Offset: 0x00005ECE
		public void Error(string message, params object[] formatting)
		{
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00007CD0 File Offset: 0x00005ED0
		public void Fatal(string message, params object[] formatting)
		{
		}
	}
}
