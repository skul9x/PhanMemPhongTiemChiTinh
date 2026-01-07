using System;

namespace log4net.Config
{
	// Token: 0x02000100 RID: 256
	[Obsolete("Use AliasRepositoryAttribute instead of AliasDomainAttribute")]
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[Serializable]
	public sealed class AliasDomainAttribute : AliasRepositoryAttribute
	{
		// Token: 0x06000735 RID: 1845 RVA: 0x00015AC8 File Offset: 0x00014AC8
		public AliasDomainAttribute(string name) : base(name)
		{
		}
	}
}
