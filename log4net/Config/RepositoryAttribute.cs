using System;

namespace log4net.Config
{
	// Token: 0x02000037 RID: 55
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public class RepositoryAttribute : Attribute
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00004CD1 File Offset: 0x00003CD1
		public RepositoryAttribute()
		{
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00004CD9 File Offset: 0x00003CD9
		public RepositoryAttribute(string name)
		{
			this.m_name = name;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00004CE8 File Offset: 0x00003CE8
		// (set) Token: 0x06000176 RID: 374 RVA: 0x00004CF0 File Offset: 0x00003CF0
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00004CF9 File Offset: 0x00003CF9
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00004D01 File Offset: 0x00003D01
		public Type RepositoryType
		{
			get
			{
				return this.m_repositoryType;
			}
			set
			{
				this.m_repositoryType = value;
			}
		}

		// Token: 0x0400006C RID: 108
		private string m_name;

		// Token: 0x0400006D RID: 109
		private Type m_repositoryType;
	}
}
