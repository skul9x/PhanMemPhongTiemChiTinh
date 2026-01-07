using System;
using System.Collections.Generic;
using System.Configuration.Install;
using System.Diagnostics;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000BE RID: 190
	public class EventLogInstallerBuilder : AbstractInstallerBuilder
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x0000BC43 File Offset: 0x0000AC43
		public EventLogInstallerBuilder(Type[] potentialTypes) : base(potentialTypes, typeof(EventLogDefinitionAttribute))
		{
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000BC58 File Offset: 0x0000AC58
		protected override ICollection<Installer> CreateInstallers(ICollection<Type> instrumentedTypes)
		{
			IList<Installer> list = new List<Installer>();
			foreach (Type type in instrumentedTypes)
			{
				EventLogDefinitionAttribute eventLogDefinitionAttribute = (EventLogDefinitionAttribute)type.GetCustomAttributes(typeof(EventLogDefinitionAttribute), false)[0];
				EventLogInstaller eventLogInstaller = new EventLogInstaller();
				eventLogInstaller.Log = eventLogDefinitionAttribute.LogName;
				eventLogInstaller.Source = eventLogDefinitionAttribute.SourceName;
				eventLogInstaller.CategoryCount = eventLogDefinitionAttribute.CategoryCount;
				if (eventLogDefinitionAttribute.CategoryResourceFile != null)
				{
					eventLogInstaller.CategoryResourceFile = eventLogDefinitionAttribute.CategoryResourceFile;
				}
				if (eventLogDefinitionAttribute.MessageResourceFile != null)
				{
					eventLogInstaller.MessageResourceFile = eventLogDefinitionAttribute.MessageResourceFile;
				}
				if (eventLogDefinitionAttribute.ParameterResourceFile != null)
				{
					eventLogInstaller.ParameterResourceFile = eventLogDefinitionAttribute.ParameterResourceFile;
				}
				list.Add(eventLogInstaller);
			}
			return list;
		}
	}
}
