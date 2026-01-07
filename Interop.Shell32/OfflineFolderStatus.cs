using System;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000013 RID: 19
	[Guid("35F1A0D0-3E9A-11D2-8499-005345000000")]
	public enum OfflineFolderStatus
	{
		// Token: 0x04000002 RID: 2
		OFS_INACTIVE = -1,
		// Token: 0x04000003 RID: 3
		OFS_ONLINE,
		// Token: 0x04000004 RID: 4
		OFS_OFFLINE,
		// Token: 0x04000005 RID: 5
		OFS_SERVERBACK,
		// Token: 0x04000006 RID: 6
		OFS_DIRTYCACHE
	}
}
