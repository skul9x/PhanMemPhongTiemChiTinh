using System;

namespace Castle.MicroKernel.Lifestyle
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public class SingletonLifestyleManager : AbstractLifestyleManager
	{
		// Token: 0x0600014D RID: 333 RVA: 0x000060D5 File Offset: 0x000050D5
		public override void Dispose()
		{
			if (this.instance != null)
			{
				base.Release(this.instance);
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000060EC File Offset: 0x000050EC
		public override object Resolve(CreationContext context)
		{
			lock (base.ComponentActivator)
			{
				if (this.instance == null)
				{
					this.instance = base.Resolve(context);
				}
			}
			return this.instance;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000613C File Offset: 0x0000513C
		public override void Release(object instance)
		{
		}

		// Token: 0x0400005E RID: 94
		private object instance;
	}
}
