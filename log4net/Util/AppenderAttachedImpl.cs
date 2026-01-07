using System;
using log4net.Appender;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x02000051 RID: 81
	public class AppenderAttachedImpl : IAppenderAttachable
	{
		// Token: 0x060001FE RID: 510 RVA: 0x00005D40 File Offset: 0x00004D40
		public int AppendLoopOnAppenders(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			if (this.m_appenderList == null)
			{
				return 0;
			}
			if (this.m_appenderArray == null)
			{
				this.m_appenderArray = this.m_appenderList.ToArray();
			}
			foreach (IAppender appender in this.m_appenderArray)
			{
				try
				{
					appender.DoAppend(loggingEvent);
				}
				catch (Exception exception)
				{
					LogLog.Error("AppenderAttachedImpl: Failed to append to appender [" + appender.Name + "]", exception);
				}
			}
			return this.m_appenderList.Count;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00005DDC File Offset: 0x00004DDC
		public int AppendLoopOnAppenders(LoggingEvent[] loggingEvents)
		{
			if (loggingEvents == null)
			{
				throw new ArgumentNullException("loggingEvents");
			}
			if (loggingEvents.Length == 0)
			{
				throw new ArgumentException("loggingEvents array must not be empty", "loggingEvents");
			}
			if (loggingEvents.Length == 1)
			{
				return this.AppendLoopOnAppenders(loggingEvents[0]);
			}
			if (this.m_appenderList == null)
			{
				return 0;
			}
			if (this.m_appenderArray == null)
			{
				this.m_appenderArray = this.m_appenderList.ToArray();
			}
			foreach (IAppender appender in this.m_appenderArray)
			{
				try
				{
					AppenderAttachedImpl.CallAppend(appender, loggingEvents);
				}
				catch (Exception exception)
				{
					LogLog.Error("AppenderAttachedImpl: Failed to append to appender [" + appender.Name + "]", exception);
				}
			}
			return this.m_appenderList.Count;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00005E9C File Offset: 0x00004E9C
		private static void CallAppend(IAppender appender, LoggingEvent[] loggingEvents)
		{
			IBulkAppender bulkAppender = appender as IBulkAppender;
			if (bulkAppender != null)
			{
				bulkAppender.DoAppend(loggingEvents);
				return;
			}
			foreach (LoggingEvent loggingEvent in loggingEvents)
			{
				appender.DoAppend(loggingEvent);
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00005ED8 File Offset: 0x00004ED8
		public void AddAppender(IAppender newAppender)
		{
			if (newAppender == null)
			{
				throw new ArgumentNullException("newAppender");
			}
			this.m_appenderArray = null;
			if (this.m_appenderList == null)
			{
				this.m_appenderList = new AppenderCollection(1);
			}
			if (!this.m_appenderList.Contains(newAppender))
			{
				this.m_appenderList.Add(newAppender);
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000202 RID: 514 RVA: 0x00005F29 File Offset: 0x00004F29
		public AppenderCollection Appenders
		{
			get
			{
				if (this.m_appenderList == null)
				{
					return AppenderCollection.EmptyCollection;
				}
				return AppenderCollection.ReadOnly(this.m_appenderList);
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00005F44 File Offset: 0x00004F44
		public IAppender GetAppender(string name)
		{
			if (this.m_appenderList != null && name != null)
			{
				foreach (IAppender appender in this.m_appenderList)
				{
					if (name == appender.Name)
					{
						return appender;
					}
				}
			}
			return null;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00005FB4 File Offset: 0x00004FB4
		public void RemoveAllAppenders()
		{
			if (this.m_appenderList != null)
			{
				foreach (IAppender appender in this.m_appenderList)
				{
					try
					{
						appender.Close();
					}
					catch (Exception exception)
					{
						LogLog.Error("AppenderAttachedImpl: Failed to Close appender [" + appender.Name + "]", exception);
					}
				}
				this.m_appenderList = null;
				this.m_appenderArray = null;
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000604C File Offset: 0x0000504C
		public IAppender RemoveAppender(IAppender appender)
		{
			if (appender != null && this.m_appenderList != null)
			{
				this.m_appenderList.Remove(appender);
				if (this.m_appenderList.Count == 0)
				{
					this.m_appenderList = null;
				}
				this.m_appenderArray = null;
			}
			return appender;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00006081 File Offset: 0x00005081
		public IAppender RemoveAppender(string name)
		{
			return this.RemoveAppender(this.GetAppender(name));
		}

		// Token: 0x0400008A RID: 138
		private AppenderCollection m_appenderList;

		// Token: 0x0400008B RID: 139
		private IAppender[] m_appenderArray;
	}
}
