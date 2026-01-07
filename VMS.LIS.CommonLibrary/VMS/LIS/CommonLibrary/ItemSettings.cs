using System;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200005D RID: 93
	internal class ItemSettings
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000380 RID: 896 RVA: 0x0001E274 File Offset: 0x0001C474
		// (set) Token: 0x06000381 RID: 897 RVA: 0x0001E2A9 File Offset: 0x0001C4A9
		public ItemCollection Items
		{
			get
			{
				if (this._items == null)
				{
					this._items = new ItemCollection();
				}
				return this._items;
			}
			set
			{
				this._items = value;
			}
		}

		// Token: 0x04000221 RID: 545
		private ItemCollection _items;
	}
}
