using System;

namespace Castle.MicroKernel
{
	// Token: 0x0200008D RID: 141
	public interface IKernelEvents
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060002D6 RID: 726
		// (remove) Token: 0x060002D7 RID: 727
		event ComponentDataDelegate ComponentRegistered;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060002D8 RID: 728
		// (remove) Token: 0x060002D9 RID: 729
		event ComponentDataDelegate ComponentUnregistered;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060002DA RID: 730
		// (remove) Token: 0x060002DB RID: 731
		event ComponentModelDelegate ComponentModelCreated;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060002DC RID: 732
		// (remove) Token: 0x060002DD RID: 733
		event EventHandler AddedAsChildKernel;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060002DE RID: 734
		// (remove) Token: 0x060002DF RID: 735
		event EventHandler RemovedAsChildKernel;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060002E0 RID: 736
		// (remove) Token: 0x060002E1 RID: 737
		event ComponentInstanceDelegate ComponentCreated;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060002E2 RID: 738
		// (remove) Token: 0x060002E3 RID: 739
		event ComponentInstanceDelegate ComponentDestroyed;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060002E4 RID: 740
		// (remove) Token: 0x060002E5 RID: 741
		event HandlerDelegate HandlerRegistered;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060002E6 RID: 742
		// (remove) Token: 0x060002E7 RID: 743
		event DependencyDelegate DependencyResolving;
	}
}
