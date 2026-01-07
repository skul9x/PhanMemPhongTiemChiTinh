using System;
using System.Collections.Generic;
using System.Threading;
using NLog.Common;
using NLog.Config;
using NLog.Internal;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Represents logging target.
	/// </summary>
	// Token: 0x020000F8 RID: 248
	[NLogConfigurationItem]
	public abstract class Target : ISupportsInitialize, IDisposable
	{
		/// <summary>
		/// Gets or sets the name of the target.
		/// </summary>
		/// <docgen category="General Options" order="10" />
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x0001478E File Offset: 0x0001298E
		// (set) Token: 0x0600077E RID: 1918 RVA: 0x00014796 File Offset: 0x00012996
		public string Name { get; set; }

		/// <summary>
		/// Gets the object which can be used to synchronize asynchronous operations that must rely on the .
		/// </summary>
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x0001479F File Offset: 0x0001299F
		protected object SyncRoot
		{
			get
			{
				return this.lockObject;
			}
		}

		/// <summary>
		/// Gets the logging configuration this target is part of.
		/// </summary>
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x000147A7 File Offset: 0x000129A7
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x000147AF File Offset: 0x000129AF
		private protected LoggingConfiguration LoggingConfiguration { protected get; private set; }

		/// <summary>
		/// Gets a value indicating whether the target has been initialized.
		/// </summary>
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x000147B8 File Offset: 0x000129B8
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x000147C0 File Offset: 0x000129C0
		private protected bool IsInitialized { protected get; private set; }

		/// <summary>
		/// Initializes this instance.
		/// </summary>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x06000784 RID: 1924 RVA: 0x000147C9 File Offset: 0x000129C9
		void ISupportsInitialize.Initialize(LoggingConfiguration configuration)
		{
			this.Initialize(configuration);
		}

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x06000785 RID: 1925 RVA: 0x000147D2 File Offset: 0x000129D2
		void ISupportsInitialize.Close()
		{
			this.Close();
		}

		/// <summary>
		/// Closes the target.
		/// </summary>
		// Token: 0x06000786 RID: 1926 RVA: 0x000147DA File Offset: 0x000129DA
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x06000787 RID: 1927 RVA: 0x000147EC File Offset: 0x000129EC
		public void Flush(AsyncContinuation asyncContinuation)
		{
			if (asyncContinuation == null)
			{
				throw new ArgumentNullException("asyncContinuation");
			}
			lock (this.SyncRoot)
			{
				if (!this.IsInitialized)
				{
					asyncContinuation(null);
				}
				else
				{
					asyncContinuation = AsyncHelpers.PreventMultipleCalls(asyncContinuation);
					try
					{
						this.FlushAsync(asyncContinuation);
					}
					catch (Exception exception)
					{
						if (exception.MustBeRethrown())
						{
							throw;
						}
						asyncContinuation(exception);
					}
				}
			}
		}

		/// <summary>
		/// Calls the <see cref="M:NLog.Layouts.Layout.Precalculate(NLog.LogEventInfo)" /> on each volatile layout
		/// used by this target.
		/// </summary>
		/// <param name="logEvent">
		/// The log event.
		/// </param>
		// Token: 0x06000788 RID: 1928 RVA: 0x00014870 File Offset: 0x00012A70
		public void PrecalculateVolatileLayouts(LogEventInfo logEvent)
		{
			lock (this.SyncRoot)
			{
				if (this.IsInitialized)
				{
					foreach (Layout layout in this.allLayouts)
					{
						layout.Precalculate(logEvent);
					}
				}
			}
		}

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that represents this instance.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents this instance.
		/// </returns>
		// Token: 0x06000789 RID: 1929 RVA: 0x000148F0 File Offset: 0x00012AF0
		public override string ToString()
		{
			TargetAttribute targetAttribute = (TargetAttribute)Attribute.GetCustomAttribute(base.GetType(), typeof(TargetAttribute));
			if (targetAttribute != null)
			{
				return targetAttribute.Name + " Target[" + (this.Name ?? "(unnamed)") + "]";
			}
			return base.GetType().Name;
		}

		/// <summary>
		/// Writes the log to the target.
		/// </summary>
		/// <param name="logEvent">Log event to write.</param>
		// Token: 0x0600078A RID: 1930 RVA: 0x0001494C File Offset: 0x00012B4C
		public void WriteAsyncLogEvent(AsyncLogEventInfo logEvent)
		{
			lock (this.SyncRoot)
			{
				if (!this.IsInitialized)
				{
					logEvent.Continuation(null);
				}
				else if (this.initializeException != null)
				{
					logEvent.Continuation(this.CreateInitException());
				}
				else
				{
					AsyncContinuation asyncContinuation = AsyncHelpers.PreventMultipleCalls(logEvent.Continuation);
					try
					{
						this.Write(logEvent.LogEvent.WithContinuation(asyncContinuation));
					}
					catch (Exception exception)
					{
						if (exception.MustBeRethrown())
						{
							throw;
						}
						asyncContinuation(exception);
					}
				}
			}
		}

		/// <summary>
		/// Writes the array of log events.
		/// </summary>
		/// <param name="logEvents">The log events.</param>
		// Token: 0x0600078B RID: 1931 RVA: 0x000149F4 File Offset: 0x00012BF4
		public void WriteAsyncLogEvents(params AsyncLogEventInfo[] logEvents)
		{
			lock (this.SyncRoot)
			{
				if (!this.IsInitialized)
				{
					foreach (AsyncLogEventInfo asyncLogEventInfo in logEvents)
					{
						asyncLogEventInfo.Continuation(null);
					}
				}
				else if (this.initializeException != null)
				{
					foreach (AsyncLogEventInfo asyncLogEventInfo2 in logEvents)
					{
						asyncLogEventInfo2.Continuation(this.CreateInitException());
					}
				}
				else
				{
					AsyncLogEventInfo[] array = new AsyncLogEventInfo[logEvents.Length];
					for (int k = 0; k < logEvents.Length; k++)
					{
						array[k] = logEvents[k].LogEvent.WithContinuation(AsyncHelpers.PreventMultipleCalls(logEvents[k].Continuation));
					}
					try
					{
						this.Write(array);
					}
					catch (Exception exception)
					{
						if (exception.MustBeRethrown())
						{
							throw;
						}
						foreach (AsyncLogEventInfo asyncLogEventInfo3 in array)
						{
							asyncLogEventInfo3.Continuation(exception);
						}
					}
				}
			}
		}

		/// <summary>
		/// Initializes this instance.
		/// </summary>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x0600078C RID: 1932 RVA: 0x00014B64 File Offset: 0x00012D64
		internal void Initialize(LoggingConfiguration configuration)
		{
			lock (this.SyncRoot)
			{
				this.LoggingConfiguration = configuration;
				if (!this.IsInitialized)
				{
					PropertyHelper.CheckRequiredParameters(this);
					this.IsInitialized = true;
					try
					{
						this.InitializeTarget();
						this.initializeException = null;
					}
					catch (Exception ex)
					{
						if (ex.MustBeRethrown())
						{
							throw;
						}
						this.initializeException = ex;
						InternalLogger.Error("Error initializing target {0} {1}.", new object[]
						{
							this,
							ex
						});
						throw;
					}
				}
			}
		}

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x0600078D RID: 1933 RVA: 0x00014BFC File Offset: 0x00012DFC
		internal void Close()
		{
			lock (this.SyncRoot)
			{
				this.LoggingConfiguration = null;
				if (this.IsInitialized)
				{
					this.IsInitialized = false;
					try
					{
						if (this.initializeException == null)
						{
							this.CloseTarget();
						}
					}
					catch (Exception ex)
					{
						if (ex.MustBeRethrown())
						{
							throw;
						}
						InternalLogger.Error("Error closing target {0} {1}.", new object[]
						{
							this,
							ex
						});
						throw;
					}
				}
			}
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00014CD4 File Offset: 0x00012ED4
		internal void WriteAsyncLogEvents(AsyncLogEventInfo[] logEventInfos, AsyncContinuation continuation)
		{
			if (logEventInfos.Length == 0)
			{
				continuation(null);
				return;
			}
			AsyncLogEventInfo[] array = new AsyncLogEventInfo[logEventInfos.Length];
			int remaining = logEventInfos.Length;
			for (int i = 0; i < logEventInfos.Length; i++)
			{
				AsyncContinuation originalContinuation = logEventInfos[i].Continuation;
				AsyncContinuation asyncContinuation = delegate(Exception ex)
				{
					originalContinuation(ex);
					if (Interlocked.Decrement(ref remaining) == 0)
					{
						continuation(null);
					}
				};
				array[i] = logEventInfos[i].LogEvent.WithContinuation(asyncContinuation);
			}
			this.WriteAsyncLogEvents(array);
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources.
		/// </summary>
		/// <param name="disposing">True to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x0600078F RID: 1935 RVA: 0x00014D85 File Offset: 0x00012F85
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.CloseTarget();
			}
		}

		/// <summary>
		/// Initializes the target. Can be used by inheriting classes
		/// to initialize logging.
		/// </summary>
		// Token: 0x06000790 RID: 1936 RVA: 0x00014D90 File Offset: 0x00012F90
		protected virtual void InitializeTarget()
		{
			this.GetAllLayouts();
		}

		/// <summary>
		/// Closes the target and releases any unmanaged resources.
		/// </summary>
		// Token: 0x06000791 RID: 1937 RVA: 0x00014D98 File Offset: 0x00012F98
		protected virtual void CloseTarget()
		{
		}

		/// <summary>
		/// Flush any pending log messages asynchronously (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x06000792 RID: 1938 RVA: 0x00014D9A File Offset: 0x00012F9A
		protected virtual void FlushAsync(AsyncContinuation asyncContinuation)
		{
			asyncContinuation(null);
		}

		/// <summary>
		/// Writes logging event to the log target.
		/// classes.
		/// </summary>
		/// <param name="logEvent">
		/// Logging event to be written out.
		/// </param>
		// Token: 0x06000793 RID: 1939 RVA: 0x00014DA3 File Offset: 0x00012FA3
		protected virtual void Write(LogEventInfo logEvent)
		{
		}

		/// <summary>
		/// Writes log event to the log target. Must be overridden in inheriting
		/// classes.
		/// </summary>
		/// <param name="logEvent">Log event to be written out.</param>
		// Token: 0x06000794 RID: 1940 RVA: 0x00014DA8 File Offset: 0x00012FA8
		protected virtual void Write(AsyncLogEventInfo logEvent)
		{
			try
			{
				this.Write(logEvent.LogEvent);
				logEvent.Continuation(null);
			}
			catch (Exception exception)
			{
				if (exception.MustBeRethrown())
				{
					throw;
				}
				logEvent.Continuation(exception);
			}
		}

		/// <summary>
		/// Writes an array of logging events to the log target. By default it iterates on all
		/// events and passes them to "Write" method. Inheriting classes can use this method to
		/// optimize batch writes.
		/// </summary>
		/// <param name="logEvents">Logging events to be written out.</param>
		// Token: 0x06000795 RID: 1941 RVA: 0x00014DFC File Offset: 0x00012FFC
		protected virtual void Write(AsyncLogEventInfo[] logEvents)
		{
			for (int i = 0; i < logEvents.Length; i++)
			{
				this.Write(logEvents[i]);
			}
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00014E29 File Offset: 0x00013029
		private Exception CreateInitException()
		{
			return new NLogRuntimeException("Target " + this + " failed to initialize.", this.initializeException);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00014E48 File Offset: 0x00013048
		private void GetAllLayouts()
		{
			this.allLayouts = new List<Layout>(ObjectGraphScanner.FindReachableObjects<Layout>(new object[]
			{
				this
			}));
			InternalLogger.Trace("{0} has {1} layouts", new object[]
			{
				this,
				this.allLayouts.Count
			});
		}

		// Token: 0x04000229 RID: 553
		private object lockObject = new object();

		// Token: 0x0400022A RID: 554
		private List<Layout> allLayouts;

		// Token: 0x0400022B RID: 555
		private Exception initializeException;
	}
}
