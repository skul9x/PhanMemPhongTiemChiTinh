using System;
using System.Globalization;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x020000C8 RID: 200
	public class ConsoleAppender : AppenderSkeleton
	{
		// Token: 0x060005D9 RID: 1497 RVA: 0x000119CF File Offset: 0x000109CF
		public ConsoleAppender()
		{
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x000119D7 File Offset: 0x000109D7
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public ConsoleAppender(ILayout layout) : this(layout, false)
		{
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000119E1 File Offset: 0x000109E1
		[Obsolete("Instead use the default constructor and set the Layout & Target properties")]
		public ConsoleAppender(ILayout layout, bool writeToErrorStream)
		{
			this.Layout = layout;
			this.m_writeToErrorStream = writeToErrorStream;
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x000119F7 File Offset: 0x000109F7
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x00011A0C File Offset: 0x00010A0C
		public virtual string Target
		{
			get
			{
				if (!this.m_writeToErrorStream)
				{
					return "Console.Out";
				}
				return "Console.Error";
			}
			set
			{
				string strB = value.Trim();
				if (string.Compare("Console.Error", strB, true, CultureInfo.InvariantCulture) == 0)
				{
					this.m_writeToErrorStream = true;
					return;
				}
				this.m_writeToErrorStream = false;
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00011A42 File Offset: 0x00010A42
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_writeToErrorStream)
			{
				Console.Error.Write(base.RenderLoggingEvent(loggingEvent));
				return;
			}
			Console.Write(base.RenderLoggingEvent(loggingEvent));
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x00011A6A File Offset: 0x00010A6A
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000210 RID: 528
		public const string ConsoleOut = "Console.Out";

		// Token: 0x04000211 RID: 529
		public const string ConsoleError = "Console.Error";

		// Token: 0x04000212 RID: 530
		private bool m_writeToErrorStream;
	}
}
