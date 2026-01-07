using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000102 RID: 258
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class IMsoEnvelopeVBEvents_SinkHelper : IMsoEnvelopeVBEvents
	{
		// Token: 0x060008A7 RID: 2215 RVA: 0x00002870 File Offset: 0x00001870
		public void EnvelopeHide()
		{
			if (this.m_EnvelopeHideDelegate != null)
			{
				this.m_EnvelopeHideDelegate();
				return;
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0000289C File Offset: 0x0000189C
		public void EnvelopeShow()
		{
			if (this.m_EnvelopeShowDelegate != null)
			{
				this.m_EnvelopeShowDelegate();
				return;
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x000028C8 File Offset: 0x000018C8
		internal IMsoEnvelopeVBEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_EnvelopeHideDelegate = null;
			this.m_EnvelopeShowDelegate = null;
		}

		// Token: 0x04000620 RID: 1568
		public IMsoEnvelopeVBEvents_EnvelopeHideEventHandler m_EnvelopeHideDelegate;

		// Token: 0x04000621 RID: 1569
		public IMsoEnvelopeVBEvents_EnvelopeShowEventHandler m_EnvelopeShowDelegate;

		// Token: 0x04000622 RID: 1570
		public int m_dwCookie;
	}
}
