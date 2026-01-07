using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000024 RID: 36
	public class CustomProviderDataHelper<T> where T : NameTypeConfigurationElement, IHelperAssistedCustomConfigurationData<T>
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00003674 File Offset: 0x00002674
		public CustomProviderDataHelper(T helpedCustomProviderData)
		{
			this.propertiesCollection = new ConfigurationPropertyCollection();
			foreach (object obj in helpedCustomProviderData.Properties)
			{
				ConfigurationProperty property = (ConfigurationProperty)obj;
				this.propertiesCollection.Add(property);
			}
			this.helpedCustomProviderData = helpedCustomProviderData;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00003704 File Offset: 0x00002704
		public bool HandleIsModified()
		{
			return this.UpdatePropertyCollection() || this.helpedCustomProviderData.BaseIsModified();
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000371B File Offset: 0x0000271B
		public bool HandleOnDeserializeUnrecognizedAttribute(string name, string value)
		{
			this.Attributes.Add(name, value);
			return true;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000372C File Offset: 0x0000272C
		public void HandleReset(ConfigurationElement parentElement)
		{
			T t = parentElement as T;
			if (t != null)
			{
				t.Helper.UpdatePropertyCollection();
			}
			this.helpedCustomProviderData.BaseReset(parentElement);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000376C File Offset: 0x0000276C
		public void HandleSetAttributeValue(string key, string value)
		{
			this.Attributes.Add(key, value);
			this.UpdatePropertyCollection();
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00003784 File Offset: 0x00002784
		public void HandleUnmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			T t = parentElement as T;
			if (t != null)
			{
				t.Helper.UpdatePropertyCollection();
			}
			T t2 = sourceElement as T;
			if (t2 != null)
			{
				t2.Helper.UpdatePropertyCollection();
			}
			this.helpedCustomProviderData.BaseUnmerge(sourceElement, parentElement, saveMode);
			this.UpdatePropertyCollection();
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000037F4 File Offset: 0x000027F4
		public NameValueCollection Attributes
		{
			get
			{
				this.CreateAttributes();
				return this.attributes;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00003802 File Offset: 0x00002802
		public ConfigurationPropertyCollection Properties
		{
			get
			{
				this.UpdatePropertyCollection();
				return this.propertiesCollection;
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00003811 File Offset: 0x00002811
		protected internal virtual bool IsKnownPropertyName(string propertyName)
		{
			return ((NameTypeConfigurationElement)this.helpedCustomProviderData).Properties.Contains(propertyName);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000382C File Offset: 0x0000282C
		private void AddAttributesFromConfigurationProperties()
		{
			foreach (object obj in this.propertiesCollection)
			{
				ConfigurationProperty configurationProperty = (ConfigurationProperty)obj;
				if (!this.IsKnownPropertyName(configurationProperty.Name))
				{
					this.attributes.Add(configurationProperty.Name, (string)this.helpedCustomProviderData.BaseGetPropertyValue(configurationProperty));
				}
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000038B0 File Offset: 0x000028B0
		private ConfigurationProperty CreateProperty(string propertyName)
		{
			ConfigurationProperty configurationProperty = new ConfigurationProperty(propertyName, typeof(string), null);
			this.propertiesCollection.Add(configurationProperty);
			return configurationProperty;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000038DC File Offset: 0x000028DC
		private void CreateAttributes()
		{
			if (this.attributes == null)
			{
				lock (this.lockObject)
				{
					if (this.attributes == null)
					{
						this.attributes = new NameValueCollection(StringComparer.InvariantCulture);
						this.AddAttributesFromConfigurationProperties();
					}
				}
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00003938 File Offset: 0x00002938
		private bool CopyPropertiesToAttributes()
		{
			bool result = false;
			foreach (object obj in this.attributes)
			{
				string text = (string)obj;
				string text2 = this.attributes[text];
				string propertyValue = this.GetPropertyValue(text);
				if (propertyValue == null || text2 != propertyValue)
				{
					this.SetPropertyValue(text, text2);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000039C0 File Offset: 0x000029C0
		private void CreateRemoveList(List<string> removeList)
		{
			foreach (object obj in this.propertiesCollection)
			{
				ConfigurationProperty configurationProperty = (ConfigurationProperty)obj;
				if (!this.IsKnownPropertyName(configurationProperty.Name) && this.attributes.Get(configurationProperty.Name) == null)
				{
					removeList.Add(configurationProperty.Name);
				}
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00003A40 File Offset: 0x00002A40
		private ConfigurationProperty GetProperty(string propertyName)
		{
			if (!this.propertiesCollection.Contains(propertyName))
			{
				return null;
			}
			return this.propertiesCollection[propertyName];
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00003A60 File Offset: 0x00002A60
		private string GetPropertyValue(string propertyName)
		{
			ConfigurationProperty property = this.GetProperty(propertyName);
			if (property != null)
			{
				return (string)this.helpedCustomProviderData.BaseGetPropertyValue(property);
			}
			return string.Empty;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00003A90 File Offset: 0x00002A90
		private bool RemoveDeletedConfigurationProperties()
		{
			List<string> list = new List<string>();
			this.CreateRemoveList(list);
			foreach (string name in list)
			{
				this.propertiesCollection.Remove(name);
			}
			return list.Count > 0;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00003AFC File Offset: 0x00002AFC
		private void SetPropertyValue(string propertyName, string value)
		{
			ConfigurationProperty configurationProperty = this.GetProperty(propertyName);
			if (configurationProperty == null)
			{
				configurationProperty = this.CreateProperty(propertyName);
			}
			this.helpedCustomProviderData.BaseSetPropertyValue(configurationProperty, value);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003B2C File Offset: 0x00002B2C
		private bool UpdatePropertyCollection()
		{
			if (this.attributes == null)
			{
				return false;
			}
			bool flag = this.RemoveDeletedConfigurationProperties();
			return flag | this.CopyPropertiesToAttributes();
		}

		// Token: 0x0400002E RID: 46
		private IHelperAssistedCustomConfigurationData<T> helpedCustomProviderData;

		// Token: 0x0400002F RID: 47
		private NameValueCollection attributes;

		// Token: 0x04000030 RID: 48
		private object lockObject = new object();

		// Token: 0x04000031 RID: 49
		protected internal ConfigurationPropertyCollection propertiesCollection;
	}
}
