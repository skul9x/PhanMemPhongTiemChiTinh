using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000012 RID: 18
	public abstract class PatternLayoutConverter : PatternConverter
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00003046 File Offset: 0x00002046
		// (set) Token: 0x0600008F RID: 143 RVA: 0x0000304E File Offset: 0x0000204E
		public virtual bool IgnoresException
		{
			get
			{
				return this.m_ignoresException;
			}
			set
			{
				this.m_ignoresException = value;
			}
		}

		// Token: 0x06000090 RID: 144
		protected abstract void Convert(TextWriter writer, LoggingEvent loggingEvent);

		// Token: 0x06000091 RID: 145 RVA: 0x00003058 File Offset: 0x00002058
		protected override void Convert(TextWriter writer, object state)
		{
			LoggingEvent loggingEvent = state as LoggingEvent;
			if (loggingEvent != null)
			{
				this.Convert(writer, loggingEvent);
				return;
			}
			throw new ArgumentException("state must be of type [" + typeof(LoggingEvent).FullName + "]", "state");
		}

		// Token: 0x0400001D RID: 29
		private bool m_ignoresException = true;
	}
}
