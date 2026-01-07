using System;
using System.Runtime.InteropServices;

namespace VBIDE
{
	// Token: 0x0200005F RID: 95
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _dispReferencesEvents_SinkHelper : _dispReferencesEvents
	{
		// Token: 0x060001ED RID: 493 RVA: 0x00002A40 File Offset: 0x00001A40
		public void ItemRemoved(Reference A_1)
		{
			if (this.m_ItemRemovedDelegate != null)
			{
				this.m_ItemRemovedDelegate(A_1);
				return;
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00002A70 File Offset: 0x00001A70
		public void ItemAdded(Reference A_1)
		{
			if (this.m_ItemAddedDelegate != null)
			{
				this.m_ItemAddedDelegate(A_1);
				return;
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00002AA0 File Offset: 0x00001AA0
		internal _dispReferencesEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_ItemRemovedDelegate = null;
			this.m_ItemAddedDelegate = null;
		}

		// Token: 0x04000048 RID: 72
		public _dispReferencesEvents_ItemRemovedEventHandler m_ItemRemovedDelegate;

		// Token: 0x04000049 RID: 73
		public _dispReferencesEvents_ItemAddedEventHandler m_ItemAddedDelegate;

		// Token: 0x0400004A RID: 74
		public int m_dwCookie;
	}
}
