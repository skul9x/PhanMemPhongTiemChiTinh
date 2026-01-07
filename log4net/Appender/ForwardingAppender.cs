using System;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x0200007A RID: 122
	public class ForwardingAppender : AppenderSkeleton, IAppenderAttachable
	{
		// Token: 0x06000350 RID: 848 RVA: 0x0000AA80 File Offset: 0x00009A80
		protected override void OnClose()
		{
			lock (this)
			{
				if (this.m_appenderAttachedImpl != null)
				{
					this.m_appenderAttachedImpl.RemoveAllAppenders();
				}
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000AAC4 File Offset: 0x00009AC4
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_appenderAttachedImpl != null)
			{
				this.m_appenderAttachedImpl.AppendLoopOnAppenders(loggingEvent);
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000AADB File Offset: 0x00009ADB
		protected override void Append(LoggingEvent[] loggingEvents)
		{
			if (this.m_appenderAttachedImpl != null)
			{
				this.m_appenderAttachedImpl.AppendLoopOnAppenders(loggingEvents);
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000AAF4 File Offset: 0x00009AF4
		public virtual void AddAppender(IAppender newAppender)
		{
			if (newAppender == null)
			{
				throw new ArgumentNullException("newAppender");
			}
			lock (this)
			{
				if (this.m_appenderAttachedImpl == null)
				{
					this.m_appenderAttachedImpl = new AppenderAttachedImpl();
				}
				this.m_appenderAttachedImpl.AddAppender(newAppender);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0000AB50 File Offset: 0x00009B50
		public virtual AppenderCollection Appenders
		{
			get
			{
				AppenderCollection result;
				lock (this)
				{
					if (this.m_appenderAttachedImpl == null)
					{
						result = AppenderCollection.EmptyCollection;
					}
					else
					{
						result = this.m_appenderAttachedImpl.Appenders;
					}
				}
				return result;
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000AB9C File Offset: 0x00009B9C
		public virtual IAppender GetAppender(string name)
		{
			IAppender result;
			lock (this)
			{
				if (this.m_appenderAttachedImpl == null || name == null)
				{
					result = null;
				}
				else
				{
					result = this.m_appenderAttachedImpl.GetAppender(name);
				}
			}
			return result;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000ABE8 File Offset: 0x00009BE8
		public virtual void RemoveAllAppenders()
		{
			lock (this)
			{
				if (this.m_appenderAttachedImpl != null)
				{
					this.m_appenderAttachedImpl.RemoveAllAppenders();
					this.m_appenderAttachedImpl = null;
				}
			}
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000AC30 File Offset: 0x00009C30
		public virtual IAppender RemoveAppender(IAppender appender)
		{
			lock (this)
			{
				if (appender != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(appender);
				}
			}
			return null;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000AC7C File Offset: 0x00009C7C
		public virtual IAppender RemoveAppender(string name)
		{
			lock (this)
			{
				if (name != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(name);
				}
			}
			return null;
		}

		// Token: 0x0400011C RID: 284
		private AppenderAttachedImpl m_appenderAttachedImpl;
	}
}
