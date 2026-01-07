using System;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F0 RID: 1008
	internal sealed class NotifyCollectionChangedToManagedAdapter
	{
		// Token: 0x06002621 RID: 9761 RVA: 0x000B0449 File Offset: 0x000AE649
		private NotifyCollectionChangedToManagedAdapter()
		{
		}

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06002622 RID: 9762 RVA: 0x000B0454 File Offset: 0x000AE654
		// (remove) Token: 0x06002623 RID: 9763 RVA: 0x000B048C File Offset: 0x000AE68C
		internal event NotifyCollectionChangedEventHandler CollectionChanged
		{
			[SecurityCritical]
			add
			{
				INotifyCollectionChanged_WinRT @object = JitHelpers.UnsafeCast<INotifyCollectionChanged_WinRT>(this);
				Func<NotifyCollectionChangedEventHandler, EventRegistrationToken> addMethod = new Func<NotifyCollectionChangedEventHandler, EventRegistrationToken>(@object.add_CollectionChanged);
				Action<EventRegistrationToken> removeMethod = new Action<EventRegistrationToken>(@object.remove_CollectionChanged);
				WindowsRuntimeMarshal.AddEventHandler<NotifyCollectionChangedEventHandler>(addMethod, removeMethod, value);
			}
			[SecurityCritical]
			remove
			{
				INotifyCollectionChanged_WinRT @object = JitHelpers.UnsafeCast<INotifyCollectionChanged_WinRT>(this);
				Action<EventRegistrationToken> removeMethod = new Action<EventRegistrationToken>(@object.remove_CollectionChanged);
				WindowsRuntimeMarshal.RemoveEventHandler<NotifyCollectionChangedEventHandler>(removeMethod, value);
			}
		}
	}
}
