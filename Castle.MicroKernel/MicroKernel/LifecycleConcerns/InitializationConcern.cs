using System;
using Castle.Core;

namespace Castle.MicroKernel.LifecycleConcerns
{
	// Token: 0x0200003A RID: 58
	[Serializable]
	public class InitializationConcern : ILifecycleConcern
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000059C2 File Offset: 0x000049C2
		public static InitializationConcern Instance
		{
			get
			{
				return InitializationConcern.instance;
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000059C9 File Offset: 0x000049C9
		protected InitializationConcern()
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000059D1 File Offset: 0x000049D1
		public void Apply(ComponentModel model, object component)
		{
			(component as IInitializable).Initialize();
		}

		// Token: 0x0400004B RID: 75
		private static readonly InitializationConcern instance = new InitializationConcern();
	}
}
