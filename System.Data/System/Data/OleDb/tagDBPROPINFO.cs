using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000271 RID: 625
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPROPINFO
	{
		// Token: 0x0600266D RID: 9837 RVA: 0x00104690 File Offset: 0x00103A90
		internal tagDBPROPINFO()
		{
		}

		// Token: 0x040017FA RID: 6138
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string pwszDescription;

		// Token: 0x040017FB RID: 6139
		internal int dwPropertyID;

		// Token: 0x040017FC RID: 6140
		internal int dwFlags;

		// Token: 0x040017FD RID: 6141
		internal short vtType;

		// Token: 0x040017FE RID: 6142
		[MarshalAs(UnmanagedType.Struct)]
		internal object vValue;
	}
}
