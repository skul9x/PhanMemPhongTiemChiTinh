using System;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x02000028 RID: 40
	public class LoggerCreationEventArgs : EventArgs
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x00003D03 File Offset: 0x00002D03
		public LoggerCreationEventArgs(Logger log)
		{
			this.m_log = log;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00003D12 File Offset: 0x00002D12
		public Logger Logger
		{
			get
			{
				return this.m_log;
			}
		}

		// Token: 0x04000050 RID: 80
		private Logger m_log;
	}
}
