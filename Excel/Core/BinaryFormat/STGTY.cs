using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000002 RID: 2
	internal enum STGTY : byte
	{
		// Token: 0x04000002 RID: 2
		STGTY_INVALID,
		// Token: 0x04000003 RID: 3
		STGTY_STORAGE,
		// Token: 0x04000004 RID: 4
		STGTY_STREAM,
		// Token: 0x04000005 RID: 5
		STGTY_LOCKBYTES,
		// Token: 0x04000006 RID: 6
		STGTY_PROPERTY,
		// Token: 0x04000007 RID: 7
		STGTY_ROOT
	}
}
