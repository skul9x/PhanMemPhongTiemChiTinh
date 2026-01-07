using System;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Gets or sets the property of System.GC to retrieve.
	/// </summary>
	// Token: 0x020000A0 RID: 160
	public enum GarbageCollectorProperty
	{
		/// <summary>
		/// Total memory allocated.
		/// </summary>
		// Token: 0x04000123 RID: 291
		TotalMemory,
		/// <summary>
		/// Total memory allocated (perform full garbage collection first).
		/// </summary>
		// Token: 0x04000124 RID: 292
		TotalMemoryForceCollection,
		/// <summary>
		/// Gets the number of Gen0 collections.
		/// </summary>
		// Token: 0x04000125 RID: 293
		CollectionCount0,
		/// <summary>
		/// Gets the number of Gen1 collections.
		/// </summary>
		// Token: 0x04000126 RID: 294
		CollectionCount1,
		/// <summary>
		/// Gets the number of Gen2 collections.
		/// </summary>
		// Token: 0x04000127 RID: 295
		CollectionCount2,
		/// <summary>
		/// Maximum generation number supported by GC.
		/// </summary>
		// Token: 0x04000128 RID: 296
		MaxGeneration
	}
}
