using System;
using log4net.Appender;
using log4net.Core;
using log4net.ObjectRenderer;
using log4net.Plugin;
using log4net.Util;

namespace log4net.Repository
{
	// Token: 0x0200002A RID: 42
	public abstract class LoggerRepositorySkeleton : ILoggerRepository
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600010A RID: 266 RVA: 0x00003D1A File Offset: 0x00002D1A
		// (remove) Token: 0x0600010B RID: 267 RVA: 0x00003D33 File Offset: 0x00002D33
		private event LoggerRepositoryShutdownEventHandler m_shutdownEvent;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600010C RID: 268 RVA: 0x00003D4C File Offset: 0x00002D4C
		// (remove) Token: 0x0600010D RID: 269 RVA: 0x00003D65 File Offset: 0x00002D65
		private event LoggerRepositoryConfigurationResetEventHandler m_configurationResetEvent;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600010E RID: 270 RVA: 0x00003D7E File Offset: 0x00002D7E
		// (remove) Token: 0x0600010F RID: 271 RVA: 0x00003D97 File Offset: 0x00002D97
		private event LoggerRepositoryConfigurationChangedEventHandler m_configurationChangedEvent;

		// Token: 0x06000110 RID: 272 RVA: 0x00003DB0 File Offset: 0x00002DB0
		protected LoggerRepositorySkeleton() : this(new PropertiesDictionary())
		{
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00003DC0 File Offset: 0x00002DC0
		protected LoggerRepositorySkeleton(PropertiesDictionary properties)
		{
			this.m_properties = properties;
			this.m_rendererMap = new RendererMap();
			this.m_pluginMap = new PluginMap(this);
			this.m_levelMap = new LevelMap();
			this.m_configured = false;
			this.AddBuiltinLevels();
			this.m_threshold = Level.All;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00003E14 File Offset: 0x00002E14
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00003E1C File Offset: 0x00002E1C
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00003E25 File Offset: 0x00002E25
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00003E2D File Offset: 0x00002E2D
		public virtual Level Threshold
		{
			get
			{
				return this.m_threshold;
			}
			set
			{
				if (value != null)
				{
					this.m_threshold = value;
					return;
				}
				LogLog.Warn("LoggerRepositorySkeleton: Threshold cannot be set to null. Setting to ALL");
				this.m_threshold = Level.All;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00003E55 File Offset: 0x00002E55
		public virtual RendererMap RendererMap
		{
			get
			{
				return this.m_rendererMap;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00003E5D File Offset: 0x00002E5D
		public virtual PluginMap PluginMap
		{
			get
			{
				return this.m_pluginMap;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00003E65 File Offset: 0x00002E65
		public virtual LevelMap LevelMap
		{
			get
			{
				return this.m_levelMap;
			}
		}

		// Token: 0x06000119 RID: 281
		public abstract ILogger Exists(string name);

		// Token: 0x0600011A RID: 282
		public abstract ILogger[] GetCurrentLoggers();

		// Token: 0x0600011B RID: 283
		public abstract ILogger GetLogger(string name);

		// Token: 0x0600011C RID: 284 RVA: 0x00003E70 File Offset: 0x00002E70
		public virtual void Shutdown()
		{
			foreach (IPlugin plugin in this.PluginMap.AllPlugins)
			{
				plugin.Shutdown();
			}
			this.OnShutdown(null);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00003ED0 File Offset: 0x00002ED0
		public virtual void ResetConfiguration()
		{
			this.m_rendererMap.Clear();
			this.m_levelMap.Clear();
			this.AddBuiltinLevels();
			this.Configured = false;
			this.OnConfigurationReset(null);
		}

		// Token: 0x0600011E RID: 286
		public abstract void Log(LoggingEvent logEvent);

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00003EFC File Offset: 0x00002EFC
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00003F04 File Offset: 0x00002F04
		public virtual bool Configured
		{
			get
			{
				return this.m_configured;
			}
			set
			{
				this.m_configured = value;
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000121 RID: 289 RVA: 0x00003F0D File Offset: 0x00002F0D
		// (remove) Token: 0x06000122 RID: 290 RVA: 0x00003F26 File Offset: 0x00002F26
		public event LoggerRepositoryShutdownEventHandler ShutdownEvent
		{
			add
			{
				this.m_shutdownEvent = (LoggerRepositoryShutdownEventHandler)Delegate.Combine(this.m_shutdownEvent, value);
			}
			remove
			{
				this.m_shutdownEvent = (LoggerRepositoryShutdownEventHandler)Delegate.Remove(this.m_shutdownEvent, value);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000123 RID: 291 RVA: 0x00003F3F File Offset: 0x00002F3F
		// (remove) Token: 0x06000124 RID: 292 RVA: 0x00003F58 File Offset: 0x00002F58
		public event LoggerRepositoryConfigurationResetEventHandler ConfigurationReset
		{
			add
			{
				this.m_configurationResetEvent = (LoggerRepositoryConfigurationResetEventHandler)Delegate.Combine(this.m_configurationResetEvent, value);
			}
			remove
			{
				this.m_configurationResetEvent = (LoggerRepositoryConfigurationResetEventHandler)Delegate.Remove(this.m_configurationResetEvent, value);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000125 RID: 293 RVA: 0x00003F71 File Offset: 0x00002F71
		// (remove) Token: 0x06000126 RID: 294 RVA: 0x00003F8A File Offset: 0x00002F8A
		public event LoggerRepositoryConfigurationChangedEventHandler ConfigurationChanged
		{
			add
			{
				this.m_configurationChangedEvent = (LoggerRepositoryConfigurationChangedEventHandler)Delegate.Combine(this.m_configurationChangedEvent, value);
			}
			remove
			{
				this.m_configurationChangedEvent = (LoggerRepositoryConfigurationChangedEventHandler)Delegate.Remove(this.m_configurationChangedEvent, value);
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00003FA3 File Offset: 0x00002FA3
		public PropertiesDictionary Properties
		{
			get
			{
				return this.m_properties;
			}
		}

		// Token: 0x06000128 RID: 296
		public abstract IAppender[] GetAppenders();

		// Token: 0x06000129 RID: 297 RVA: 0x00003FAC File Offset: 0x00002FAC
		private void AddBuiltinLevels()
		{
			this.m_levelMap.Add(Level.Off);
			this.m_levelMap.Add(Level.Emergency);
			this.m_levelMap.Add(Level.Fatal);
			this.m_levelMap.Add(Level.Alert);
			this.m_levelMap.Add(Level.Critical);
			this.m_levelMap.Add(Level.Severe);
			this.m_levelMap.Add(Level.Error);
			this.m_levelMap.Add(Level.Warn);
			this.m_levelMap.Add(Level.Notice);
			this.m_levelMap.Add(Level.Info);
			this.m_levelMap.Add(Level.Debug);
			this.m_levelMap.Add(Level.Fine);
			this.m_levelMap.Add(Level.Trace);
			this.m_levelMap.Add(Level.Finer);
			this.m_levelMap.Add(Level.Verbose);
			this.m_levelMap.Add(Level.Finest);
			this.m_levelMap.Add(Level.All);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000040C9 File Offset: 0x000030C9
		public virtual void AddRenderer(Type typeToRender, IObjectRenderer rendererInstance)
		{
			if (typeToRender == null)
			{
				throw new ArgumentNullException("typeToRender");
			}
			if (rendererInstance == null)
			{
				throw new ArgumentNullException("rendererInstance");
			}
			this.m_rendererMap.Put(typeToRender, rendererInstance);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000040F4 File Offset: 0x000030F4
		protected virtual void OnShutdown(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryShutdownEventHandler shutdownEvent = this.m_shutdownEvent;
			if (shutdownEvent != null)
			{
				shutdownEvent(this, e);
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00004120 File Offset: 0x00003120
		protected virtual void OnConfigurationReset(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryConfigurationResetEventHandler configurationResetEvent = this.m_configurationResetEvent;
			if (configurationResetEvent != null)
			{
				configurationResetEvent(this, e);
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000414C File Offset: 0x0000314C
		protected virtual void OnConfigurationChanged(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryConfigurationChangedEventHandler configurationChangedEvent = this.m_configurationChangedEvent;
			if (configurationChangedEvent != null)
			{
				configurationChangedEvent(this, EventArgs.Empty);
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00004179 File Offset: 0x00003179
		public void RaiseConfigurationChanged(EventArgs e)
		{
			this.OnConfigurationChanged(e);
		}

		// Token: 0x04000051 RID: 81
		private string m_name;

		// Token: 0x04000052 RID: 82
		private RendererMap m_rendererMap;

		// Token: 0x04000053 RID: 83
		private PluginMap m_pluginMap;

		// Token: 0x04000054 RID: 84
		private LevelMap m_levelMap;

		// Token: 0x04000055 RID: 85
		private Level m_threshold;

		// Token: 0x04000056 RID: 86
		private bool m_configured;

		// Token: 0x0400005A RID: 90
		private PropertiesDictionary m_properties;
	}
}
