using System;
using Castle.Core;

namespace Castle.MicroKernel.LifecycleConcerns
{
	// Token: 0x02000039 RID: 57
	[Serializable]
	public class DisposalConcern : ILifecycleConcern
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000113 RID: 275 RVA: 0x0000599A File Offset: 0x0000499A
		public static DisposalConcern Instance
		{
			get
			{
				return DisposalConcern.instance;
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000059A1 File Offset: 0x000049A1
		protected DisposalConcern()
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000059A9 File Offset: 0x000049A9
		public void Apply(ComponentModel model, object component)
		{
			((IDisposable)component).Dispose();
		}

		// Token: 0x0400004A RID: 74
		private static readonly DisposalConcern instance = new DisposalConcern();
	}
}
