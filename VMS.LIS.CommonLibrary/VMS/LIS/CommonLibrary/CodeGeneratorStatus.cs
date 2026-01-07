using System;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200000D RID: 13
	public enum CodeGeneratorStatus
	{
		// Token: 0x04000038 RID: 56
		OpenConnection,
		// Token: 0x04000039 RID: 57
		LoadTables,
		// Token: 0x0400003A RID: 58
		LoadColumns,
		// Token: 0x0400003B RID: 59
		LoadContraints,
		// Token: 0x0400003C RID: 60
		WriteController,
		// Token: 0x0400003D RID: 61
		WriteInfor
	}
}
