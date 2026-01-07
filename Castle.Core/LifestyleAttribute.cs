using System;

namespace Castle.Core
{
	// Token: 0x02000002 RID: 2
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public abstract class LifestyleAttribute : Attribute
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		protected LifestyleAttribute(LifestyleType type)
		{
			this.type = type;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020DF File Offset: 0x000010DF
		// (set) Token: 0x06000003 RID: 3 RVA: 0x000020E7 File Offset: 0x000010E7
		public LifestyleType Lifestyle
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private LifestyleType type;
	}
}
