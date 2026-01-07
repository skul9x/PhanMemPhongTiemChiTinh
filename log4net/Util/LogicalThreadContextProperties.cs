using System;
using System.Runtime.Remoting.Messaging;

namespace log4net.Util
{
	// Token: 0x0200000B RID: 11
	public sealed class LogicalThreadContextProperties : ContextPropertiesBase
	{
		// Token: 0x0600002A RID: 42 RVA: 0x000026D0 File Offset: 0x000016D0
		internal LogicalThreadContextProperties()
		{
		}

		// Token: 0x1700000A RID: 10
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

		// Token: 0x0600002D RID: 45 RVA: 0x0000270C File Offset: 0x0000170C
		public void Remove(string key)
		{
			PropertiesDictionary properties = this.GetProperties(false);
			if (properties != null)
			{
				properties.Remove(key);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0000272C File Offset: 0x0000172C
		public void Clear()
		{
			PropertiesDictionary properties = this.GetProperties(false);
			if (properties != null)
			{
				properties.Clear();
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000274C File Offset: 0x0000174C
		internal PropertiesDictionary GetProperties(bool create)
		{
			PropertiesDictionary propertiesDictionary = (PropertiesDictionary)CallContext.GetData("log4net.Util.LogicalThreadContextProperties");
			if (propertiesDictionary == null && create)
			{
				propertiesDictionary = new PropertiesDictionary();
				CallContext.SetData("log4net.Util.LogicalThreadContextProperties", propertiesDictionary);
			}
			return propertiesDictionary;
		}
	}
}
