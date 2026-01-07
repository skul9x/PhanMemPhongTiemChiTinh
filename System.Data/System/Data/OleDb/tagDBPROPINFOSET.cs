using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000270 RID: 624
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPROPINFOSET
	{
		// Token: 0x0600266C RID: 9836 RVA: 0x0010467C File Offset: 0x00103A7C
		internal tagDBPROPINFOSET()
		{
		}

		// Token: 0x040017F7 RID: 6135
		internal IntPtr rgPropertyInfos;

		// Token: 0x040017F8 RID: 6136
		internal int cPropertyInfos;

		// Token: 0x040017F9 RID: 6137
		internal Guid guidPropertySet;
	}
}
