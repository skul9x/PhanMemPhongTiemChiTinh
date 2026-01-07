using System;
using System.IO;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Storage;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000014 RID: 20
	public class ConfigurationFileSourceWatcher : ConfigurationSourceWatcher
	{
		// Token: 0x0600009A RID: 154 RVA: 0x00003337 File Offset: 0x00002337
		public ConfigurationFileSourceWatcher(string configurationFilepath, string configSource, bool refresh, ConfigurationChangedEventHandler changed) : base(configSource, refresh, changed)
		{
			this.configurationFilepath = configurationFilepath;
			if (refresh)
			{
				this.SetUpWatcher(changed);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00003355 File Offset: 0x00002355
		private void SetUpWatcher(ConfigurationChangedEventHandler changed)
		{
			this.configWatcher = new ConfigurationChangeFileWatcher(ConfigurationFileSourceWatcher.GetFullFileName(this.configurationFilepath, base.ConfigSource), base.ConfigSource);
			this.configWatcher.ConfigurationChanged += changed;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003385 File Offset: 0x00002385
		public static string GetFullFileName(string configurationFilepath, string configSource)
		{
			if (string.Empty == configSource)
			{
				return configurationFilepath;
			}
			if (!Path.IsPathRooted(configSource))
			{
				return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, configSource);
			}
			return configSource;
		}

		// Token: 0x04000020 RID: 32
		private string configurationFilepath;
	}
}
