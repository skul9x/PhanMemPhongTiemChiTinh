using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Specialized
{
	/// <summary>Notifies listeners of dynamic changes, such as when items get added and removed or the whole list is refreshed.</summary>
	// Token: 0x020003AA RID: 938
	[TypeForwardedFrom("WindowsBase, Version=3.0.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	[__DynamicallyInvokable]
	public interface INotifyCollectionChanged
	{
		/// <summary>Occurs when the collection changes.</summary>
		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060022FF RID: 8959
		// (remove) Token: 0x06002300 RID: 8960
		[__DynamicallyInvokable]
		event NotifyCollectionChangedEventHandler CollectionChanged;
	}
}
