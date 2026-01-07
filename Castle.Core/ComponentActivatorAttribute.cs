using System;

namespace Castle.Core
{
	// Token: 0x02000004 RID: 4
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class ComponentActivatorAttribute : Attribute
	{
		// Token: 0x06000009 RID: 9 RVA: 0x0000212C File Offset: 0x0000112C
		public ComponentActivatorAttribute(Type componentActivatorType)
		{
			this.componentActivatorType = componentActivatorType;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000213B File Offset: 0x0000113B
		public Type ComponentActivatorType
		{
			get
			{
				return this.componentActivatorType;
			}
		}

		// Token: 0x04000004 RID: 4
		private readonly Type componentActivatorType;
	}
}
