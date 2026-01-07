using System;

namespace SQLDMO
{
	// Token: 0x02000004 RID: 4
	public enum SQLDMO_DEVICE_TYPE
	{
		// Token: 0x04000065 RID: 101
		SQLDMODevice_Unknown = 100,
		// Token: 0x04000066 RID: 102
		SQLDMODevice_DiskDump = 2,
		// Token: 0x04000067 RID: 103
		SQLDMODevice_FloppyADump,
		// Token: 0x04000068 RID: 104
		SQLDMODevice_FloppyBDump,
		// Token: 0x04000069 RID: 105
		SQLDMODevice_TapeDump,
		// Token: 0x0400006A RID: 106
		SQLDMODevice_PipeDump,
		// Token: 0x0400006B RID: 107
		SQLDMODevice_CDROM
	}
}
