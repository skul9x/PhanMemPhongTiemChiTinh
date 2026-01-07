using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200004E RID: 78
	public interface IGroupPolicyWatcher : IDisposable
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060001EC RID: 492
		// (remove) Token: 0x060001ED RID: 493
		event GroupPolicyUpdateDelegate GroupPolicyUpdated;

		// Token: 0x060001EE RID: 494
		void StartWatching();

		// Token: 0x060001EF RID: 495
		void StopWatching();
	}
}
