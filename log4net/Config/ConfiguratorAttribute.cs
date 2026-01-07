using System;
using System.Reflection;
using log4net.Repository;

namespace log4net.Config
{
	// Token: 0x02000047 RID: 71
	[AttributeUsage(AttributeTargets.Assembly)]
	public abstract class ConfiguratorAttribute : Attribute, IComparable
	{
		// Token: 0x060001C0 RID: 448 RVA: 0x00005252 File Offset: 0x00004252
		protected ConfiguratorAttribute(int priority)
		{
			this.m_priority = priority;
		}

		// Token: 0x060001C1 RID: 449
		public abstract void Configure(Assembly sourceAssembly, ILoggerRepository targetRepository);

		// Token: 0x060001C2 RID: 450 RVA: 0x00005264 File Offset: 0x00004264
		public int CompareTo(object obj)
		{
			if (this == obj)
			{
				return 0;
			}
			int num = -1;
			ConfiguratorAttribute configuratorAttribute = obj as ConfiguratorAttribute;
			if (configuratorAttribute != null)
			{
				num = configuratorAttribute.m_priority.CompareTo(this.m_priority);
				if (num == 0)
				{
					num = -1;
				}
			}
			return num;
		}

		// Token: 0x0400007E RID: 126
		private int m_priority;
	}
}
