using System;

namespace log4net.Config
{
	// Token: 0x02000081 RID: 129
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[Serializable]
	public class AliasRepositoryAttribute : Attribute
	{
		// Token: 0x0600036C RID: 876 RVA: 0x0000B16F File Offset: 0x0000A16F
		public AliasRepositoryAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0000B17E File Offset: 0x0000A17E
		// (set) Token: 0x0600036E RID: 878 RVA: 0x0000B186 File Offset: 0x0000A186
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x0400012A RID: 298
		private string m_name;
	}
}
