using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026E RID: 622
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPARAMS
	{
		// Token: 0x0600266A RID: 9834 RVA: 0x00104630 File Offset: 0x00103A30
		internal tagDBPARAMS()
		{
		}

		// Token: 0x040017EB RID: 6123
		internal IntPtr pData;

		// Token: 0x040017EC RID: 6124
		internal int cParamSets;

		// Token: 0x040017ED RID: 6125
		internal IntPtr hAccessor;
	}
}
