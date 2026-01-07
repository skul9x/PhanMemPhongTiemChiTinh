using System;
using System.Collections.Generic;
using System.Configuration;
using System.Xml;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000076 RID: 118
	public abstract class PolymorphicConfigurationElementCollection<T> : NamedElementCollection<T> where T : NamedConfigurationElement, new()
	{
		// Token: 0x0600030F RID: 783 RVA: 0x00008D35 File Offset: 0x00007D35
		protected override void Reset(ConfigurationElement parentElement)
		{
			this.CreateTypesMap((PolymorphicConfigurationElementCollection<T>)parentElement);
			base.Reset(parentElement);
			this.ReleaseTypesMap();
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00008D50 File Offset: 0x00007D50
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			if (base.AddElementName.Equals(elementName))
			{
				Type type = this.RetrieveConfigurationElementType(reader);
				this.currentElement = (T)((object)Activator.CreateInstance(type));
				this.currentElement.DeserializeElement(reader);
				base.Add(this.currentElement);
				return true;
			}
			return base.OnDeserializeUnrecognizedElement(elementName, reader);
		}

		// Token: 0x06000311 RID: 785
		protected abstract Type RetrieveConfigurationElementType(XmlReader reader);

		// Token: 0x06000312 RID: 786 RVA: 0x00008DAC File Offset: 0x00007DAC
		protected override ConfigurationElement CreateNewElement()
		{
			if (this.currentElement != null)
			{
				return this.currentElement;
			}
			return Activator.CreateInstance<T>();
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00008DD4 File Offset: 0x00007DD4
		protected override ConfigurationElement CreateNewElement(string elementName)
		{
			if (this.configurationElementTypeMapping != null)
			{
				Type type = this.configurationElementTypeMapping[elementName];
				if (type != null)
				{
					return Activator.CreateInstance(type) as ConfigurationElement;
				}
			}
			return base.CreateNewElement(elementName);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00008E0C File Offset: 0x00007E0C
		protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			this.CreateTypesMap((PolymorphicConfigurationElementCollection<T>)sourceElement);
			base.Unmerge(sourceElement, parentElement, saveMode);
			this.ReleaseTypesMap();
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00008E2C File Offset: 0x00007E2C
		private void CreateTypesMap(PolymorphicConfigurationElementCollection<T> sourceCollection)
		{
			this.configurationElementTypeMapping = new Dictionary<string, Type>(sourceCollection.Count);
			foreach (T t in sourceCollection)
			{
				this.configurationElementTypeMapping.Add(t.Name, t.GetType());
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00008EA4 File Offset: 0x00007EA4
		private void ReleaseTypesMap()
		{
			this.configurationElementTypeMapping = null;
		}

		// Token: 0x040000DB RID: 219
		private Dictionary<string, Type> configurationElementTypeMapping;

		// Token: 0x040000DC RID: 220
		private T currentElement;
	}
}
