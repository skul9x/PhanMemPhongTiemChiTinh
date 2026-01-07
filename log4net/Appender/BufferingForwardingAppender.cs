using System;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x0200006B RID: 107
	public class BufferingForwardingAppender : BufferingAppenderSkeleton, IAppenderAttachable
	{
		// Token: 0x060002D2 RID: 722 RVA: 0x00008610 File Offset: 0x00007610
		protected override void OnClose()
		{
			lock (this)
			{
				base.OnClose();
				if (this.m_appenderAttachedImpl != null)
				{
					this.m_appenderAttachedImpl.RemoveAllAppenders();
				}
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00008658 File Offset: 0x00007658
		protected override void SendBuffer(LoggingEvent[] events)
		{
			if (this.m_appenderAttachedImpl != null)
			{
				this.m_appenderAttachedImpl.AppendLoopOnAppenders(events);
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00008670 File Offset: 0x00007670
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

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x000086CC File Offset: 0x000076CC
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

		// Token: 0x060002D6 RID: 726 RVA: 0x00008718 File Offset: 0x00007718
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

		// Token: 0x060002D7 RID: 727 RVA: 0x00008764 File Offset: 0x00007764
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

		// Token: 0x060002D8 RID: 728 RVA: 0x000087AC File Offset: 0x000077AC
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

		// Token: 0x060002D9 RID: 729 RVA: 0x000087F8 File Offset: 0x000077F8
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

		// Token: 0x040000E7 RID: 231
		private AppenderAttachedImpl m_appenderAttachedImpl;
	}
}
