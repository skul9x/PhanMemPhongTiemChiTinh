using System;
using System.Collections;
using System.Xml;
using log4net.Appender;
using log4net.Core;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x0200002D RID: 45
	public class Hierarchy : LoggerRepositorySkeleton, IBasicRepositoryConfigurator, IXmlRepositoryConfigurator
	{
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000131 RID: 305 RVA: 0x00004182 File Offset: 0x00003182
		// (remove) Token: 0x06000132 RID: 306 RVA: 0x0000419B File Offset: 0x0000319B
		public event LoggerCreationEventHandler LoggerCreatedEvent
		{
			add
			{
				this.m_loggerCreatedEvent = (LoggerCreationEventHandler)Delegate.Combine(this.m_loggerCreatedEvent, value);
			}
			remove
			{
				this.m_loggerCreatedEvent = (LoggerCreationEventHandler)Delegate.Remove(this.m_loggerCreatedEvent, value);
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000041B4 File Offset: 0x000031B4
		public Hierarchy() : this(new DefaultLoggerFactory())
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000041C1 File Offset: 0x000031C1
		public Hierarchy(PropertiesDictionary properties) : this(properties, new DefaultLoggerFactory())
		{
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000041CF File Offset: 0x000031CF
		public Hierarchy(ILoggerFactory loggerFactory) : this(new PropertiesDictionary(), loggerFactory)
		{
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000041DD File Offset: 0x000031DD
		public Hierarchy(PropertiesDictionary properties, ILoggerFactory loggerFactory) : base(properties)
		{
			if (loggerFactory == null)
			{
				throw new ArgumentNullException("loggerFactory");
			}
			this.m_defaultFactory = loggerFactory;
			this.m_ht = Hashtable.Synchronized(new Hashtable());
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000420B File Offset: 0x0000320B
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00004213 File Offset: 0x00003213
		public bool EmittedNoAppenderWarning
		{
			get
			{
				return this.m_emittedNoAppenderWarning;
			}
			set
			{
				this.m_emittedNoAppenderWarning = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000421C File Offset: 0x0000321C
		public Logger Root
		{
			get
			{
				if (this.m_root == null)
				{
					lock (this)
					{
						if (this.m_root == null)
						{
							Logger logger = this.m_defaultFactory.CreateLogger(null);
							logger.Hierarchy = this;
							this.m_root = logger;
						}
					}
				}
				return this.m_root;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600013A RID: 314 RVA: 0x0000427C File Offset: 0x0000327C
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00004284 File Offset: 0x00003284
		public ILoggerFactory LoggerFactory
		{
			get
			{
				return this.m_defaultFactory;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_defaultFactory = value;
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000429B File Offset: 0x0000329B
		public override ILogger Exists(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.m_ht[new LoggerKey(name)] as Logger;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000042C4 File Offset: 0x000032C4
		public override ILogger[] GetCurrentLoggers()
		{
			ArrayList arrayList = new ArrayList(this.m_ht.Count);
			foreach (object obj in this.m_ht.Values)
			{
				if (obj is Logger)
				{
					arrayList.Add(obj);
				}
			}
			return (Logger[])arrayList.ToArray(typeof(Logger));
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000434C File Offset: 0x0000334C
		public override ILogger GetLogger(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.GetLogger(name, this.m_defaultFactory);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000436C File Offset: 0x0000336C
		public override void Shutdown()
		{
			LogLog.Debug("Hierarchy: Shutdown called on Hierarchy [" + this.Name + "]");
			this.Root.CloseNestedAppenders();
			lock (this.m_ht)
			{
				ILogger[] currentLoggers = this.GetCurrentLoggers();
				foreach (Logger logger in currentLoggers)
				{
					logger.CloseNestedAppenders();
				}
				this.Root.RemoveAllAppenders();
				foreach (Logger logger2 in currentLoggers)
				{
					logger2.RemoveAllAppenders();
				}
			}
			base.Shutdown();
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000442C File Offset: 0x0000342C
		public override void ResetConfiguration()
		{
			this.Root.Level = Level.Debug;
			this.Threshold = Level.All;
			lock (this.m_ht)
			{
				this.Shutdown();
				foreach (Logger logger in this.GetCurrentLoggers())
				{
					logger.Level = null;
					logger.Additivity = true;
				}
			}
			base.ResetConfiguration();
			this.OnConfigurationChanged(null);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000044BC File Offset: 0x000034BC
		public override void Log(LoggingEvent logEvent)
		{
			if (logEvent == null)
			{
				throw new ArgumentNullException("logEvent");
			}
			this.GetLogger(logEvent.LoggerName, this.m_defaultFactory).Log(logEvent);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000044E4 File Offset: 0x000034E4
		public override IAppender[] GetAppenders()
		{
			ArrayList arrayList = new ArrayList();
			Hierarchy.CollectAppenders(arrayList, this.Root);
			foreach (Logger container in this.GetCurrentLoggers())
			{
				Hierarchy.CollectAppenders(arrayList, container);
			}
			return (IAppender[])arrayList.ToArray(typeof(IAppender));
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00004540 File Offset: 0x00003540
		private static void CollectAppender(ArrayList appenderList, IAppender appender)
		{
			if (!appenderList.Contains(appender))
			{
				appenderList.Add(appender);
				IAppenderAttachable appenderAttachable = appender as IAppenderAttachable;
				if (appenderAttachable != null)
				{
					Hierarchy.CollectAppenders(appenderList, appenderAttachable);
				}
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00004570 File Offset: 0x00003570
		private static void CollectAppenders(ArrayList appenderList, IAppenderAttachable container)
		{
			foreach (IAppender appender in container.Appenders)
			{
				Hierarchy.CollectAppender(appenderList, appender);
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000045C4 File Offset: 0x000035C4
		void IBasicRepositoryConfigurator.Configure(IAppender appender)
		{
			this.BasicRepositoryConfigure(appender);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000045CD File Offset: 0x000035CD
		protected void BasicRepositoryConfigure(IAppender appender)
		{
			this.Root.AddAppender(appender);
			this.Configured = true;
			this.OnConfigurationChanged(null);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000045E9 File Offset: 0x000035E9
		void IXmlRepositoryConfigurator.Configure(XmlElement element)
		{
			this.XmlRepositoryConfigure(element);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000045F4 File Offset: 0x000035F4
		protected void XmlRepositoryConfigure(XmlElement element)
		{
			XmlHierarchyConfigurator xmlHierarchyConfigurator = new XmlHierarchyConfigurator(this);
			xmlHierarchyConfigurator.Configure(element);
			this.Configured = true;
			this.OnConfigurationChanged(null);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000461D File Offset: 0x0000361D
		public bool IsDisabled(Level level)
		{
			if (level == null)
			{
				throw new ArgumentNullException("level");
			}
			return !this.Configured || this.Threshold > level;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00004643 File Offset: 0x00003643
		public void Clear()
		{
			this.m_ht.Clear();
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00004650 File Offset: 0x00003650
		public Logger GetLogger(string name, ILoggerFactory factory)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
			LoggerKey key = new LoggerKey(name);
			Logger result;
			lock (this.m_ht)
			{
				object obj = this.m_ht[key];
				if (obj == null)
				{
					Logger logger = factory.CreateLogger(name);
					logger.Hierarchy = this;
					this.m_ht[key] = logger;
					this.UpdateParents(logger);
					this.OnLoggerCreationEvent(logger);
					result = logger;
				}
				else
				{
					Logger logger2 = obj as Logger;
					if (logger2 != null)
					{
						result = logger2;
					}
					else
					{
						ProvisionNode provisionNode = obj as ProvisionNode;
						if (provisionNode != null)
						{
							Logger logger = factory.CreateLogger(name);
							logger.Hierarchy = this;
							this.m_ht[key] = logger;
							this.UpdateChildren(provisionNode, logger);
							this.UpdateParents(logger);
							this.OnLoggerCreationEvent(logger);
							result = logger;
						}
						else
						{
							result = null;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00004740 File Offset: 0x00003740
		protected virtual void OnLoggerCreationEvent(Logger logger)
		{
			LoggerCreationEventHandler loggerCreatedEvent = this.m_loggerCreatedEvent;
			if (loggerCreatedEvent != null)
			{
				loggerCreatedEvent(this, new LoggerCreationEventArgs(logger));
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00004764 File Offset: 0x00003764
		private void UpdateParents(Logger log)
		{
			string name = log.Name;
			int length = name.Length;
			bool flag = false;
			for (int i = name.LastIndexOf('.', length - 1); i >= 0; i = name.LastIndexOf('.', i - 1))
			{
				string name2 = name.Substring(0, i);
				LoggerKey key = new LoggerKey(name2);
				object obj = this.m_ht[key];
				if (obj == null)
				{
					ProvisionNode value = new ProvisionNode(log);
					this.m_ht[key] = value;
				}
				else
				{
					Logger logger = obj as Logger;
					if (logger != null)
					{
						flag = true;
						log.Parent = logger;
						break;
					}
					ProvisionNode provisionNode = obj as ProvisionNode;
					if (provisionNode != null)
					{
						provisionNode.Add(log);
					}
					else
					{
						LogLog.Error("Hierarchy: Unexpected object type [" + obj.GetType() + "] in ht.", new LogException());
					}
				}
			}
			if (!flag)
			{
				log.Parent = this.Root;
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00004844 File Offset: 0x00003844
		private void UpdateChildren(ProvisionNode pn, Logger log)
		{
			for (int i = 0; i < pn.Count; i++)
			{
				Logger logger = (Logger)pn[i];
				if (!logger.Parent.Name.StartsWith(log.Name))
				{
					log.Parent = logger.Parent;
					logger.Parent = log;
				}
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000489C File Offset: 0x0000389C
		internal void AddLevel(Hierarchy.LevelEntry levelEntry)
		{
			if (levelEntry == null)
			{
				throw new ArgumentNullException("levelEntry");
			}
			if (levelEntry.Name == null)
			{
				throw new ArgumentNullException("levelEntry.Name");
			}
			if (levelEntry.Value == -1)
			{
				Level level = this.LevelMap[levelEntry.Name];
				if (level == null)
				{
					throw new InvalidOperationException("Cannot redefine level [" + levelEntry.Name + "] because it is not defined in the LevelMap. To define the level supply the level value.");
				}
				levelEntry.Value = level.Value;
			}
			this.LevelMap.Add(levelEntry.Name, levelEntry.Value, levelEntry.DisplayName);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00004932 File Offset: 0x00003932
		internal void AddProperty(Hierarchy.PropertyEntry propertyEntry)
		{
			if (propertyEntry == null)
			{
				throw new ArgumentNullException("propertyEntry");
			}
			if (propertyEntry.Key == null)
			{
				throw new ArgumentNullException("propertyEntry.Key");
			}
			base.Properties[propertyEntry.Key] = propertyEntry.Value;
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000151 RID: 337 RVA: 0x0000496C File Offset: 0x0000396C
		// (remove) Token: 0x06000152 RID: 338 RVA: 0x00004985 File Offset: 0x00003985
		private event LoggerCreationEventHandler m_loggerCreatedEvent;

		// Token: 0x0400005B RID: 91
		private ILoggerFactory m_defaultFactory;

		// Token: 0x0400005C RID: 92
		private Hashtable m_ht;

		// Token: 0x0400005D RID: 93
		private Logger m_root;

		// Token: 0x0400005E RID: 94
		private bool m_emittedNoAppenderWarning;

		// Token: 0x0200002E RID: 46
		internal class LevelEntry
		{
			// Token: 0x17000048 RID: 72
			// (get) Token: 0x06000153 RID: 339 RVA: 0x0000499E File Offset: 0x0000399E
			// (set) Token: 0x06000154 RID: 340 RVA: 0x000049A6 File Offset: 0x000039A6
			public int Value
			{
				get
				{
					return this.m_levelValue;
				}
				set
				{
					this.m_levelValue = value;
				}
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x06000155 RID: 341 RVA: 0x000049AF File Offset: 0x000039AF
			// (set) Token: 0x06000156 RID: 342 RVA: 0x000049B7 File Offset: 0x000039B7
			public string Name
			{
				get
				{
					return this.m_levelName;
				}
				set
				{
					this.m_levelName = value;
				}
			}

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x06000157 RID: 343 RVA: 0x000049C0 File Offset: 0x000039C0
			// (set) Token: 0x06000158 RID: 344 RVA: 0x000049C8 File Offset: 0x000039C8
			public string DisplayName
			{
				get
				{
					return this.m_levelDisplayName;
				}
				set
				{
					this.m_levelDisplayName = value;
				}
			}

			// Token: 0x06000159 RID: 345 RVA: 0x000049D4 File Offset: 0x000039D4
			public override string ToString()
			{
				return string.Concat(new object[]
				{
					"LevelEntry(Value=",
					this.m_levelValue,
					", Name=",
					this.m_levelName,
					", DisplayName=",
					this.m_levelDisplayName,
					")"
				});
			}

			// Token: 0x04000060 RID: 96
			private int m_levelValue = -1;

			// Token: 0x04000061 RID: 97
			private string m_levelName;

			// Token: 0x04000062 RID: 98
			private string m_levelDisplayName;
		}

		// Token: 0x0200002F RID: 47
		internal class PropertyEntry
		{
			// Token: 0x1700004B RID: 75
			// (get) Token: 0x0600015B RID: 347 RVA: 0x00004A3D File Offset: 0x00003A3D
			// (set) Token: 0x0600015C RID: 348 RVA: 0x00004A45 File Offset: 0x00003A45
			public string Key
			{
				get
				{
					return this.m_key;
				}
				set
				{
					this.m_key = value;
				}
			}

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x0600015D RID: 349 RVA: 0x00004A4E File Offset: 0x00003A4E
			// (set) Token: 0x0600015E RID: 350 RVA: 0x00004A56 File Offset: 0x00003A56
			public object Value
			{
				get
				{
					return this.m_value;
				}
				set
				{
					this.m_value = value;
				}
			}

			// Token: 0x0600015F RID: 351 RVA: 0x00004A60 File Offset: 0x00003A60
			public override string ToString()
			{
				return string.Concat(new object[]
				{
					"PropertyEntry(Key=",
					this.m_key,
					", Value=",
					this.m_value,
					")"
				});
			}

			// Token: 0x04000063 RID: 99
			private string m_key;

			// Token: 0x04000064 RID: 100
			private object m_value;
		}
	}
}
