using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200005E RID: 94
	public class ManageabilityHelper : IManageabilityHelper
	{
		// Token: 0x0600022C RID: 556 RVA: 0x00006EA4 File Offset: 0x00005EA4
		public ManageabilityHelper(IDictionary<string, ConfigurationSectionManageabilityProvider> manageabilityProviders, bool readGroupPolicies, bool generateWmiObjects, string applicationName) : this(manageabilityProviders, readGroupPolicies, new RegistryAccessor(), generateWmiObjects, new InstrumentationWmiPublisher(), applicationName)
		{
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00006EBB File Offset: 0x00005EBB
		public ManageabilityHelper(IDictionary<string, ConfigurationSectionManageabilityProvider> manageabilityProviders, bool readGroupPolicies, IRegistryAccessor registryAccessor, bool generateWmiObjects, IWmiPublisher wmiPublisher, string applicationName)
		{
			this.manageabilityProviders = manageabilityProviders;
			this.readGroupPolicies = readGroupPolicies;
			this.registryAccessor = registryAccessor;
			this.generateWmiObjects = generateWmiObjects;
			this.wmiPublisher = wmiPublisher;
			this.applicationName = applicationName;
			this.publishedSettingsMapping = new Dictionary<string, IEnumerable<ConfigurationSetting>>();
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00006EFB File Offset: 0x00005EFB
		public IDictionary<string, ConfigurationSectionManageabilityProvider> ManageabilityProviders
		{
			get
			{
				return this.manageabilityProviders;
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00006F03 File Offset: 0x00005F03
		public static string BuildSectionKeyName(string applicationName, string sectionName)
		{
			return Path.Combine(Path.Combine("Software\\Policies\\", applicationName), sectionName);
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000230 RID: 560 RVA: 0x00006F16 File Offset: 0x00005F16
		// (remove) Token: 0x06000231 RID: 561 RVA: 0x00006F2F File Offset: 0x00005F2F
		public event EventHandler<ConfigurationSettingChangedEventArgs> ConfigurationSettingChanged;

		// Token: 0x06000232 RID: 562 RVA: 0x00006F48 File Offset: 0x00005F48
		private void DoUpdateConfigurationSectionManageability(IConfigurationAccessor configurationAccessor, string sectionName)
		{
			if (this.publishedSettingsMapping.ContainsKey(sectionName))
			{
				this.RevokeAll(this.publishedSettingsMapping[sectionName]);
			}
			ConfigurationSectionManageabilityProvider configurationSectionManageabilityProvider = this.manageabilityProviders[sectionName];
			ConfigurationSection section = configurationAccessor.GetSection(sectionName);
			if (section != null)
			{
				ICollection<ConfigurationSetting> collection = new List<ConfigurationSetting>();
				IRegistryKey machineKey = null;
				IRegistryKey userKey = null;
				try
				{
					this.LoadPolicyRegistryKeys(sectionName, out machineKey, out userKey);
					if (configurationSectionManageabilityProvider.OverrideWithGroupPoliciesAndGenerateWmiObjects(section, this.readGroupPolicies, machineKey, userKey, this.generateWmiObjects, collection))
					{
						this.publishedSettingsMapping[sectionName] = collection;
						this.PublishAll(collection, sectionName);
					}
					else
					{
						configurationAccessor.RemoveSection(sectionName);
					}
				}
				catch (Exception exception)
				{
					ManageabilityExtensionsLogger.LogException(exception, Resources.ExceptionUnexpectedErrorProcessingSection);
				}
				finally
				{
					ManageabilityHelper.ReleasePolicyRegistryKeys(machineKey, userKey);
				}
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00007014 File Offset: 0x00006014
		private void LoadPolicyRegistryKeys(string sectionName, out IRegistryKey machineKey, out IRegistryKey userKey)
		{
			if (this.readGroupPolicies)
			{
				string name = ManageabilityHelper.BuildSectionKeyName(this.applicationName, sectionName);
				machineKey = this.registryAccessor.LocalMachine.OpenSubKey(name);
				userKey = this.registryAccessor.CurrentUser.OpenSubKey(name);
				return;
			}
			machineKey = null;
			userKey = null;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00007064 File Offset: 0x00006064
		private void OnConfigurationSettingChanged(object source, EventArgs args)
		{
			ConfigurationSetting configurationSetting = source as ConfigurationSetting;
			if (this.ConfigurationSettingChanged != null && configurationSetting != null)
			{
				this.ConfigurationSettingChanged(this, new ConfigurationSettingChangedEventArgs(configurationSetting.SectionName));
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000709C File Offset: 0x0000609C
		private void PublishAll(IEnumerable<ConfigurationSetting> instances, string sectionName)
		{
			foreach (ConfigurationSetting configurationSetting in instances)
			{
				configurationSetting.ApplicationName = this.applicationName;
				configurationSetting.SectionName = sectionName;
				configurationSetting.Changed += this.OnConfigurationSettingChanged;
				this.wmiPublisher.Publish(configurationSetting);
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00007110 File Offset: 0x00006110
		private static void ReleasePolicyRegistryKeys(IRegistryKey machineKey, IRegistryKey userKey)
		{
			if (machineKey != null)
			{
				try
				{
					machineKey.Close();
				}
				catch (Exception)
				{
				}
			}
			if (userKey != null)
			{
				try
				{
					userKey.Close();
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00007158 File Offset: 0x00006158
		public void RevokeAll(IEnumerable<ConfigurationSetting> instances)
		{
			foreach (ConfigurationSetting configurationSetting in instances)
			{
				configurationSetting.Changed -= this.OnConfigurationSettingChanged;
				this.wmiPublisher.Revoke(configurationSetting);
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000071B8 File Offset: 0x000061B8
		public void UpdateConfigurationManageability(IConfigurationAccessor configurationAccessor)
		{
			using (new ManageabilityHelper.GroupPolicyLock())
			{
				foreach (string sectionName in this.manageabilityProviders.Keys)
				{
					this.DoUpdateConfigurationSectionManageability(configurationAccessor, sectionName);
				}
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000722C File Offset: 0x0000622C
		public void UpdateConfigurationSectionManageability(IConfigurationAccessor configurationAccessor, string sectionName)
		{
			using (new ManageabilityHelper.GroupPolicyLock())
			{
				this.DoUpdateConfigurationSectionManageability(configurationAccessor, sectionName);
			}
		}

		// Token: 0x040000AE RID: 174
		private readonly string applicationName;

		// Token: 0x040000AF RID: 175
		private bool generateWmiObjects;

		// Token: 0x040000B0 RID: 176
		private readonly IDictionary<string, ConfigurationSectionManageabilityProvider> manageabilityProviders;

		// Token: 0x040000B1 RID: 177
		private readonly IDictionary<string, IEnumerable<ConfigurationSetting>> publishedSettingsMapping;

		// Token: 0x040000B2 RID: 178
		private readonly bool readGroupPolicies;

		// Token: 0x040000B3 RID: 179
		private readonly IRegistryAccessor registryAccessor;

		// Token: 0x040000B4 RID: 180
		private readonly IWmiPublisher wmiPublisher;

		// Token: 0x0200005F RID: 95
		private class GroupPolicyLock : IDisposable
		{
			// Token: 0x0600023A RID: 570 RVA: 0x00007264 File Offset: 0x00006264
			public GroupPolicyLock()
			{
				this.userCriticalSectionHandle = NativeMethods.EnterCriticalPolicySection(false);
				if (IntPtr.Zero == this.userCriticalSectionHandle)
				{
					Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
				}
				this.machineCriticalSectionHandle = NativeMethods.EnterCriticalPolicySection(true);
				if (IntPtr.Zero == this.machineCriticalSectionHandle)
				{
					int hrforLastWin32Error = Marshal.GetHRForLastWin32Error();
					NativeMethods.LeaveCriticalPolicySection(this.userCriticalSectionHandle);
					Marshal.ThrowExceptionForHR(hrforLastWin32Error);
				}
			}

			// Token: 0x0600023B RID: 571 RVA: 0x000072D5 File Offset: 0x000062D5
			void IDisposable.Dispose()
			{
				NativeMethods.LeaveCriticalPolicySection(this.machineCriticalSectionHandle);
				NativeMethods.LeaveCriticalPolicySection(this.userCriticalSectionHandle);
			}

			// Token: 0x040000B6 RID: 182
			private IntPtr machineCriticalSectionHandle;

			// Token: 0x040000B7 RID: 183
			private IntPtr userCriticalSectionHandle;
		}
	}
}
