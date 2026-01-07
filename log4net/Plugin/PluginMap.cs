using System;
using System.Collections;
using log4net.Repository;

namespace log4net.Plugin
{
	// Token: 0x02000057 RID: 87
	public sealed class PluginMap
	{
		// Token: 0x0600022B RID: 555 RVA: 0x000066D2 File Offset: 0x000056D2
		public PluginMap(ILoggerRepository repository)
		{
			this.m_repository = repository;
		}

		// Token: 0x17000074 RID: 116
		public IPlugin this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				IPlugin result;
				lock (this)
				{
					result = (IPlugin)this.m_mapName2Plugin[name];
				}
				return result;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600022D RID: 557 RVA: 0x0000673C File Offset: 0x0000573C
		public PluginCollection AllPlugins
		{
			get
			{
				PluginCollection result;
				lock (this)
				{
					result = new PluginCollection(this.m_mapName2Plugin.Values);
				}
				return result;
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000677C File Offset: 0x0000577C
		public void Add(IPlugin plugin)
		{
			if (plugin == null)
			{
				throw new ArgumentNullException("plugin");
			}
			IPlugin plugin2 = null;
			lock (this)
			{
				plugin2 = (this.m_mapName2Plugin[plugin.Name] as IPlugin);
				this.m_mapName2Plugin[plugin.Name] = plugin;
			}
			if (plugin2 != null)
			{
				plugin2.Shutdown();
			}
			plugin.Attach(this.m_repository);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x000067F8 File Offset: 0x000057F8
		public void Remove(IPlugin plugin)
		{
			if (plugin == null)
			{
				throw new ArgumentNullException("plugin");
			}
			lock (this)
			{
				this.m_mapName2Plugin.Remove(plugin.Name);
			}
		}

		// Token: 0x04000094 RID: 148
		private readonly Hashtable m_mapName2Plugin = new Hashtable();

		// Token: 0x04000095 RID: 149
		private readonly ILoggerRepository m_repository;
	}
}
