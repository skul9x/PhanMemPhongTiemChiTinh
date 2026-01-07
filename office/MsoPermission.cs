using System;

namespace Microsoft.Office.Core
{
	// Token: 0x020000FB RID: 251
	public enum MsoPermission
	{
		// Token: 0x0400060D RID: 1549
		msoPermissionView = 1,
		// Token: 0x0400060E RID: 1550
		msoPermissionRead = 1,
		// Token: 0x0400060F RID: 1551
		msoPermissionEdit,
		// Token: 0x04000610 RID: 1552
		msoPermissionSave = 4,
		// Token: 0x04000611 RID: 1553
		msoPermissionExtract = 8,
		// Token: 0x04000612 RID: 1554
		msoPermissionChange = 15,
		// Token: 0x04000613 RID: 1555
		msoPermissionPrint,
		// Token: 0x04000614 RID: 1556
		msoPermissionObjModel = 32,
		// Token: 0x04000615 RID: 1557
		msoPermissionFullControl = 64
	}
}
