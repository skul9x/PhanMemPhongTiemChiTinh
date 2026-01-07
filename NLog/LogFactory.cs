using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using NLog.Common;
using NLog.Config;
using NLog.Internal;
using NLog.Targets;

namespace NLog
{
	/// <summary>
	/// Creates and manages instances of <see cref="T:NLog.Logger" /> objects.
	/// </summary>
	// Token: 0x020000DE RID: 222
	public class LogFactory : IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogFactory" /> class.
		/// </summary>
		// Token: 0x0600054E RID: 1358 RVA: 0x0000E842 File Offset: 0x0000CA42
		public LogFactory()
		{
			this.watcher = new MultiFileWatcher();
			this.watcher.OnChange += this.ConfigFileChanged;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogFactory" /> class.
		/// </summary>
		/// <param name="config">The config.</param>
		// Token: 0x0600054F RID: 1359 RVA: 0x0000E882 File Offset: 0x0000CA82
		public LogFactory(LoggingConfiguration config) : this()
		{
			this.Configuration = config;
		}

		/// <summary>
		/// Occurs when logging <see cref="P:NLog.LogFactory.Configuration" /> changes.
		/// </summary>
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000550 RID: 1360 RVA: 0x0000E891 File Offset: 0x0000CA91
		// (remove) Token: 0x06000551 RID: 1361 RVA: 0x0000E8AA File Offset: 0x0000CAAA
		public event EventHandler<LoggingConfigurationChangedEventArgs> ConfigurationChanged;

		/// <summary>
		/// Occurs when logging <see cref="P:NLog.LogFactory.Configuration" /> gets reloaded.
		/// </summary>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000552 RID: 1362 RVA: 0x0000E8C3 File Offset: 0x0000CAC3
		// (remove) Token: 0x06000553 RID: 1363 RVA: 0x0000E8DC File Offset: 0x0000CADC
		public event EventHandler<LoggingConfigurationReloadedEventArgs> ConfigurationReloaded;

		/// <summary>
		/// Gets or sets a value indicating whether exceptions should be thrown.
		/// </summary>
		/// <value>A value of <c>true</c> if exceptiosn should be thrown; otherwise, <c>false</c>.</value>
		/// <remarks>By default exceptions
		/// are not thrown under any circumstances.
		/// </remarks>
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x0000E8F5 File Offset: 0x0000CAF5
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x0000E8FD File Offset: 0x0000CAFD
		public bool ThrowExceptions { get; set; }

		/// <summary>
		/// Gets or sets the current logging configuration.
		/// </summary>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0000E908 File Offset: 0x0000CB08
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x0000EA14 File Offset: 0x0000CC14
		public LoggingConfiguration Configuration
		{
			get
			{
				LoggingConfiguration result;
				lock (this)
				{
					if (this.configLoaded)
					{
						result = this.config;
					}
					else
					{
						this.configLoaded = true;
						if (this.config == null)
						{
							this.config = XmlLoggingConfiguration.AppConfig;
						}
						if (this.config == null)
						{
							foreach (string text in LogFactory.GetCandidateFileNames())
							{
								if (File.Exists(text))
								{
									InternalLogger.Debug("Attempting to load config from {0}", new object[]
									{
										text
									});
									this.config = new XmlLoggingConfiguration(text);
								}
							}
						}
						if (this.config != null)
						{
							LogFactory.Dump(this.config);
							this.watcher.Watch(this.config.FileNamesToWatch);
						}
						if (this.config != null)
						{
							this.config.InitializeAll();
						}
						result = this.config;
					}
				}
				return result;
			}
			set
			{
				try
				{
					this.watcher.StopWatching();
				}
				catch (Exception ex)
				{
					if (ex.MustBeRethrown())
					{
						throw;
					}
					InternalLogger.Error("Cannot stop file watching: {0}", new object[]
					{
						ex
					});
				}
				lock (this)
				{
					LoggingConfiguration loggingConfiguration = this.config;
					if (loggingConfiguration != null)
					{
						InternalLogger.Info("Closing old configuration.");
						this.Flush();
						loggingConfiguration.Close();
					}
					this.config = value;
					this.configLoaded = true;
					if (this.config != null)
					{
						LogFactory.Dump(this.config);
						this.config.InitializeAll();
						this.ReconfigExistingLoggers(this.config);
						try
						{
							this.watcher.Watch(this.config.FileNamesToWatch);
						}
						catch (Exception ex2)
						{
							if (ex2.MustBeRethrown())
							{
								throw;
							}
							InternalLogger.Warn("Cannot start file watching: {0}", new object[]
							{
								ex2
							});
						}
					}
					EventHandler<LoggingConfigurationChangedEventArgs> configurationChanged = this.ConfigurationChanged;
					if (configurationChanged != null)
					{
						configurationChanged(this, new LoggingConfigurationChangedEventArgs(loggingConfiguration, value));
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the global log threshold. Log events below this threshold are not logged.
		/// </summary>
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0000EB40 File Offset: 0x0000CD40
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x0000EB48 File Offset: 0x0000CD48
		public LogLevel GlobalThreshold
		{
			get
			{
				return this.globalThreshold;
			}
			set
			{
				lock (this)
				{
					this.globalThreshold = value;
					this.ReconfigExistingLoggers();
				}
			}
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x0600055A RID: 1370 RVA: 0x0000EB84 File Offset: 0x0000CD84
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Creates a logger that discards all log messages.
		/// </summary>
		/// <returns>Null logger instance.</returns>
		// Token: 0x0600055B RID: 1371 RVA: 0x0000EB94 File Offset: 0x0000CD94
		public Logger CreateNullLogger()
		{
			TargetWithFilterChain[] targetsByLevel = new TargetWithFilterChain[LogLevel.MaxLevel.Ordinal + 1];
			Logger logger = new Logger();
			logger.Initialize(string.Empty, new LoggerConfiguration(targetsByLevel), this);
			return logger;
		}

		/// <summary>
		/// Gets the logger named after the currently-being-initialized class.
		/// </summary>
		/// <returns>The logger.</returns>
		/// <remarks>This is a slow-running method. 
		/// Make sure you're not doing this in a loop.</remarks>
		// Token: 0x0600055C RID: 1372 RVA: 0x0000EBCC File Offset: 0x0000CDCC
		[MethodImpl(MethodImplOptions.NoInlining)]
		public Logger GetCurrentClassLogger()
		{
			StackFrame stackFrame = new StackFrame(1, false);
			return this.GetLogger(stackFrame.GetMethod().DeclaringType.FullName);
		}

		/// <summary>
		/// Gets the logger named after the currently-being-initialized class.
		/// </summary>
		/// <param name="loggerType">The type of the logger to create. The type must inherit from NLog.Logger.</param>
		/// <returns>The logger.</returns>
		/// <remarks>This is a slow-running method. 
		/// Make sure you're not doing this in a loop.</remarks>
		// Token: 0x0600055D RID: 1373 RVA: 0x0000EBF8 File Offset: 0x0000CDF8
		[MethodImpl(MethodImplOptions.NoInlining)]
		public Logger GetCurrentClassLogger(Type loggerType)
		{
			StackFrame stackFrame = new StackFrame(1, false);
			return this.GetLogger(stackFrame.GetMethod().DeclaringType.FullName, loggerType);
		}

		/// <summary>
		/// Gets the specified named logger.
		/// </summary>
		/// <param name="name">Name of the logger.</param>
		/// <returns>The logger reference. Multiple calls to <c>GetLogger</c> with the same argument aren't guaranteed to return the same logger reference.</returns>
		// Token: 0x0600055E RID: 1374 RVA: 0x0000EC24 File Offset: 0x0000CE24
		public Logger GetLogger(string name)
		{
			return this.GetLogger(new LogFactory.LoggerCacheKey(typeof(Logger), name));
		}

		/// <summary>
		/// Gets the specified named logger.
		/// </summary>
		/// <param name="name">Name of the logger.</param>
		/// <param name="loggerType">The type of the logger to create. The type must inherit from NLog.Logger.</param>
		/// <returns>The logger reference. Multiple calls to <c>GetLogger</c> with the 
		/// same argument aren't guaranteed to return the same logger reference.</returns>
		// Token: 0x0600055F RID: 1375 RVA: 0x0000EC3C File Offset: 0x0000CE3C
		public Logger GetLogger(string name, Type loggerType)
		{
			return this.GetLogger(new LogFactory.LoggerCacheKey(loggerType, name));
		}

		/// <summary>
		/// Loops through all loggers previously returned by GetLogger
		/// and recalculates their target and filter list. Useful after modifying the configuration programmatically
		/// to ensure that all loggers have been properly configured.
		/// </summary>
		// Token: 0x06000560 RID: 1376 RVA: 0x0000EC4B File Offset: 0x0000CE4B
		public void ReconfigExistingLoggers()
		{
			this.ReconfigExistingLoggers(this.config);
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		// Token: 0x06000561 RID: 1377 RVA: 0x0000EC59 File Offset: 0x0000CE59
		public void Flush()
		{
			this.Flush(LogFactory.defaultFlushTimeout);
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="timeout">Maximum time to allow for the flush. Any messages after that time will be discarded.</param>
		// Token: 0x06000562 RID: 1378 RVA: 0x0000EC84 File Offset: 0x0000CE84
		public void Flush(TimeSpan timeout)
		{
			AsyncHelpers.RunSynchronously(delegate(AsyncContinuation cb)
			{
				this.Flush(cb, timeout);
			});
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="timeoutMilliseconds">Maximum time to allow for the flush. Any messages after that time will be discarded.</param>
		// Token: 0x06000563 RID: 1379 RVA: 0x0000ECB6 File Offset: 0x0000CEB6
		public void Flush(int timeoutMilliseconds)
		{
			this.Flush(TimeSpan.FromMilliseconds((double)timeoutMilliseconds));
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x06000564 RID: 1380 RVA: 0x0000ECC5 File Offset: 0x0000CEC5
		public void Flush(AsyncContinuation asyncContinuation)
		{
			this.Flush(asyncContinuation, TimeSpan.MaxValue);
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <param name="timeoutMilliseconds">Maximum time to allow for the flush. Any messages after that time will be discarded.</param>
		// Token: 0x06000565 RID: 1381 RVA: 0x0000ECD3 File Offset: 0x0000CED3
		public void Flush(AsyncContinuation asyncContinuation, int timeoutMilliseconds)
		{
			this.Flush(asyncContinuation, TimeSpan.FromMilliseconds((double)timeoutMilliseconds));
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <param name="timeout">Maximum time to allow for the flush. Any messages after that time will be discarded.</param>
		// Token: 0x06000566 RID: 1382 RVA: 0x0000ECE4 File Offset: 0x0000CEE4
		public void Flush(AsyncContinuation asyncContinuation, TimeSpan timeout)
		{
			InternalLogger.Trace("LogFactory.Flush({0})", new object[]
			{
				timeout
			});
			LoggingConfiguration configuration = this.Configuration;
			if (configuration != null)
			{
				InternalLogger.Trace("Flushing all targets...");
				configuration.FlushAllTargets(AsyncHelpers.WithTimeout(asyncContinuation, timeout));
				return;
			}
			asyncContinuation(null);
		}

		/// <summary>Decreases the log enable counter and if it reaches -1 
		/// the logs are disabled.</summary>
		/// <remarks>Logging is enabled if the number of <see cref="M:NLog.LogFactory.EnableLogging" /> calls is greater 
		/// than or equal to <see cref="M:NLog.LogFactory.DisableLogging" /> calls.</remarks>
		/// <returns>An object that iplements IDisposable whose Dispose() method
		/// reenables logging. To be used with C# <c>using ()</c> statement.</returns>
		// Token: 0x06000567 RID: 1383 RVA: 0x0000ED38 File Offset: 0x0000CF38
		public IDisposable DisableLogging()
		{
			lock (this)
			{
				this.logsEnabled--;
				if (this.logsEnabled == -1)
				{
					this.ReconfigExistingLoggers();
				}
			}
			return new LogFactory.LogEnabler(this);
		}

		/// <summary>Increases the log enable counter and if it reaches 0 the logs are disabled.</summary>
		/// <remarks>Logging is enabled if the number of <see cref="M:NLog.LogFactory.EnableLogging" /> calls is greater 
		/// than or equal to <see cref="M:NLog.LogFactory.DisableLogging" /> calls.</remarks>
		// Token: 0x06000568 RID: 1384 RVA: 0x0000ED8C File Offset: 0x0000CF8C
		public void EnableLogging()
		{
			lock (this)
			{
				this.logsEnabled++;
				if (this.logsEnabled == 0)
				{
					this.ReconfigExistingLoggers();
				}
			}
		}

		/// <summary>
		/// Returns <see langword="true" /> if logging is currently enabled.
		/// </summary>
		/// <returns>A value of <see langword="true" /> if logging is currently enabled, 
		/// <see langword="false" /> otherwise.</returns>
		/// <remarks>Logging is enabled if the number of <see cref="M:NLog.LogFactory.EnableLogging" /> calls is greater 
		/// than or equal to <see cref="M:NLog.LogFactory.DisableLogging" /> calls.</remarks>
		// Token: 0x06000569 RID: 1385 RVA: 0x0000EDD8 File Offset: 0x0000CFD8
		public bool IsLoggingEnabled()
		{
			return this.logsEnabled >= 0;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0000EDE8 File Offset: 0x0000CFE8
		internal void ReloadConfigOnTimer(object state)
		{
			LoggingConfiguration loggingConfiguration = (LoggingConfiguration)state;
			InternalLogger.Info("Reloading configuration...");
			lock (this)
			{
				if (this.reloadTimer != null)
				{
					this.reloadTimer.Dispose();
					this.reloadTimer = null;
				}
				this.watcher.StopWatching();
				try
				{
					if (this.Configuration != loggingConfiguration)
					{
						throw new NLogConfigurationException("Config changed in between. Not reloading.");
					}
					LoggingConfiguration loggingConfiguration2 = loggingConfiguration.Reload();
					if (loggingConfiguration2 == null)
					{
						throw new NLogConfigurationException("Configuration.Reload() returned null. Not reloading.");
					}
					this.Configuration = loggingConfiguration2;
					if (this.ConfigurationReloaded != null)
					{
						this.ConfigurationReloaded(true, null);
					}
				}
				catch (Exception exception)
				{
					if (exception.MustBeRethrown())
					{
						throw;
					}
					this.watcher.Watch(loggingConfiguration.FileNamesToWatch);
					EventHandler<LoggingConfigurationReloadedEventArgs> configurationReloaded = this.ConfigurationReloaded;
					if (configurationReloaded != null)
					{
						configurationReloaded(this, new LoggingConfigurationReloadedEventArgs(false, exception));
					}
				}
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0000EEE0 File Offset: 0x0000D0E0
		internal void ReconfigExistingLoggers(LoggingConfiguration configuration)
		{
			if (configuration != null)
			{
				configuration.EnsureInitialized();
			}
			foreach (WeakReference weakReference in this.loggerCache.Values.ToList<WeakReference>())
			{
				Logger logger = weakReference.Target as Logger;
				if (logger != null)
				{
					logger.SetConfiguration(this.GetConfigurationForLogger(logger.Name, configuration));
				}
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0000EF64 File Offset: 0x0000D164
		internal void GetTargetsByLevelForLogger(string name, IList<LoggingRule> rules, TargetWithFilterChain[] targetsByLevel, TargetWithFilterChain[] lastTargetsByLevel)
		{
			foreach (LoggingRule loggingRule in rules)
			{
				if (loggingRule.NameMatches(name))
				{
					for (int i = 0; i <= LogLevel.MaxLevel.Ordinal; i++)
					{
						if (i >= this.GlobalThreshold.Ordinal && loggingRule.IsLoggingEnabledForLevel(LogLevel.FromOrdinal(i)))
						{
							foreach (Target target in loggingRule.Targets)
							{
								TargetWithFilterChain targetWithFilterChain = new TargetWithFilterChain(target, loggingRule.Filters);
								if (lastTargetsByLevel[i] != null)
								{
									lastTargetsByLevel[i].NextInChain = targetWithFilterChain;
								}
								else
								{
									targetsByLevel[i] = targetWithFilterChain;
								}
								lastTargetsByLevel[i] = targetWithFilterChain;
							}
						}
					}
					this.GetTargetsByLevelForLogger(name, loggingRule.ChildRules, targetsByLevel, lastTargetsByLevel);
					if (loggingRule.Final)
					{
						break;
					}
				}
			}
			for (int j = 0; j <= LogLevel.MaxLevel.Ordinal; j++)
			{
				TargetWithFilterChain targetWithFilterChain2 = targetsByLevel[j];
				if (targetWithFilterChain2 != null)
				{
					targetWithFilterChain2.PrecalculateStackTraceUsage();
				}
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0000F094 File Offset: 0x0000D294
		internal LoggerConfiguration GetConfigurationForLogger(string name, LoggingConfiguration configuration)
		{
			TargetWithFilterChain[] array = new TargetWithFilterChain[LogLevel.MaxLevel.Ordinal + 1];
			TargetWithFilterChain[] lastTargetsByLevel = new TargetWithFilterChain[LogLevel.MaxLevel.Ordinal + 1];
			if (configuration != null && this.IsLoggingEnabled())
			{
				this.GetTargetsByLevelForLogger(name, configuration.LoggingRules, array, lastTargetsByLevel);
			}
			InternalLogger.Debug("Targets for {0} by level:", new object[]
			{
				name
			});
			for (int i = 0; i <= LogLevel.MaxLevel.Ordinal; i++)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} =>", new object[]
				{
					LogLevel.FromOrdinal(i)
				});
				for (TargetWithFilterChain targetWithFilterChain = array[i]; targetWithFilterChain != null; targetWithFilterChain = targetWithFilterChain.NextInChain)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " {0}", new object[]
					{
						targetWithFilterChain.Target.Name
					});
					if (targetWithFilterChain.FilterChain.Count > 0)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " ({0} filters)", new object[]
						{
							targetWithFilterChain.FilterChain.Count
						});
					}
				}
				InternalLogger.Debug(stringBuilder.ToString());
			}
			return new LoggerConfiguration(array);
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources.
		/// </summary>
		/// <param name="disposing">True to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x0600056E RID: 1390 RVA: 0x0000F1CD File Offset: 0x0000D3CD
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.watcher.Dispose();
				if (this.reloadTimer != null)
				{
					this.reloadTimer.Dispose();
					this.reloadTimer = null;
				}
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0000F3B4 File Offset: 0x0000D5B4
		private static IEnumerable<string> GetCandidateFileNames()
		{
			yield return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "NLog.config");
			string cf = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
			if (cf != null)
			{
				yield return Path.ChangeExtension(cf, ".nlog");
			}
			Assembly nlogAssembly = typeof(LogFactory).Assembly;
			if (!nlogAssembly.GlobalAssemblyCache)
			{
				string codeBase = nlogAssembly.GetName().CodeBase;
				if (!string.IsNullOrEmpty(codeBase))
				{
					Uri uri = new Uri(codeBase, UriKind.RelativeOrAbsolute);
					if (uri.Scheme == "file")
					{
						yield return uri.AbsolutePath + ".nlog";
					}
				}
			}
			yield break;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0000F3CA File Offset: 0x0000D5CA
		private static void Dump(LoggingConfiguration config)
		{
			if (!InternalLogger.IsDebugEnabled)
			{
				return;
			}
			config.Dump();
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0000F3DC File Offset: 0x0000D5DC
		private Logger GetLogger(LogFactory.LoggerCacheKey cacheKey)
		{
			Logger result;
			lock (this)
			{
				WeakReference weakReference;
				if (this.loggerCache.TryGetValue(cacheKey, out weakReference))
				{
					Logger logger = weakReference.Target as Logger;
					if (logger != null)
					{
						return logger;
					}
				}
				Logger logger2;
				if (cacheKey.ConcreteType != null && cacheKey.ConcreteType != typeof(Logger))
				{
					logger2 = (Logger)FactoryHelper.CreateInstance(cacheKey.ConcreteType);
				}
				else
				{
					logger2 = new Logger();
				}
				if (cacheKey.ConcreteType != null)
				{
					logger2.Initialize(cacheKey.Name, this.GetConfigurationForLogger(cacheKey.Name, this.Configuration), this);
				}
				this.loggerCache[cacheKey] = new WeakReference(logger2);
				result = logger2;
			}
			return result;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0000F4A0 File Offset: 0x0000D6A0
		private void ConfigFileChanged(object sender, EventArgs args)
		{
			InternalLogger.Info("Configuration file change detected! Reloading in {0}ms...", new object[]
			{
				1000
			});
			lock (this)
			{
				if (this.reloadTimer == null)
				{
					this.reloadTimer = new Timer(new TimerCallback(this.ReloadConfigOnTimer), this.Configuration, 1000, -1);
				}
				else
				{
					this.reloadTimer.Change(1000, -1);
				}
			}
		}

		// Token: 0x040001E4 RID: 484
		private const int ReconfigAfterFileChangedTimeout = 1000;

		// Token: 0x040001E5 RID: 485
		private readonly MultiFileWatcher watcher;

		// Token: 0x040001E6 RID: 486
		private readonly Dictionary<LogFactory.LoggerCacheKey, WeakReference> loggerCache = new Dictionary<LogFactory.LoggerCacheKey, WeakReference>();

		// Token: 0x040001E7 RID: 487
		private static TimeSpan defaultFlushTimeout = TimeSpan.FromSeconds(15.0);

		// Token: 0x040001E8 RID: 488
		private Timer reloadTimer;

		// Token: 0x040001E9 RID: 489
		private LoggingConfiguration config;

		// Token: 0x040001EA RID: 490
		private LogLevel globalThreshold = LogLevel.MinLevel;

		// Token: 0x040001EB RID: 491
		private bool configLoaded;

		// Token: 0x040001EC RID: 492
		private int logsEnabled;

		/// <summary>
		/// Logger cache key.
		/// </summary>
		// Token: 0x020000DF RID: 223
		internal class LoggerCacheKey
		{
			// Token: 0x06000574 RID: 1396 RVA: 0x0000F541 File Offset: 0x0000D741
			internal LoggerCacheKey(Type loggerConcreteType, string name)
			{
				this.ConcreteType = loggerConcreteType;
				this.Name = name;
			}

			// Token: 0x1700012E RID: 302
			// (get) Token: 0x06000575 RID: 1397 RVA: 0x0000F557 File Offset: 0x0000D757
			// (set) Token: 0x06000576 RID: 1398 RVA: 0x0000F55F File Offset: 0x0000D75F
			internal Type ConcreteType { get; private set; }

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x06000577 RID: 1399 RVA: 0x0000F568 File Offset: 0x0000D768
			// (set) Token: 0x06000578 RID: 1400 RVA: 0x0000F570 File Offset: 0x0000D770
			internal string Name { get; private set; }

			/// <summary>
			/// Serves as a hash function for a particular type.
			/// </summary>
			/// <returns>
			/// A hash code for the current <see cref="T:System.Object" />.
			/// </returns>
			// Token: 0x06000579 RID: 1401 RVA: 0x0000F579 File Offset: 0x0000D779
			public override int GetHashCode()
			{
				return this.ConcreteType.GetHashCode() ^ this.Name.GetHashCode();
			}

			/// <summary>
			/// Determines if two objects are equal in value.
			/// </summary>
			/// <param name="o">Other object to compare to.</param>
			/// <returns>True if objects are equal, false otherwise.</returns>
			// Token: 0x0600057A RID: 1402 RVA: 0x0000F594 File Offset: 0x0000D794
			public override bool Equals(object o)
			{
				LogFactory.LoggerCacheKey loggerCacheKey = o as LogFactory.LoggerCacheKey;
				return !object.ReferenceEquals(loggerCacheKey, null) && this.ConcreteType == loggerCacheKey.ConcreteType && loggerCacheKey.Name == this.Name;
			}
		}

		/// <summary>
		/// Enables logging in <see cref="M:System.IDisposable.Dispose" /> implementation.
		/// </summary>
		// Token: 0x020000E0 RID: 224
		private class LogEnabler : IDisposable
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:NLog.LogFactory.LogEnabler" /> class.
			/// </summary>
			/// <param name="factory">The factory.</param>
			// Token: 0x0600057B RID: 1403 RVA: 0x0000F5D4 File Offset: 0x0000D7D4
			public LogEnabler(LogFactory factory)
			{
				this.factory = factory;
			}

			/// <summary>
			/// Enables logging.
			/// </summary>
			// Token: 0x0600057C RID: 1404 RVA: 0x0000F5E3 File Offset: 0x0000D7E3
			void IDisposable.Dispose()
			{
				this.factory.EnableLogging();
			}

			// Token: 0x040001F2 RID: 498
			private LogFactory factory;
		}
	}
}
