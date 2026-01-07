using System;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200000C RID: 12
	public enum ProcessStatus
	{
		// Token: 0x04000030 RID: 48
		PreparingData,
		// Token: 0x04000031 RID: 49
		SetValueforEntity,
		// Token: 0x04000032 RID: 50
		RequestingData,
		// Token: 0x04000033 RID: 51
		ProcessDataBeforeUsing,
		// Token: 0x04000034 RID: 52
		PushDataIntoDataGridview,
		// Token: 0x04000035 RID: 53
		PushDataIntoReport,
		// Token: 0x04000036 RID: 54
		WritetoFile
	}
}
