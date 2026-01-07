using System;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000EA RID: 234
	public class OnlyOnceErrorHandler : IErrorHandler
	{
		// Token: 0x060006C2 RID: 1730 RVA: 0x00014A35 File Offset: 0x00013A35
		public OnlyOnceErrorHandler()
		{
			this.m_prefix = "";
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00014A4F File Offset: 0x00013A4F
		public OnlyOnceErrorHandler(string prefix)
		{
			this.m_prefix = prefix;
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00014A65 File Offset: 0x00013A65
		public void Error(string message, Exception e, ErrorCode errorCode)
		{
			if (this.IsEnabled)
			{
				LogLog.Error("[" + this.m_prefix + "] " + message, e);
			}
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00014A8B File Offset: 0x00013A8B
		public void Error(string message, Exception e)
		{
			if (this.IsEnabled)
			{
				LogLog.Error("[" + this.m_prefix + "] " + message, e);
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00014AB1 File Offset: 0x00013AB1
		public void Error(string message)
		{
			if (this.IsEnabled)
			{
				LogLog.Error("[" + this.m_prefix + "] " + message);
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00014AD6 File Offset: 0x00013AD6
		private bool IsEnabled
		{
			get
			{
				if (this.m_firstTime)
				{
					this.m_firstTime = false;
					return true;
				}
				return LogLog.InternalDebugging && !LogLog.QuietMode;
			}
		}

		// Token: 0x0400026F RID: 623
		private bool m_firstTime = true;

		// Token: 0x04000270 RID: 624
		private readonly string m_prefix;
	}
}
