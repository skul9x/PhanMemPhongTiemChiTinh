using System;

namespace Castle.Core
{
	// Token: 0x02000009 RID: 9
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class TransientAttribute : LifestyleAttribute
	{
		// Token: 0x06000017 RID: 23 RVA: 0x000021CD File Offset: 0x000011CD
		public TransientAttribute() : base(LifestyleType.Transient)
		{
		}
	}
}
