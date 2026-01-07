using System;
using System.Web;

namespace Castle.Core.Logging
{
	// Token: 0x02000036 RID: 54
	public class WebLogger : LevelFilteredLogger
	{
		// Token: 0x06000166 RID: 358 RVA: 0x00003604 File Offset: 0x00002604
		public WebLogger() : base(WebLogger.DefaultLogLevel)
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00003611 File Offset: 0x00002611
		public WebLogger(LoggerLevel logLevel) : base(logLevel)
		{
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000361A File Offset: 0x0000261A
		public WebLogger(string name) : base(name, WebLogger.DefaultLogLevel)
		{
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00003628 File Offset: 0x00002628
		public WebLogger(string name, LoggerLevel logLevel) : base(name, logLevel)
		{
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00003634 File Offset: 0x00002634
		protected override void Log(LoggerLevel level, string name, string message, Exception exception)
		{
			TraceContext trace = HttpContext.Current.Trace;
			if (trace.IsEnabled)
			{
				string category = string.Format("[{0}]", level.ToString());
				string message2 = string.Format("{0} {1}", name, message);
				trace.Write(category, message2);
				if (exception != null)
				{
					message2 = string.Format("{0}: {1} {2}Stack Trace: {3}", new object[]
					{
						exception.GetType(),
						exception.Message,
						Environment.NewLine,
						exception.StackTrace
					});
					trace.Warn(category, message2);
				}
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000036C4 File Offset: 0x000026C4
		public override ILogger CreateChildLogger(string newName)
		{
			if (newName == null)
			{
				throw new ArgumentNullException("newName", "To create a child logger you must supply a non null name");
			}
			return new WebLogger(string.Format("{0}.{1}", base.Name, newName), base.Level);
		}

		// Token: 0x04000029 RID: 41
		private static readonly LoggerLevel DefaultLogLevel = LoggerLevel.Debug;
	}
}
