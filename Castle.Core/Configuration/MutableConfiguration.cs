using System;

namespace Castle.Core.Configuration
{
	// Token: 0x0200003C RID: 60
	[Serializable]
	public class MutableConfiguration : AbstractConfiguration
	{
		// Token: 0x06000187 RID: 391 RVA: 0x000038FF File Offset: 0x000028FF
		public MutableConfiguration(string name) : this(name, null)
		{
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00003909 File Offset: 0x00002909
		public MutableConfiguration(string name, string value)
		{
			this.internalName = name;
			this.internalValue = value;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000391F File Offset: 0x0000291F
		public static MutableConfiguration Create(string name)
		{
			return new MutableConfiguration(name);
		}

		// Token: 0x1700004F RID: 79
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00003927 File Offset: 0x00002927
		public new string Value
		{
			set
			{
				this.internalValue = value;
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00003930 File Offset: 0x00002930
		public MutableConfiguration Attribute(string name, string value)
		{
			this.Attributes[name] = value;
			return this;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00003940 File Offset: 0x00002940
		public MutableConfiguration CreateChild(string name)
		{
			MutableConfiguration mutableConfiguration = new MutableConfiguration(name);
			this.Children.Add(mutableConfiguration);
			return mutableConfiguration;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00003964 File Offset: 0x00002964
		public MutableConfiguration CreateChild(string name, string value)
		{
			MutableConfiguration mutableConfiguration = new MutableConfiguration(name, value);
			this.Children.Add(mutableConfiguration);
			return mutableConfiguration;
		}
	}
}
