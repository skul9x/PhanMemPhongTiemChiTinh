using System;

namespace Castle.Core
{
	// Token: 0x0200000B RID: 11
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class PerWebRequestAttribute : LifestyleAttribute
	{
		// Token: 0x06000019 RID: 25 RVA: 0x000021DF File Offset: 0x000011DF
		public PerWebRequestAttribute() : base(LifestyleType.PerWebRequest)
		{
		}
	}
}
