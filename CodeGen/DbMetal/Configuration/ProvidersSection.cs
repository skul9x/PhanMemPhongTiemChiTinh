using System;
using System.Configuration;

namespace DbMetal.Configuration
{
	// Token: 0x0200001D RID: 29
	public class ProvidersSection : ConfigurationSection
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600013C RID: 316 RVA: 0x0000BBA0 File Offset: 0x00009DA0
		[ConfigurationProperty("providers", IsDefaultCollection = true)]
		[ConfigurationCollection(typeof(ProvidersSection.ProviderElement), AddItemName = "provider")]
		public ProvidersSection.ProvidersCollection Providers
		{
			get
			{
				return (ProvidersSection.ProvidersCollection)base["providers"];
			}
		}

		// Token: 0x0200001E RID: 30
		public class ProviderElement : ConfigurationElement
		{
			// Token: 0x17000040 RID: 64
			// (get) Token: 0x0600013E RID: 318 RVA: 0x0000BBCC File Offset: 0x00009DCC
			[ConfigurationProperty("name", IsRequired = true)]
			public string Name
			{
				get
				{
					return (string)base["name"];
				}
			}

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x0600013F RID: 319 RVA: 0x0000BBF0 File Offset: 0x00009DF0
			[ConfigurationProperty("dbLinqSchemaLoader", IsRequired = true)]
			public string DbLinqSchemaLoader
			{
				get
				{
					return (string)base["dbLinqSchemaLoader"];
				}
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x06000140 RID: 320 RVA: 0x0000BC14 File Offset: 0x00009E14
			[ConfigurationProperty("databaseConnection", IsRequired = true)]
			public string DatabaseConnection
			{
				get
				{
					return (string)base["databaseConnection"];
				}
			}
		}

		// Token: 0x0200001F RID: 31
		public class ProvidersCollection : ConfigurationElementCollection
		{
			// Token: 0x06000142 RID: 322 RVA: 0x0000BC40 File Offset: 0x00009E40
			protected override ConfigurationElement CreateNewElement()
			{
				return new ProvidersSection.ProviderElement();
			}

			// Token: 0x06000143 RID: 323 RVA: 0x0000BC58 File Offset: 0x00009E58
			protected override object GetElementKey(ConfigurationElement element)
			{
				ProvidersSection.ProviderElement providerElement = (ProvidersSection.ProviderElement)element;
				return providerElement.Name.ToLower();
			}

			// Token: 0x06000144 RID: 324 RVA: 0x0000BC7C File Offset: 0x00009E7C
			public ProvidersSection.ProviderElement GetProvider(string name)
			{
				return (ProvidersSection.ProviderElement)base.BaseGet(name.ToLower());
			}
		}
	}
}
