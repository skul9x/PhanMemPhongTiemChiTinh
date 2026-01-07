using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026C RID: 620
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPROPSET
	{
		// Token: 0x06002666 RID: 9830 RVA: 0x001045B4 File Offset: 0x001039B4
		internal tagDBPROPSET()
		{
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x001045C8 File Offset: 0x001039C8
		internal tagDBPROPSET(int propertyCount, Guid propertySet)
		{
			this.cProperties = propertyCount;
			this.guidPropertySet = propertySet;
		}

		// Token: 0x040017E3 RID: 6115
		internal IntPtr rgProperties;

		// Token: 0x040017E4 RID: 6116
		internal int cProperties;

		// Token: 0x040017E5 RID: 6117
		internal Guid guidPropertySet;
	}
}
