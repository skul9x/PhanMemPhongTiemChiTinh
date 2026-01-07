using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Specialized
{
	/// <summary>Describes the action that caused a <see cref="E:System.Collections.Specialized.INotifyCollectionChanged.CollectionChanged" /> event. </summary>
	// Token: 0x020003B0 RID: 944
	[TypeForwardedFrom("WindowsBase, Version=3.0.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	[__DynamicallyInvokable]
	public enum NotifyCollectionChangedAction
	{
		/// <summary>One or more items were added to the collection.</summary>
		// Token: 0x04001FC2 RID: 8130
		[__DynamicallyInvokable]
		Add,
		/// <summary>One or more items were removed from the collection.</summary>
		// Token: 0x04001FC3 RID: 8131
		[__DynamicallyInvokable]
		Remove,
		/// <summary>One or more items were replaced in the collection.</summary>
		// Token: 0x04001FC4 RID: 8132
		[__DynamicallyInvokable]
		Replace,
		/// <summary>One or more items were moved within the collection.</summary>
		// Token: 0x04001FC5 RID: 8133
		[__DynamicallyInvokable]
		Move,
		/// <summary>The content of the collection changed dramatically.</summary>
		// Token: 0x04001FC6 RID: 8134
		[__DynamicallyInvokable]
		Reset
	}
}
