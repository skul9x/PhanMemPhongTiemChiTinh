using System;

namespace Castle.Core
{
	// Token: 0x0200000A RID: 10
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class PerThreadAttribute : LifestyleAttribute
	{
		// Token: 0x06000018 RID: 24 RVA: 0x000021D6 File Offset: 0x000011D6
		public PerThreadAttribute() : base(LifestyleType.Thread)
		{
		}
	}
}
