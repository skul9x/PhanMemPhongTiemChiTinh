using System;
using System.Security;
using log4net.Appender;
using log4net.Core;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x02000055 RID: 85
	public abstract class Logger : IAppenderAttachable, ILogger
	{
		// Token: 0x0600020F RID: 527 RVA: 0x000060AE File Offset: 0x000050AE
		protected Logger(string name)
		{
			this.m_name = string.Intern(name);
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000210 RID: 528 RVA: 0x000060D4 File Offset: 0x000050D4
		// (set) Token: 0x06000211 RID: 529 RVA: 0x000060DC File Offset: 0x000050DC
		public virtual Logger Parent
		{
			get
			{
				return this.m_parent;
			}
			set
			{
				this.m_parent = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000212 RID: 530 RVA: 0x000060E5 File Offset: 0x000050E5
		// (set) Token: 0x06000213 RID: 531 RVA: 0x000060ED File Offset: 0x000050ED
		public virtual bool Additivity
		{
			get
			{
				return this.m_additive;
			}
			set
			{
				this.m_additive = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000214 RID: 532 RVA: 0x000060F8 File Offset: 0x000050F8
		public virtual Level EffectiveLevel
		{
			get
			{
				for (Logger logger = this; logger != null; logger = logger.m_parent)
				{
					Level level = logger.m_level;
					if (level != null)
					{
						return level;
					}
				}
				return null;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00006120 File Offset: 0x00005120
		// (set) Token: 0x06000216 RID: 534 RVA: 0x00006128 File Offset: 0x00005128
		public virtual Hierarchy Hierarchy
		{
			get
			{
				return this.m_hierarchy;
			}
			set
			{
				this.m_hierarchy = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00006131 File Offset: 0x00005131
		// (set) Token: 0x06000218 RID: 536 RVA: 0x00006139 File Offset: 0x00005139
		public virtual Level Level
		{
			get
			{
				return this.m_level;
			}
			set
			{
				this.m_level = value;
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00006144 File Offset: 0x00005144
		public virtual void AddAppender(IAppender newAppender)
		{
			if (newAppender == null)
			{
				throw new ArgumentNullException("newAppender");
			}
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl == null)
				{
					this.m_appenderAttachedImpl = new AppenderAttachedImpl();
				}
				this.m_appenderAttachedImpl.AddAppender(newAppender);
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600021A RID: 538 RVA: 0x000061A8 File Offset: 0x000051A8
		public virtual AppenderCollection Appenders
		{
			get
			{
				this.m_appenderLock.AcquireReaderLock();
				AppenderCollection result;
				try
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
				finally
				{
					this.m_appenderLock.ReleaseReaderLock();
				}
				return result;
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000061FC File Offset: 0x000051FC
		public virtual IAppender GetAppender(string name)
		{
			this.m_appenderLock.AcquireReaderLock();
			IAppender result;
			try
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
			finally
			{
				this.m_appenderLock.ReleaseReaderLock();
			}
			return result;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00006250 File Offset: 0x00005250
		public virtual void RemoveAllAppenders()
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl != null)
				{
					this.m_appenderAttachedImpl.RemoveAllAppenders();
					this.m_appenderAttachedImpl = null;
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000062A0 File Offset: 0x000052A0
		public virtual IAppender RemoveAppender(IAppender appender)
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (appender != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(appender);
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
			return null;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000062F4 File Offset: 0x000052F4
		public virtual IAppender RemoveAppender(string name)
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (name != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(name);
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
			return null;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00006348 File Offset: 0x00005348
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00006350 File Offset: 0x00005350
		public virtual void Log(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception)
		{
			try
			{
				if (this.IsEnabledFor(level))
				{
					this.ForcedLog((callerStackBoundaryDeclaringType != null) ? callerStackBoundaryDeclaringType : Logger.ThisDeclaringType, level, message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error("Log: Exception while logging", exception2);
			}
			catch
			{
				LogLog.Error("Log: Exception while logging");
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000063B4 File Offset: 0x000053B4
		public virtual void Log(LoggingEvent logEvent)
		{
			try
			{
				if (logEvent != null && this.IsEnabledFor(logEvent.Level))
				{
					this.ForcedLog(logEvent);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error("Log: Exception while logging", exception);
			}
			catch
			{
				LogLog.Error("Log: Exception while logging");
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00006414 File Offset: 0x00005414
		public virtual bool IsEnabledFor(Level level)
		{
			try
			{
				if (level != null)
				{
					if (this.m_hierarchy.IsDisabled(level))
					{
						return false;
					}
					return level >= this.EffectiveLevel;
				}
			}
			catch (Exception exception)
			{
				LogLog.Error("Log: Exception while logging", exception);
			}
			catch
			{
				LogLog.Error("Log: Exception while logging");
			}
			return false;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00006488 File Offset: 0x00005488
		public ILoggerRepository Repository
		{
			get
			{
				return this.m_hierarchy;
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00006490 File Offset: 0x00005490
		protected virtual void CallAppenders(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			int num = 0;
			for (Logger logger = this; logger != null; logger = logger.m_parent)
			{
				if (logger.m_appenderAttachedImpl != null)
				{
					logger.m_appenderLock.AcquireReaderLock();
					try
					{
						if (logger.m_appenderAttachedImpl != null)
						{
							num += logger.m_appenderAttachedImpl.AppendLoopOnAppenders(loggingEvent);
						}
					}
					finally
					{
						logger.m_appenderLock.ReleaseReaderLock();
					}
				}
				if (!logger.m_additive)
				{
					break;
				}
			}
			if (!this.m_hierarchy.EmittedNoAppenderWarning && num == 0)
			{
				LogLog.Debug(string.Concat(new string[]
				{
					"Logger: No appenders could be found for logger [",
					this.Name,
					"] repository [",
					this.Repository.Name,
					"]"
				}));
				LogLog.Debug("Logger: Please initialize the log4net system properly.");
				try
				{
					LogLog.Debug("Logger:    Current AppDomain context information: ");
					LogLog.Debug("Logger:       BaseDirectory   : " + SystemInfo.ApplicationBaseDirectory);
					LogLog.Debug("Logger:       FriendlyName    : " + AppDomain.CurrentDomain.FriendlyName);
					LogLog.Debug("Logger:       DynamicDirectory: " + AppDomain.CurrentDomain.DynamicDirectory);
				}
				catch (SecurityException)
				{
				}
				this.m_hierarchy.EmittedNoAppenderWarning = true;
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x000065DC File Offset: 0x000055DC
		public virtual void CloseNestedAppenders()
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl != null)
				{
					AppenderCollection appenders = this.m_appenderAttachedImpl.Appenders;
					foreach (IAppender appender in appenders)
					{
						if (appender is IAppenderAttachable)
						{
							appender.Close();
						}
					}
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000666C File Offset: 0x0000566C
		public virtual void Log(Level level, object message, Exception exception)
		{
			if (this.IsEnabledFor(level))
			{
				this.ForcedLog(Logger.ThisDeclaringType, level, message, exception);
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00006685 File Offset: 0x00005685
		protected virtual void ForcedLog(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception)
		{
			this.CallAppenders(new LoggingEvent(callerStackBoundaryDeclaringType, this.Hierarchy, this.Name, level, message, exception));
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000066A3 File Offset: 0x000056A3
		protected virtual void ForcedLog(LoggingEvent logEvent)
		{
			logEvent.EnsureRepository(this.Hierarchy);
			this.CallAppenders(logEvent);
		}

		// Token: 0x0400008C RID: 140
		private static readonly Type ThisDeclaringType = typeof(Logger);

		// Token: 0x0400008D RID: 141
		private readonly string m_name;

		// Token: 0x0400008E RID: 142
		private Level m_level;

		// Token: 0x0400008F RID: 143
		private Logger m_parent;

		// Token: 0x04000090 RID: 144
		private Hierarchy m_hierarchy;

		// Token: 0x04000091 RID: 145
		private AppenderAttachedImpl m_appenderAttachedImpl;

		// Token: 0x04000092 RID: 146
		private bool m_additive = true;

		// Token: 0x04000093 RID: 147
		private readonly ReaderWriterLock m_appenderLock = new ReaderWriterLock();
	}
}
