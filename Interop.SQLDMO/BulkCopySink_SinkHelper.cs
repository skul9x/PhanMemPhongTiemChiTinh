using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000228 RID: 552
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class BulkCopySink_SinkHelper : BulkCopySink
	{
		// Token: 0x060032C7 RID: 12999 RVA: 0x000037DC File Offset: 0x000027DC
		public void RowsCopied(string A_1, int A_2)
		{
			if (this.m_RowsCopiedDelegate != null)
			{
				this.m_RowsCopiedDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x00003810 File Offset: 0x00002810
		public void BatchImported(string A_1)
		{
			if (this.m_BatchImportedDelegate != null)
			{
				this.m_BatchImportedDelegate(A_1);
				return;
			}
		}

		// Token: 0x060032C9 RID: 13001 RVA: 0x00003840 File Offset: 0x00002840
		internal BulkCopySink_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_RowsCopiedDelegate = null;
			this.m_BatchImportedDelegate = null;
		}

		// Token: 0x04000586 RID: 1414
		public BulkCopySink_RowsCopiedEventHandler m_RowsCopiedDelegate;

		// Token: 0x04000587 RID: 1415
		public BulkCopySink_BatchImportedEventHandler m_BatchImportedDelegate;

		// Token: 0x04000588 RID: 1416
		public int m_dwCookie;
	}
}
