using System;
using System.Threading;

namespace log4net.Util
{
	// Token: 0x02000083 RID: 131
	public sealed class ThreadContextProperties : ContextPropertiesBase
	{
		// Token: 0x06000374 RID: 884 RVA: 0x0000B1CB File Offset: 0x0000A1CB
		internal ThreadContextProperties()
		{
		}

		// Token: 0x170000C6 RID: 198
		public override object this[string key]
		{
			get
			{
				PropertiesDictionary properties = this.GetProperties(false);
				if (properties != null)
				{
					return properties[key];
				}
				return null;
			}
			set
			{
				this.GetProperties(true)[key] = value;
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000B208 File Offset: 0x0000A208
		public void Remove(string key)
		{
			PropertiesDictionary properties = this.GetProperties(false);
			if (properties != null)
			{
				properties.Remove(key);
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000B228 File Offset: 0x0000A228
		public void Clear()
		{
			PropertiesDictionary properties = this.GetProperties(false);
			if (properties != null)
			{
				properties.Clear();
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000B248 File Offset: 0x0000A248
		internal PropertiesDictionary GetProperties(bool create)
		{
			PropertiesDictionary propertiesDictionary = (PropertiesDictionary)Thread.GetData(ThreadContextProperties.s_threadLocalSlot);
			if (propertiesDictionary == null && create)
			{
				propertiesDictionary = new PropertiesDictionary();
				Thread.SetData(ThreadContextProperties.s_threadLocalSlot, propertiesDictionary);
			}
			return propertiesDictionary;
		}

		// Token: 0x0400012C RID: 300
		private static readonly LocalDataStoreSlot s_threadLocalSlot = Thread.AllocateDataSlot();
	}
}
