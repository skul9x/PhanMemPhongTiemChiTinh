using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001E5 RID: 485
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class ApplicationEvents_SinkHelper : ApplicationEvents
	{
		// Token: 0x0600160D RID: 5645 RVA: 0x00004754 File Offset: 0x00003754
		internal ApplicationEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
		}

		// Token: 0x04000A79 RID: 2681
		public int m_dwCookie;
	}
}
