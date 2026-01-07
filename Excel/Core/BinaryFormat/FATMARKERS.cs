using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000004 RID: 4
	internal enum FATMARKERS : uint
	{
		// Token: 0x0400000C RID: 12
		FAT_EndOfChain = 4294967294U,
		// Token: 0x0400000D RID: 13
		FAT_FreeSpace,
		// Token: 0x0400000E RID: 14
		FAT_FatSector = 4294967293U,
		// Token: 0x0400000F RID: 15
		FAT_DifSector = 4294967292U
	}
}
