using System;

namespace Castle.MicroKernel.Releasers
{
	// Token: 0x02000060 RID: 96
	[Serializable]
	public class NoTrackingReleasePolicy : IReleasePolicy, IDisposable
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x00007526 File Offset: 0x00006526
		public void Track(object instance, IHandler handler)
		{
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00007528 File Offset: 0x00006528
		public bool HasTrack(object instance)
		{
			return false;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000752B File Offset: 0x0000652B
		public void Release(object instance)
		{
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000752D File Offset: 0x0000652D
		public void Dispose()
		{
		}
	}
}
