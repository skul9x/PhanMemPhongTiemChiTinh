using System;
using System.ComponentModel;
using Castle.Core;

namespace Castle.MicroKernel.LifecycleConcerns
{
	// Token: 0x0200003B RID: 59
	[Serializable]
	public class SupportInitializeConcern : ILifecycleConcern
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000059EA File Offset: 0x000049EA
		public static SupportInitializeConcern Instance
		{
			get
			{
				return SupportInitializeConcern.instance;
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000059F1 File Offset: 0x000049F1
		protected SupportInitializeConcern()
		{
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000059F9 File Offset: 0x000049F9
		public void Apply(ComponentModel model, object component)
		{
			(component as ISupportInitialize).BeginInit();
			(component as ISupportInitialize).EndInit();
		}

		// Token: 0x0400004C RID: 76
		private static readonly SupportInitializeConcern instance = new SupportInitializeConcern();
	}
}
