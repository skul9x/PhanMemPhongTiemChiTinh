using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000350 RID: 848
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class OCXEvents_SinkHelper : OCXEvents
	{
		// Token: 0x060025DC RID: 9692 RVA: 0x00002050 File Offset: 0x00001050
		public void GotFocus()
		{
			if (this.m_GotFocusDelegate != null)
			{
				this.m_GotFocusDelegate();
				return;
			}
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x0000207C File Offset: 0x0000107C
		public void LostFocus()
		{
			if (this.m_LostFocusDelegate != null)
			{
				this.m_LostFocusDelegate();
				return;
			}
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x000020A8 File Offset: 0x000010A8
		internal OCXEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_GotFocusDelegate = null;
			this.m_LostFocusDelegate = null;
		}

		// Token: 0x04000FC0 RID: 4032
		public OCXEvents_GotFocusEventHandler m_GotFocusDelegate;

		// Token: 0x04000FC1 RID: 4033
		public OCXEvents_LostFocusEventHandler m_LostFocusDelegate;

		// Token: 0x04000FC2 RID: 4034
		public int m_dwCookie;
	}
}
