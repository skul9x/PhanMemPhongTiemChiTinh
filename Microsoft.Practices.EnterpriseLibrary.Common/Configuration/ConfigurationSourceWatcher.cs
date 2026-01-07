using System;
using System.Collections.Generic;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Storage;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000013 RID: 19
	public abstract class ConfigurationSourceWatcher : IDisposable
	{
		// Token: 0x06000091 RID: 145 RVA: 0x000032B4 File Offset: 0x000022B4
		public ConfigurationSourceWatcher(string configSource, bool refresh, ConfigurationChangedEventHandler changed)
		{
			this.configurationSource = configSource;
			this.watchedSections = new List<string>();
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000032CE File Offset: 0x000022CE
		// (set) Token: 0x06000093 RID: 147 RVA: 0x000032D6 File Offset: 0x000022D6
		public string ConfigSource
		{
			get
			{
				return this.configurationSource;
			}
			set
			{
				this.configurationSource = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000032DF File Offset: 0x000022DF
		// (set) Token: 0x06000095 RID: 149 RVA: 0x000032E7 File Offset: 0x000022E7
		public IList<string> WatchedSections
		{
			get
			{
				return this.watchedSections;
			}
			set
			{
				this.watchedSections = value;
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000032F0 File Offset: 0x000022F0
		public void StartWatching()
		{
			if (this.configWatcher != null)
			{
				this.configWatcher.StartWatching();
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00003305 File Offset: 0x00002305
		public void StopWatching()
		{
			if (this.configWatcher != null)
			{
				this.configWatcher.StopWatching();
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000098 RID: 152 RVA: 0x0000331A File Offset: 0x0000231A
		public ConfigurationChangeWatcher Watcher
		{
			get
			{
				return this.configWatcher;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00003322 File Offset: 0x00002322
		void IDisposable.Dispose()
		{
			if (this.configWatcher != null)
			{
				this.configWatcher.Dispose();
			}
		}

		// Token: 0x0400001D RID: 29
		private string configurationSource;

		// Token: 0x0400001E RID: 30
		private IList<string> watchedSections;

		// Token: 0x0400001F RID: 31
		protected ConfigurationChangeWatcher configWatcher;
	}
}
