using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000021 RID: 33
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class ConfigurationElementTypeAttribute : Attribute
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x00003620 File Offset: 0x00002620
		public ConfigurationElementTypeAttribute()
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00003628 File Offset: 0x00002628
		public ConfigurationElementTypeAttribute(Type configurationType)
		{
			this.configurationType = configurationType;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00003637 File Offset: 0x00002637
		public Type ConfigurationType
		{
			get
			{
				return this.configurationType;
			}
		}

		// Token: 0x0400002B RID: 43
		private Type configurationType;
	}
}
