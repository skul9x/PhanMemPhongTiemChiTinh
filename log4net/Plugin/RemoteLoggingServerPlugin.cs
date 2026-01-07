using System;
using System.Runtime.Remoting;
using log4net.Appender;
using log4net.Core;
using log4net.Repository;
using log4net.Util;

namespace log4net.Plugin
{
	// Token: 0x020000CE RID: 206
	public class RemoteLoggingServerPlugin : PluginSkeleton
	{
		// Token: 0x0600061F RID: 1567 RVA: 0x00012548 File Offset: 0x00011548
		public RemoteLoggingServerPlugin() : base("RemoteLoggingServerPlugin:Unset URI")
		{
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00012555 File Offset: 0x00011555
		public RemoteLoggingServerPlugin(string sinkUri) : base("RemoteLoggingServerPlugin:" + sinkUri)
		{
			this.m_sinkUri = sinkUri;
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x0001256F File Offset: 0x0001156F
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x00012577 File Offset: 0x00011577
		public virtual string SinkUri
		{
			get
			{
				return this.m_sinkUri;
			}
			set
			{
				this.m_sinkUri = value;
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00012580 File Offset: 0x00011580
		public override void Attach(ILoggerRepository repository)
		{
			base.Attach(repository);
			this.m_sink = new RemoteLoggingServerPlugin.RemoteLoggingSinkImpl(repository);
			try
			{
				RemotingServices.Marshal(this.m_sink, this.m_sinkUri, typeof(RemotingAppender.IRemoteLoggingSink));
			}
			catch (Exception exception)
			{
				LogLog.Error("RemoteLoggingServerPlugin: Failed to Marshal remoting sink", exception);
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x000125DC File Offset: 0x000115DC
		public override void Shutdown()
		{
			RemotingServices.Disconnect(this.m_sink);
			this.m_sink = null;
			base.Shutdown();
		}

		// Token: 0x0400022A RID: 554
		private RemoteLoggingServerPlugin.RemoteLoggingSinkImpl m_sink;

		// Token: 0x0400022B RID: 555
		private string m_sinkUri;

		// Token: 0x020000D1 RID: 209
		private class RemoteLoggingSinkImpl : MarshalByRefObject, RemotingAppender.IRemoteLoggingSink
		{
			// Token: 0x0600062F RID: 1583 RVA: 0x00012784 File Offset: 0x00011784
			public RemoteLoggingSinkImpl(ILoggerRepository repository)
			{
				this.m_repository = repository;
			}

			// Token: 0x06000630 RID: 1584 RVA: 0x00012794 File Offset: 0x00011794
			public void LogEvents(LoggingEvent[] events)
			{
				if (events != null)
				{
					foreach (LoggingEvent loggingEvent in events)
					{
						if (loggingEvent != null)
						{
							this.m_repository.Log(loggingEvent);
						}
					}
				}
			}

			// Token: 0x06000631 RID: 1585 RVA: 0x000127C7 File Offset: 0x000117C7
			public override object InitializeLifetimeService()
			{
				return null;
			}

			// Token: 0x04000230 RID: 560
			private readonly ILoggerRepository m_repository;
		}
	}
}
