using System;
using System.Collections.Generic;
using System.Configuration.Install;
using System.Diagnostics;
using System.Reflection;
using System.Resources;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000C2 RID: 194
	public class PerformanceCounterInstallerBuilder : AbstractInstallerBuilder
	{
		// Token: 0x0600043F RID: 1087 RVA: 0x0000BE8F File Offset: 0x0000AE8F
		public PerformanceCounterInstallerBuilder(Type[] availableTypes) : base(availableTypes, typeof(PerformanceCountersDefinitionAttribute))
		{
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000BEA4 File Offset: 0x0000AEA4
		private void CollectPerformanceCounters(Type instrumentedType, PerformanceCounterInstaller installer)
		{
			foreach (FieldInfo fieldInfo in instrumentedType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(PerformanceCounterAttribute), false);
				if (customAttributes.Length == 1)
				{
					PerformanceCounterAttribute performanceCounterAttribute = (PerformanceCounterAttribute)customAttributes[0];
					CounterCreationData existingCounter = PerformanceCounterInstallerBuilder.GetExistingCounter(installer, performanceCounterAttribute.CounterName);
					if (existingCounter == null)
					{
						installer.Counters.Add(new CounterCreationData(performanceCounterAttribute.CounterName, PerformanceCounterInstallerBuilder.GetCounterHelp(performanceCounterAttribute.CounterHelp, instrumentedType.Assembly), performanceCounterAttribute.CounterType));
						if (performanceCounterAttribute.HasBaseCounter())
						{
							installer.Counters.Add(new CounterCreationData(performanceCounterAttribute.BaseCounterName, PerformanceCounterInstallerBuilder.GetCounterHelp(performanceCounterAttribute.BaseCounterHelp, instrumentedType.Assembly), performanceCounterAttribute.BaseCounterType));
						}
					}
					else if (existingCounter.CounterType != performanceCounterAttribute.CounterType || !existingCounter.CounterHelp.Equals(PerformanceCounterInstallerBuilder.GetCounterHelp(performanceCounterAttribute.CounterHelp, instrumentedType.Assembly)))
					{
						throw new InvalidOperationException(string.Format(Resources.Culture, Resources.ExceptionPerformanceCounterRedefined, new object[]
						{
							existingCounter.CounterName,
							installer.CategoryName,
							instrumentedType.FullName
						}));
					}
				}
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0000BFE0 File Offset: 0x0000AFE0
		protected override ICollection<Installer> CreateInstallers(ICollection<Type> instrumentedTypes)
		{
			List<Installer> list = new List<Installer>();
			foreach (Type instrumentedType in instrumentedTypes)
			{
				PerformanceCounterInstaller orCreateInstaller = this.GetOrCreateInstaller(instrumentedType, list);
				this.CollectPerformanceCounters(instrumentedType, orCreateInstaller);
			}
			return list;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000C03C File Offset: 0x0000B03C
		public static string GetCategoryHelp(PerformanceCountersDefinitionAttribute attribute, Assembly originalAssembly)
		{
			return PerformanceCounterInstallerBuilder.GetResourceString(attribute.CategoryHelp, originalAssembly);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0000C04A File Offset: 0x0000B04A
		public static string GetCounterHelp(string resourceName, Assembly originalAssembly)
		{
			return PerformanceCounterInstallerBuilder.GetResourceString(resourceName, originalAssembly);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000C054 File Offset: 0x0000B054
		private static CounterCreationData GetExistingCounter(PerformanceCounterInstaller installer, string counterName)
		{
			foreach (object obj in installer.Counters)
			{
				CounterCreationData counterCreationData = (CounterCreationData)obj;
				if (counterCreationData.CounterName.Equals(counterName, StringComparison.CurrentCulture))
				{
					return counterCreationData;
				}
			}
			return null;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0000C0BC File Offset: 0x0000B0BC
		private static PerformanceCounterInstaller GetExistingInstaller(string categoryName, IEnumerable<Installer> installers)
		{
			foreach (Installer installer in installers)
			{
				PerformanceCounterInstaller performanceCounterInstaller = (PerformanceCounterInstaller)installer;
				if (performanceCounterInstaller.CategoryName.Equals(categoryName, StringComparison.CurrentCulture))
				{
					return performanceCounterInstaller;
				}
			}
			return null;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0000C118 File Offset: 0x0000B118
		private PerformanceCounterInstaller GetOrCreateInstaller(Type instrumentedType, ICollection<Installer> installers)
		{
			PerformanceCountersDefinitionAttribute performanceCountersDefinitionAttribute = (PerformanceCountersDefinitionAttribute)instrumentedType.GetCustomAttributes(typeof(PerformanceCountersDefinitionAttribute), false)[0];
			PerformanceCounterInstaller performanceCounterInstaller = PerformanceCounterInstallerBuilder.GetExistingInstaller(performanceCountersDefinitionAttribute.CategoryName, installers);
			if (performanceCounterInstaller == null)
			{
				performanceCounterInstaller = new PerformanceCounterInstaller();
				this.PopulateCounterCategoryData(performanceCountersDefinitionAttribute, instrumentedType.Assembly, performanceCounterInstaller);
				installers.Add(performanceCounterInstaller);
			}
			return performanceCounterInstaller;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0000C16C File Offset: 0x0000B16C
		private static string GetResourceString(string name, Assembly originalAssembly)
		{
			string text = null;
			string[] manifestResourceNames = originalAssembly.GetManifestResourceNames();
			for (int i = 0; i < manifestResourceNames.Length; i++)
			{
				try
				{
					int startIndex = manifestResourceNames[i].LastIndexOf(".resources");
					string baseName = manifestResourceNames[i].Remove(startIndex);
					ResourceManager resourceManager = new ResourceManager(baseName, originalAssembly);
					text = resourceManager.GetString(name);
				}
				catch (Exception)
				{
				}
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			return "";
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0000C1E0 File Offset: 0x0000B1E0
		private void PopulateCounterCategoryData(PerformanceCountersDefinitionAttribute attribute, Assembly originalAssembly, PerformanceCounterInstaller installer)
		{
			installer.CategoryName = attribute.CategoryName;
			installer.CategoryHelp = PerformanceCounterInstallerBuilder.GetCategoryHelp(attribute, originalAssembly);
			installer.CategoryType = attribute.CategoryType;
		}
	}
}
