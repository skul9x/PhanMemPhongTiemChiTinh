using System;

namespace System.ComponentModel
{
	/// <summary>Provides support for rolling back the changes</summary>
	// Token: 0x02000573 RID: 1395
	[__DynamicallyInvokable]
	public interface IRevertibleChangeTracking : IChangeTracking
	{
		/// <summary>Resets the object’s state to unchanged by rejecting the modifications.</summary>
		// Token: 0x060033C6 RID: 13254
		[__DynamicallyInvokable]
		void RejectChanges();
	}
}
