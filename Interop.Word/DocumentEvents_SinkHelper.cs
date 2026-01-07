using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001E3 RID: 483
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class DocumentEvents_SinkHelper : DocumentEvents
	{
		// Token: 0x060015FF RID: 5631 RVA: 0x00003FBC File Offset: 0x00002FBC
		public void Close()
		{
			if (this.m_CloseDelegate != null)
			{
				this.m_CloseDelegate();
				return;
			}
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x00003FE8 File Offset: 0x00002FE8
		public void Open()
		{
			if (this.m_OpenDelegate != null)
			{
				this.m_OpenDelegate();
				return;
			}
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x00004014 File Offset: 0x00003014
		public void New()
		{
			if (this.m_NewDelegate != null)
			{
				this.m_NewDelegate();
				return;
			}
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x00004040 File Offset: 0x00003040
		internal DocumentEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_CloseDelegate = null;
			this.m_OpenDelegate = null;
			this.m_NewDelegate = null;
		}

		// Token: 0x04000A72 RID: 2674
		public DocumentEvents_CloseEventHandler m_CloseDelegate;

		// Token: 0x04000A73 RID: 2675
		public DocumentEvents_OpenEventHandler m_OpenDelegate;

		// Token: 0x04000A74 RID: 2676
		public DocumentEvents_NewEventHandler m_NewDelegate;

		// Token: 0x04000A75 RID: 2677
		public int m_dwCookie;
	}
}
