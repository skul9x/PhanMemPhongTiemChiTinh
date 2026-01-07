using System;
using System.Runtime.InteropServices;

namespace VBIDE
{
	// Token: 0x0200005D RID: 93
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _dispReferences_Events_SinkHelper : _dispReferences_Events
	{
		// Token: 0x060001E2 RID: 482 RVA: 0x00002468 File Offset: 0x00001468
		public void ItemRemoved(Reference A_1)
		{
			if (this.m_ItemRemovedDelegate != null)
			{
				this.m_ItemRemovedDelegate(A_1);
				return;
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00002498 File Offset: 0x00001498
		public void ItemAdded(Reference A_1)
		{
			if (this.m_ItemAddedDelegate != null)
			{
				this.m_ItemAddedDelegate(A_1);
				return;
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x000024C8 File Offset: 0x000014C8
		internal _dispReferences_Events_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_ItemRemovedDelegate = null;
			this.m_ItemAddedDelegate = null;
		}

		// Token: 0x04000042 RID: 66
		public _dispReferences_Events_ItemRemovedEventHandler m_ItemRemovedDelegate;

		// Token: 0x04000043 RID: 67
		public _dispReferences_Events_ItemAddedEventHandler m_ItemAddedDelegate;

		// Token: 0x04000044 RID: 68
		public int m_dwCookie;
	}
}
