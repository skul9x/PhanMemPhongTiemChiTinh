using System;

namespace Janus.Data
{
	// Token: 0x02000003 RID: 3
	public interface ICollectionOwner
	{
		// Token: 0x0600001E RID: 30
		CollectionChangingAction OnCollectionChanging(JanusCollectionBase collection, CollectionChangeType change, object item);

		// Token: 0x0600001F RID: 31
		void OnCollectionChanged(object collection, CollectionChangeType change, object item);
	}
}
