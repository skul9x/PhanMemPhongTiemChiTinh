using System;

namespace System.Data.Common
{
	// Token: 0x020002D6 RID: 726
	internal sealed class LoadAdapter : DataAdapter
	{
		// Token: 0x06002D16 RID: 11542 RVA: 0x00122D88 File Offset: 0x00122188
		internal LoadAdapter()
		{
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x00122D9C File Offset: 0x0012219C
		internal int FillFromReader(DataTable[] dataTables, IDataReader dataReader, int startRecord, int maxRecords)
		{
			return this.Fill(dataTables, dataReader, startRecord, maxRecords);
		}
	}
}
