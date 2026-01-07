using System;
using System.Reflection;

namespace Castle.Core
{
	// Token: 0x0200004E RID: 78
	[Serializable]
	public class PropertySet
	{
		// Token: 0x060001F8 RID: 504 RVA: 0x0000423C File Offset: 0x0000323C
		public PropertySet(PropertyInfo propertyInfo, DependencyModel dependency)
		{
			this.propertyInfo = propertyInfo;
			this.dependency = dependency;
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00004252 File Offset: 0x00003252
		public PropertyInfo Property
		{
			get
			{
				return this.propertyInfo;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000425A File Offset: 0x0000325A
		public DependencyModel Dependency
		{
			get
			{
				return this.dependency;
			}
		}

		// Token: 0x04000070 RID: 112
		private readonly PropertyInfo propertyInfo;

		// Token: 0x04000071 RID: 113
		private readonly DependencyModel dependency;
	}
}
