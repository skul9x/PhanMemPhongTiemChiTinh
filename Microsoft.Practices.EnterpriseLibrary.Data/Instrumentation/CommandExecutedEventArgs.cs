using System;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x0200002C RID: 44
	public class CommandExecutedEventArgs : EventArgs
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000056A4 File Offset: 0x000046A4
		public DateTime StartTime
		{
			get
			{
				return this.startTime;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000056AC File Offset: 0x000046AC
		public CommandExecutedEventArgs(DateTime startTime)
		{
			this.startTime = startTime;
		}

		// Token: 0x0400003D RID: 61
		private DateTime startTime;
	}
}
