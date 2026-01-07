using System;
using System.Data.Common;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x02000285 RID: 645
	internal sealed class RowHandleBuffer : DbBuffer
	{
		// Token: 0x060026FE RID: 9982 RVA: 0x00108340 File Offset: 0x00107740
		internal RowHandleBuffer(IntPtr rowHandleFetchCount) : base((int)rowHandleFetchCount * ADP.PtrSize)
		{
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x00108360 File Offset: 0x00107760
		internal IntPtr GetRowHandle(int index)
		{
			return base.ReadIntPtr(index * ADP.PtrSize);
		}
	}
}
