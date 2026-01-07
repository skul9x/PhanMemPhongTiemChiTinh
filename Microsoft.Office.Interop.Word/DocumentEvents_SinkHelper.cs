using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200035C RID: 860
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class DocumentEvents_SinkHelper : DocumentEvents
	{
		// Token: 0x060026FF RID: 9983 RVA: 0x0000CFF4 File Offset: 0x0000BFF4
		public void New()
		{
			if (this.m_NewDelegate != null)
			{
				this.m_NewDelegate();
				return;
			}
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x0000D020 File Offset: 0x0000C020
		public void Open()
		{
			if (this.m_OpenDelegate != null)
			{
				this.m_OpenDelegate();
				return;
			}
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x0000D04C File Offset: 0x0000C04C
		public void Close()
		{
			if (this.m_CloseDelegate != null)
			{
				this.m_CloseDelegate();
				return;
			}
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x0000D078 File Offset: 0x0000C078
		internal DocumentEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_NewDelegate = null;
			this.m_OpenDelegate = null;
			this.m_CloseDelegate = null;
		}

		// Token: 0x0400102F RID: 4143
		public DocumentEvents_NewEventHandler m_NewDelegate;

		// Token: 0x04001030 RID: 4144
		public DocumentEvents_OpenEventHandler m_OpenDelegate;

		// Token: 0x04001031 RID: 4145
		public DocumentEvents_CloseEventHandler m_CloseDelegate;

		// Token: 0x04001032 RID: 4146
		public int m_dwCookie;
	}
}
