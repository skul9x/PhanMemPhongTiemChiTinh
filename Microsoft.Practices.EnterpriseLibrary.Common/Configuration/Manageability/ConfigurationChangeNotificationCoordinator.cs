using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200003D RID: 61
	public class ConfigurationChangeNotificationCoordinator
	{
		// Token: 0x06000187 RID: 391 RVA: 0x00005994 File Offset: 0x00004994
		public void AddSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			lock (this.eventHandlersLock)
			{
				this.eventHandlers.AddHandler(ConfigurationChangeNotificationCoordinator.CanonicalizeSectionName(sectionName), handler);
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x000059DC File Offset: 0x000049DC
		private static string CanonicalizeSectionName(string sectionName)
		{
			return string.Intern(sectionName);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000059E4 File Offset: 0x000049E4
		public void NotifyUpdatedSections(IEnumerable<string> sectionsToNotify)
		{
			foreach (string sectionName in sectionsToNotify)
			{
				string text = ConfigurationChangeNotificationCoordinator.CanonicalizeSectionName(sectionName);
				Delegate[] array = null;
				lock (this.eventHandlersLock)
				{
					ConfigurationChangedEventHandler configurationChangedEventHandler = (ConfigurationChangedEventHandler)this.eventHandlers[text];
					if (configurationChangedEventHandler == null)
					{
						continue;
					}
					array = configurationChangedEventHandler.GetInvocationList();
				}
				ConfigurationChangedEventArgs e = new ConfigurationChangedEventArgs(text);
				foreach (ConfigurationChangedEventHandler configurationChangedEventHandler2 in array)
				{
					try
					{
						if (configurationChangedEventHandler2 != null)
						{
							configurationChangedEventHandler2(this, e);
						}
					}
					catch (Exception exception)
					{
						ManageabilityExtensionsLogger.LogException(exception, string.Format(Resources.Culture, Resources.ExceptionErrorOnCallbackForSectionUpdate, new object[]
						{
							text,
							configurationChangedEventHandler2.ToString()
						}));
					}
				}
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00005AF8 File Offset: 0x00004AF8
		public void RemoveSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			lock (this.eventHandlersLock)
			{
				this.eventHandlers.RemoveHandler(ConfigurationChangeNotificationCoordinator.CanonicalizeSectionName(sectionName), handler);
			}
		}

		// Token: 0x0400007F RID: 127
		private readonly EventHandlerList eventHandlers = new EventHandlerList();

		// Token: 0x04000080 RID: 128
		private readonly object eventHandlersLock = new object();
	}
}
