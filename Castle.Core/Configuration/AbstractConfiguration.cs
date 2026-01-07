using System;
using System.Collections.Specialized;

namespace Castle.Core.Configuration
{
	// Token: 0x0200003A RID: 58
	[Serializable]
	public abstract class AbstractConfiguration : IConfiguration
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0000371A File Offset: 0x0000271A
		public virtual string Name
		{
			get
			{
				return this.internalName;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00003722 File Offset: 0x00002722
		public virtual string Value
		{
			get
			{
				return this.internalValue;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000372A File Offset: 0x0000272A
		public virtual ConfigurationCollection Children
		{
			get
			{
				return this.children;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00003732 File Offset: 0x00002732
		public virtual NameValueCollection Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000373C File Offset: 0x0000273C
		public virtual object GetValue(Type type, object defaultValue)
		{
			object result;
			try
			{
				result = Convert.ChangeType(this.Value, type);
			}
			catch (Exception)
			{
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x04000031 RID: 49
		protected string internalName;

		// Token: 0x04000032 RID: 50
		protected string internalValue;

		// Token: 0x04000033 RID: 51
		private NameValueCollection attributes = new NameValueCollection();

		// Token: 0x04000034 RID: 52
		private ConfigurationCollection children = new ConfigurationCollection();
	}
}
