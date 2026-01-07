using System;

namespace Castle.Core
{
	// Token: 0x02000008 RID: 8
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class SingletonAttribute : LifestyleAttribute
	{
		// Token: 0x06000016 RID: 22 RVA: 0x000021C4 File Offset: 0x000011C4
		public SingletonAttribute() : base(LifestyleType.Singleton)
		{
		}
	}
}
