using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000352 RID: 850
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class ApplicationEvents_SinkHelper : ApplicationEvents
	{
		// Token: 0x060025E7 RID: 9703 RVA: 0x00002640 File Offset: 0x00001640
		internal ApplicationEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
		}

		// Token: 0x04000FC6 RID: 4038
		public int m_dwCookie;
	}
}
