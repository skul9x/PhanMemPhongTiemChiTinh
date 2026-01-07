using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x02000567 RID: 1383
	[__DynamicallyInvokable]
	public interface INotifyDataErrorInfo
	{
		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06003398 RID: 13208
		[__DynamicallyInvokable]
		bool HasErrors { [__DynamicallyInvokable] get; }

		// Token: 0x06003399 RID: 13209
		[__DynamicallyInvokable]
		IEnumerable GetErrors(string propertyName);

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x0600339A RID: 13210
		// (remove) Token: 0x0600339B RID: 13211
		[__DynamicallyInvokable]
		event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;
	}
}
