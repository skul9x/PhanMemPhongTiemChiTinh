using System;

namespace log4net.Util
{
	// Token: 0x020000EC RID: 236
	public sealed class GlobalContextProperties : ContextPropertiesBase
	{
		// Token: 0x060006D1 RID: 1745 RVA: 0x00014B36 File Offset: 0x00013B36
		internal GlobalContextProperties()
		{
		}

		// Token: 0x17000174 RID: 372
		public override object this[string key]
		{
			get
			{
				return this.m_readOnlyProperties[key];
			}
			set
			{
				lock (this.m_syncRoot)
				{
					PropertiesDictionary propertiesDictionary = new PropertiesDictionary(this.m_readOnlyProperties);
					propertiesDictionary[key] = value;
					this.m_readOnlyProperties = new ReadOnlyPropertiesDictionary(propertiesDictionary);
				}
			}
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00014BC0 File Offset: 0x00013BC0
		public void Remove(string key)
		{
			lock (this.m_syncRoot)
			{
				if (this.m_readOnlyProperties.Contains(key))
				{
					PropertiesDictionary propertiesDictionary = new PropertiesDictionary(this.m_readOnlyProperties);
					propertiesDictionary.Remove(key);
					this.m_readOnlyProperties = new ReadOnlyPropertiesDictionary(propertiesDictionary);
				}
			}
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00014C28 File Offset: 0x00013C28
		public void Clear()
		{
			lock (this.m_syncRoot)
			{
				this.m_readOnlyProperties = new ReadOnlyPropertiesDictionary();
			}
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00014C68 File Offset: 0x00013C68
		internal ReadOnlyPropertiesDictionary GetReadOnlyProperties()
		{
			return this.m_readOnlyProperties;
		}

		// Token: 0x04000272 RID: 626
		private volatile ReadOnlyPropertiesDictionary m_readOnlyProperties = new ReadOnlyPropertiesDictionary();

		// Token: 0x04000273 RID: 627
		private readonly object m_syncRoot = new object();
	}
}
