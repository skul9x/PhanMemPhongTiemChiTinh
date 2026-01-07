using System;

namespace Castle.Core
{
	// Token: 0x0200000D RID: 13
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class CustomLifestyleAttribute : LifestyleAttribute
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002230 File Offset: 0x00001230
		public CustomLifestyleAttribute(Type lifestyleHandler) : base(LifestyleType.Custom)
		{
			this.lifestyleHandler = lifestyleHandler;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002240 File Offset: 0x00001240
		public Type LifestyleHandlerType
		{
			get
			{
				return this.lifestyleHandler;
			}
		}

		// Token: 0x0400000D RID: 13
		private Type lifestyleHandler;
	}
}
