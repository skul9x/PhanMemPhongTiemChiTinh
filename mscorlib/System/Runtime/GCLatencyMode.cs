using System;

namespace System.Runtime
{
	/// <summary>Adjusts the time that the garbage collector intrudes in your application.   </summary>
	// Token: 0x020006E9 RID: 1769
	[__DynamicallyInvokable]
	[Serializable]
	public enum GCLatencyMode
	{
		/// <summary>Disables garbage collection concurrency and reclaims objects in a batch call. This is the most intrusive mode.</summary>
		// Token: 0x0400233B RID: 9019
		[__DynamicallyInvokable]
		Batch,
		/// <summary>Enables garbage collection concurrency and reclaims objects while the application is running. This is the default mode for garbage collection on a workstation and is less intrusive. It balances responsiveness with throughput.</summary>
		// Token: 0x0400233C RID: 9020
		[__DynamicallyInvokable]
		Interactive,
		/// <summary>Enables garbage collection that is more conservative in reclaiming objects. Full Collections occur only if the system is under memory pressure while generation 0 and generation 1 collections might occur more frequently. This is the least intrusive mode.</summary>
		// Token: 0x0400233D RID: 9021
		[__DynamicallyInvokable]
		LowLatency,
		// Token: 0x0400233E RID: 9022
		[__DynamicallyInvokable]
		SustainedLowLatency,
		// Token: 0x0400233F RID: 9023
		NoGCRegion
	}
}
