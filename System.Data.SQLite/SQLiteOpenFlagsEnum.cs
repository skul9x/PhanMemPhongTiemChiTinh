using System;

namespace System.Data.SQLite
{
	// Token: 0x02000021 RID: 33
	[Flags]
	internal enum SQLiteOpenFlagsEnum
	{
		// Token: 0x04000096 RID: 150
		None = 0,
		// Token: 0x04000097 RID: 151
		ReadOnly = 1,
		// Token: 0x04000098 RID: 152
		ReadWrite = 2,
		// Token: 0x04000099 RID: 153
		Create = 4,
		// Token: 0x0400009A RID: 154
		SharedCache = 16777216,
		// Token: 0x0400009B RID: 155
		Default = 6
	}
}
