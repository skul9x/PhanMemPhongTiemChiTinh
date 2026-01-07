using System;

namespace log4net.Config
{
	// Token: 0x0200004A RID: 74
	[AttributeUsage(AttributeTargets.Assembly)]
	[Obsolete("Use RepositoryAttribute instead of DomainAttribute")]
	[Serializable]
	public sealed class DomainAttribute : RepositoryAttribute
	{
		// Token: 0x060001D9 RID: 473 RVA: 0x000056C1 File Offset: 0x000046C1
		public DomainAttribute()
		{
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000056C9 File Offset: 0x000046C9
		public DomainAttribute(string name) : base(name)
		{
		}
	}
}
