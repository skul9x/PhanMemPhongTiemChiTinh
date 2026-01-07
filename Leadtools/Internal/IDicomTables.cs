using System;

namespace Leadtools.Internal
{
	// Token: 0x02000304 RID: 772
	internal interface IDicomTables
	{
		// Token: 0x06000D21 RID: 3361
		uint L_DicomGetTableSizeUID();

		// Token: 0x06000D22 RID: 3362
		uint L_DicomGetTableSizeIOD();

		// Token: 0x06000D23 RID: 3363
		uint L_DicomGetTableSizeTag();

		// Token: 0x06000D24 RID: 3364
		uint L_DicomGetTableSizeContextGroup();

		// Token: 0x06000D25 RID: 3365
		unsafe void* L_DicomGetTableUID();

		// Token: 0x06000D26 RID: 3366
		unsafe void* L_DicomGetTableIOD();

		// Token: 0x06000D27 RID: 3367
		unsafe void* L_DicomGetTableTag();

		// Token: 0x06000D28 RID: 3368
		unsafe void* L_DicomGetTableContextGroup();
	}
}
