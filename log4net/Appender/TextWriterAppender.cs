using System;
using System.IO;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000060 RID: 96
	public class TextWriterAppender : AppenderSkeleton
	{
		// Token: 0x06000258 RID: 600 RVA: 0x000070C0 File Offset: 0x000060C0
		public TextWriterAppender()
		{
		}

		// Token: 0x06000259 RID: 601 RVA: 0x000070CF File Offset: 0x000060CF
		[Obsolete("Instead use the default constructor and set the Layout & Writer properties")]
		public TextWriterAppender(ILayout layout, Stream os) : this(layout, new StreamWriter(os))
		{
		}

		// Token: 0x0600025A RID: 602 RVA: 0x000070DE File Offset: 0x000060DE
		[Obsolete("Instead use the default constructor and set the Layout & Writer properties")]
		public TextWriterAppender(ILayout layout, TextWriter writer)
		{
			this.Layout = layout;
			this.Writer = writer;
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600025B RID: 603 RVA: 0x000070FB File Offset: 0x000060FB
		// (set) Token: 0x0600025C RID: 604 RVA: 0x00007103 File Offset: 0x00006103
		public bool ImmediateFlush
		{
			get
			{
				return this.m_immediateFlush;
			}
			set
			{
				this.m_immediateFlush = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000710C File Offset: 0x0000610C
		// (set) Token: 0x0600025E RID: 606 RVA: 0x00007114 File Offset: 0x00006114
		public virtual TextWriter Writer
		{
			get
			{
				return this.m_qtw;
			}
			set
			{
				lock (this)
				{
					this.Reset();
					if (value != null)
					{
						this.m_qtw = new QuietTextWriter(value, this.ErrorHandler);
						this.WriteHeader();
					}
				}
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00007164 File Offset: 0x00006164
		protected override bool PreAppendCheck()
		{
			if (!base.PreAppendCheck())
			{
				return false;
			}
			if (this.m_qtw == null)
			{
				this.PrepareWriter();
				if (this.m_qtw == null)
				{
					this.ErrorHandler.Error("No output stream or file set for the appender named [" + base.Name + "].");
					return false;
				}
			}
			if (this.m_qtw.Closed)
			{
				this.ErrorHandler.Error("Output stream for appender named [" + base.Name + "] has been closed.");
				return false;
			}
			return true;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x000071E3 File Offset: 0x000061E3
		protected override void Append(LoggingEvent loggingEvent)
		{
			base.RenderLoggingEvent(this.m_qtw, loggingEvent);
			if (this.m_immediateFlush)
			{
				this.m_qtw.Flush();
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00007208 File Offset: 0x00006208
		protected override void Append(LoggingEvent[] loggingEvents)
		{
			foreach (LoggingEvent loggingEvent in loggingEvents)
			{
				base.RenderLoggingEvent(this.m_qtw, loggingEvent);
			}
			if (this.m_immediateFlush)
			{
				this.m_qtw.Flush();
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000724C File Offset: 0x0000624C
		protected override void OnClose()
		{
			lock (this)
			{
				this.Reset();
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000263 RID: 611 RVA: 0x00007280 File Offset: 0x00006280
		// (set) Token: 0x06000264 RID: 612 RVA: 0x00007288 File Offset: 0x00006288
		public override IErrorHandler ErrorHandler
		{
			get
			{
				return base.ErrorHandler;
			}
			set
			{
				lock (this)
				{
					if (value == null)
					{
						LogLog.Warn("TextWriterAppender: You have tried to set a null error-handler.");
					}
					else
					{
						base.ErrorHandler = value;
						if (this.m_qtw != null)
						{
							this.m_qtw.ErrorHandler = value;
						}
					}
				}
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000265 RID: 613 RVA: 0x000072E0 File Offset: 0x000062E0
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000072E3 File Offset: 0x000062E3
		protected virtual void WriteFooterAndCloseWriter()
		{
			this.WriteFooter();
			this.CloseWriter();
		}

		// Token: 0x06000267 RID: 615 RVA: 0x000072F4 File Offset: 0x000062F4
		protected virtual void CloseWriter()
		{
			if (this.m_qtw != null)
			{
				try
				{
					this.m_qtw.Close();
				}
				catch (Exception e)
				{
					this.ErrorHandler.Error("Could not close writer [" + this.m_qtw + "]", e);
				}
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000734C File Offset: 0x0000634C
		protected virtual void Reset()
		{
			this.WriteFooterAndCloseWriter();
			this.m_qtw = null;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000735C File Offset: 0x0000635C
		protected virtual void WriteFooter()
		{
			if (this.Layout != null && this.m_qtw != null && !this.m_qtw.Closed)
			{
				string footer = this.Layout.Footer;
				if (footer != null)
				{
					this.m_qtw.Write(footer);
				}
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x000073A4 File Offset: 0x000063A4
		protected virtual void WriteHeader()
		{
			if (this.Layout != null && this.m_qtw != null && !this.m_qtw.Closed)
			{
				string header = this.Layout.Header;
				if (header != null)
				{
					this.m_qtw.Write(header);
				}
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x000073E9 File Offset: 0x000063E9
		protected virtual void PrepareWriter()
		{
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600026C RID: 620 RVA: 0x000073EB File Offset: 0x000063EB
		// (set) Token: 0x0600026D RID: 621 RVA: 0x000073F3 File Offset: 0x000063F3
		protected QuietTextWriter QuietWriter
		{
			get
			{
				return this.m_qtw;
			}
			set
			{
				this.m_qtw = value;
			}
		}

		// Token: 0x040000A1 RID: 161
		private QuietTextWriter m_qtw;

		// Token: 0x040000A2 RID: 162
		private bool m_immediateFlush = true;
	}
}
