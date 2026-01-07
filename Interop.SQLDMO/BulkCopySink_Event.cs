using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000A0 RID: 160
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(BulkCopySink\u0000), typeof(BulkCopySink_EventProvider\u0000))]
	public interface BulkCopySink_Event
	{
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000723 RID: 1827
		// (remove) Token: 0x06000724 RID: 1828
		event BulkCopySink_RowsCopiedEventHandler RowsCopied;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000725 RID: 1829
		// (remove) Token: 0x06000726 RID: 1830
		event BulkCopySink_BatchImportedEventHandler BatchImported;
	}
}
