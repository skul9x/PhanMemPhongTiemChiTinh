using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x0200007D RID: 125
	public sealed class CompositeProperties
	{
		// Token: 0x06000362 RID: 866 RVA: 0x0000AFA8 File Offset: 0x00009FA8
		internal CompositeProperties()
		{
		}

		// Token: 0x170000C1 RID: 193
		public object this[string key]
		{
			get
			{
				if (this.m_flattened != null)
				{
					return this.m_flattened[key];
				}
				foreach (object obj in this.m_nestedProperties)
				{
					ReadOnlyPropertiesDictionary readOnlyPropertiesDictionary = (ReadOnlyPropertiesDictionary)obj;
					if (readOnlyPropertiesDictionary.Contains(key))
					{
						return readOnlyPropertiesDictionary[key];
					}
				}
				return null;
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000B03C File Offset: 0x0000A03C
		public void Add(ReadOnlyPropertiesDictionary properties)
		{
			this.m_flattened = null;
			this.m_nestedProperties.Add(properties);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000B054 File Offset: 0x0000A054
		public PropertiesDictionary Flatten()
		{
			if (this.m_flattened == null)
			{
				this.m_flattened = new PropertiesDictionary();
				int num = this.m_nestedProperties.Count;
				while (--num >= 0)
				{
					ReadOnlyPropertiesDictionary readOnlyPropertiesDictionary = (ReadOnlyPropertiesDictionary)this.m_nestedProperties[num];
					foreach (object obj in ((IEnumerable)readOnlyPropertiesDictionary))
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						this.m_flattened[(string)dictionaryEntry.Key] = dictionaryEntry.Value;
					}
				}
			}
			return this.m_flattened;
		}

		// Token: 0x04000120 RID: 288
		private PropertiesDictionary m_flattened;

		// Token: 0x04000121 RID: 289
		private ArrayList m_nestedProperties = new ArrayList();
	}
}
